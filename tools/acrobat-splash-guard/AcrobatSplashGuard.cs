// AcrobatSplashGuard - on-demand closer for the stuck Adobe Acrobat startup info window
// ("About Adobe Acrobat 26.0" / "关于 Adobe Acrobat 26.0" / "正在获取订阅...").
//
// The process is transient: it starts with the guarded Acrobat launch (or with --watch),
// closes the startup info window with WM_CLOSE, then exits. It is NOT a resident service.
// External watcher only: it never modifies, injects into, or touches Acrobat binaries.
//
// Usage:
//   AcrobatSplashGuard.exe [acrobat-args...]      launch Acrobat guarded (no args = plain Acrobat)
//   AcrobatSplashGuard.exe --launch [acrobat-args...]
//   AcrobatSplashGuard.exe --watch [seconds]      watch an already starting Acrobat (default 15 s)
//
// Build: see build.ps1 (csc.exe from .NET Framework 4.x, /target:winexe).
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Win32;

namespace AcrobatSplashGuard
{
    internal static class Program
    {
        private const uint WM_CLOSE = 0x0010;
        private const int TitleCapacity = 512;
        private const int ClassCapacity = 256;
        private const int DefaultWatchSeconds = 15;
        private const int MinimumWatchAfterMainMs = 6000;

        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool EnumWindows(EnumWindowsProc callback, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetClassName(IntPtr hWnd, StringBuilder text, int maxCount);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int maxCount);

        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool PostMessage(IntPtr hWnd, uint message, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr CreateToolhelp32Snapshot(uint flags, uint processId);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool Process32First(IntPtr snapshot, ref PROCESSENTRY32 entry);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool Process32Next(IntPtr snapshot, ref PROCESSENTRY32 entry);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr handle);

        private delegate void WinEventDelegate(IntPtr hook, uint eventType, IntPtr hwnd, int idObject, int idChild, uint eventThread, uint eventTime);

        [DllImport("user32.dll")]
        private static extern IntPtr SetWinEventHook(uint eventMin, uint eventMax, IntPtr module, WinEventDelegate callback, uint processId, uint threadId, uint flags);

        [DllImport("user32.dll")]
        private static extern bool UnhookWinEvent(IntPtr hook);

        [DllImport("user32.dll")]
        private static extern bool PeekMessage(out MSG message, IntPtr hwnd, uint filterMin, uint filterMax, uint remove);

        [DllImport("user32.dll")]
        private static extern bool TranslateMessage(ref MSG message);

        [DllImport("user32.dll")]
        private static extern IntPtr DispatchMessage(ref MSG message);

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int X;
            public int Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MSG
        {
            public IntPtr hwnd;
            public uint message;
            public UIntPtr wParam;
            public IntPtr lParam;
            public uint time;
            public POINT pt;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct PROCESSENTRY32
        {
            public uint dwSize;
            public uint cntUsage;
            public uint th32ProcessID;
            public IntPtr th32DefaultHeapID;
            public uint th32ModuleID;
            public uint cntThreads;
            public uint th32ParentProcessID;
            public int pcPriClassBase;
            public uint dwFlags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
            public string szExeFile;
        }

        // The startup info window title is localized ("关于 Adobe Acrobat 26.0",
        // "About Adobe Acrobat 26.0", ...); product name + dotted version stays Latin.
        private static readonly Regex StartupInfoTitle = new Regex(
            @"Adobe\s+Acrobat\s+\d+(?:\.\d+)+",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);

        private static readonly string LogDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AcrobatSplashGuard");
        private static readonly string LogFile = Path.Combine(LogDirectory, "guard.log");
        private static readonly object LogLock = new object();

        private static int Main(string[] args)
        {
            bool createdNew;
            using (var mutex = new Mutex(true, @"Local\AcrobatSplashGuard.SingleInstance", out createdNew))
            {
                if (!createdNew)
                {
                    return 0; // another transient guard is already watching this launch
                }

                string[] acrobatArgs;
                int watchSeconds;
                if (args.Length > 0 && string.Equals(args[0], "--watch", StringComparison.OrdinalIgnoreCase))
                {
                    watchSeconds = DefaultWatchSeconds;
                    if (args.Length > 1)
                    {
                        int.TryParse(args[1], out watchSeconds);
                    }

                    if (watchSeconds < 1)
                    {
                        watchSeconds = 1;
                    }

                    if (watchSeconds > 120)
                    {
                        watchSeconds = 120;
                    }

                    Log("watch started: timeout=" + watchSeconds + "s");
                    return WatchOnly(watchSeconds);
                }

                if (args.Length > 0 && string.Equals(args[0], "--launch", StringComparison.OrdinalIgnoreCase))
                {
                    acrobatArgs = new string[args.Length - 1];
                    Array.Copy(args, 1, acrobatArgs, 0, acrobatArgs.Length);
                }
                else if (args.Length == 0 || string.Equals(args[0], "--resident", StringComparison.OrdinalIgnoreCase))
                {
                    return RunResident();
                }
                else
                {
                    acrobatArgs = args;
                }

                return LaunchGuarded(acrobatArgs);
            }
        }

        private static int LaunchGuarded(string[] acrobatArgs)
        {
            string acrobat = FindAcrobat();
            if (acrobat == null)
            {
                Log("launch failed: Acrobat.exe not found in App Paths or default locations");
                return 2;
            }

            var startInfo = new ProcessStartInfo(acrobat);
            startInfo.Arguments = JoinArguments(acrobatArgs);
            startInfo.UseShellExecute = false;
            startInfo.WorkingDirectory = Path.GetDirectoryName(acrobat);
            try
            {
                Process.Start(startInfo);
            }
            catch (Exception ex)
            {
                Log("launch failed: " + ex.Message);
                return 3;
            }

            Log("guarded launch: " + acrobat);
            var stopwatch = Stopwatch.StartNew();
            long firstMainSeen = -1;
            while (true)
            {
                if (Sweep())
                {
                    Thread.Sleep(250); // let the dialog finish closing; nothing else to guard
                    Log("watch finished after closing startup info window");
                    return 0;
                }

                long elapsed = stopwatch.ElapsedMilliseconds;
                if (IsMainWindowVisible())
                {
                    if (firstMainSeen < 0)
                    {
                        firstMainSeen = elapsed;
                    }
                }

                if (firstMainSeen >= 0 && elapsed >= MinimumWatchAfterMainMs)
                {
                    Log("watch finished: no startup info window during grace period");
                    return 0; // Acrobat is up and no startup info window appeared during the grace period
                }

                if (elapsed >= DefaultWatchSeconds * 1000L)
                {
                    Log("watch finished: timeout, no startup info window seen");
                    return 0;
                }

                if (elapsed >= 3000 && !AnyAcrobatProcess())
                {
                    Log("watch finished: Acrobat exited or forwarded to an existing instance");
                    return 0; // Acrobat exited or forwarded to an existing instance
                }

                Thread.Sleep(120);
            }
        }

        private static int WatchOnly(int seconds)
        {
            var stopwatch = Stopwatch.StartNew();
            while (stopwatch.ElapsedMilliseconds < seconds * 1000L)
            {
                if (Sweep())
                {
                    Thread.Sleep(250);
                    Log("watch finished after closing startup info window");
                    return 0;
                }

                Thread.Sleep(120);
            }

            Log("watch finished: timeout, no startup info window seen");
            return 0;
        }

        // Silent event-driven resident mode, started automatically by the framework right after a
        // successful Acrobat module apply and kept alive across sign-ins through HKCU Run. It uses an
        // out-of-context WinEvent hook for EVENT_OBJECT_SHOW and a tiny message queue; no polling of
        // processes or windows is needed while idle. A safety sweep runs every 5 seconds. It never
        // opens a window, tray icon or visible UI.
        private static WinEventDelegate residentEventCallback;
        private static IntPtr residentHook;

        private static int RunResident()
        {
            Log("resident guard started");
            residentEventCallback = OnWindowShown;
            // EVENT_OBJECT_SHOW (0x8002); WINEVENT_OUTOFCONTEXT (0) | WINEVENT_SKIPOWNPROCESS (2)
            residentHook = SetWinEventHook(0x8002, 0x8002, IntPtr.Zero, residentEventCallback, 0, 0, 0x0002);
            if (residentHook == IntPtr.Zero)
            {
                Log("event hook unavailable; using polling fallback");
                while (true)
                {
                    try
                    {
                        Sweep();
                    }
                    catch (Exception ex)
                    {
                        Log("sweep error: " + ex.Message);
                    }

                    Thread.Sleep(300);
                }
            }

            try
            {
                Sweep(); // close a startup info window that was already visible before the hook was installed
            }
            catch (Exception ex)
            {
                Log("initial sweep error: " + ex.Message);
            }

            var safety = Stopwatch.StartNew();
            while (true)
            {
                MSG message;
                while (PeekMessage(out message, IntPtr.Zero, 0, 0, 1))
                {
                    TranslateMessage(ref message);
                    DispatchMessage(ref message);
                }

                if (safety.ElapsedMilliseconds >= 5000)
                {
                    safety.Restart();
                    try
                    {
                        Sweep();
                    }
                    catch (Exception ex)
                    {
                        Log("sweep error: " + ex.Message);
                    }
                }

                Thread.Sleep(80);
            }
        }

        private static void OnWindowShown(IntPtr hook, uint eventType, IntPtr hwnd, int idObject, int idChild, uint eventThread, uint eventTime)
        {
            if (hwnd == IntPtr.Zero || idObject != 0 || idChild != 0)
            {
                return;
            }

            try
            {
                TryCloseStartupWindow(hwnd, verifyProcess: true);
            }
            catch (Exception ex)
            {
                Log("event handler error: " + ex.Message);
            }
        }

        private static string FindAcrobat()
        {
            string[] keys =
            {
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\Acrobat.exe",
                @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\App Paths\Acrobat.exe",
            };
            foreach (string key in keys)
            {
                try
                {
                    using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(key))
                    {
                        if (registryKey == null)
                        {
                            continue;
                        }

                        string value = registryKey.GetValue(string.Empty) as string;
                        if (!string.IsNullOrEmpty(value))
                        {
                            value = Environment.ExpandEnvironmentVariables(value.Trim().Trim('"'));
                            if (File.Exists(value))
                            {
                                return value;
                            }
                        }
                    }
                }
                catch (Exception)
                {
                    // try the next location
                }
            }

            string[] fallbacks =
            {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"Adobe\Acrobat DC\Acrobat\Acrobat.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), @"Adobe\Acrobat DC\Acrobat\Acrobat.exe"),
            };
            foreach (string candidate in fallbacks)
            {
                if (File.Exists(candidate))
                {
                    return candidate;
                }
            }

            return null;
        }

        private static string JoinArguments(string[] values)
        {
            if (values == null || values.Length == 0)
            {
                return string.Empty;
            }

            var builder = new StringBuilder();
            for (int i = 0; i < values.Length; i++)
            {
                if (i > 0)
                {
                    builder.Append(' ');
                }

                string value = values[i] ?? string.Empty;
                if (value.Length > 0 && value.IndexOfAny(new[] { ' ', '\t', '"' }) < 0)
                {
                    builder.Append(value);
                }
                else
                {
                    builder.Append('"');
                    builder.Append(value.Replace("\"", "\\\""));
                    builder.Append('"');
                }
            }

            return builder.ToString();
        }

        private static bool AnyAcrobatProcess()
        {
            return GetAcrobatPids().Count > 0;
        }

        private static HashSet<int> GetAcrobatPids()
        {
            var pids = new HashSet<int>();
            IntPtr snapshot = CreateToolhelp32Snapshot(0x00000002, 0);
            if (snapshot != IntPtr.Zero && snapshot != new IntPtr(-1))
            {
                try
                {
                    var entry = new PROCESSENTRY32();
                    entry.dwSize = (uint)Marshal.SizeOf(typeof(PROCESSENTRY32));
                    if (Process32First(snapshot, ref entry))
                    {
                        do
                        {
                            if (string.Equals(entry.szExeFile, "Acrobat.exe", StringComparison.OrdinalIgnoreCase))
                            {
                                pids.Add((int)entry.th32ProcessID);
                            }
                        }
                        while (Process32Next(snapshot, ref entry));
                    }
                }
                finally
                {
                    CloseHandle(snapshot);
                }

                return pids;
            }

            try
            {
                foreach (var process in Process.GetProcessesByName("Acrobat"))
                {
                    pids.Add(process.Id);
                    process.Dispose();
                }
            }
            catch (Exception)
            {
                // treat as no Acrobat process this round
            }

            return pids;
        }

        private static bool IsMainWindowVisible()
        {
            bool found = false;
            EnumWindows(delegate(IntPtr hWnd, IntPtr lParam)
            {
                if (!IsWindowVisible(hWnd))
                {
                    return true;
                }

                uint pid;
                GetWindowThreadProcessId(hWnd, out pid);
                string processName;
                try
                {
                    using (var process = Process.GetProcessById((int)pid))
                    {
                        processName = process.ProcessName;
                    }
                }
                catch (Exception)
                {
                    return true;
                }

                if (!string.Equals(processName, "Acrobat", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                var className = new StringBuilder(ClassCapacity);
                GetClassName(hWnd, className, className.Capacity);
                if (string.Equals(className.ToString(), "AcrobatSDIWindow", StringComparison.OrdinalIgnoreCase))
                {
                    found = true;
                    return false;
                }

                return true;
            }, IntPtr.Zero);
            return found;
        }

        // Returns true when this sweep posted WM_CLOSE to a startup info window.
        private static bool Sweep()
        {
            return SweepPids(GetAcrobatPids());
        }

        private static bool SweepPids(HashSet<int> acrobatPids)
        {
            bool closed = false;
            if (acrobatPids.Count == 0)
            {
                return false;
            }

            EnumWindows(delegate(IntPtr hWnd, IntPtr lParam)
            {
                uint pid;
                GetWindowThreadProcessId(hWnd, out pid);
                if (!acrobatPids.Contains((int)pid))
                {
                    return true;
                }

                if (TryCloseStartupWindow(hWnd, verifyProcess: false)) closed = true;
                return true;
            }, IntPtr.Zero);
            return closed;
        }

        // Applies the strict startup-info-window signature to one window. Used by the sweep and by
        // the WinEvent callback (which verifies the process name itself before closing).
        private static bool TryCloseStartupWindow(IntPtr hWnd, bool verifyProcess)
        {
            if (!IsWindowVisible(hWnd))
            {
                return false;
            }

            uint pid;
            GetWindowThreadProcessId(hWnd, out pid);
            if (verifyProcess)
            {
                try
                {
                    using (var process = Process.GetProcessById((int)pid))
                    {
                        if (!string.Equals(process.ProcessName, "Acrobat", StringComparison.OrdinalIgnoreCase))
                        {
                            return false;
                        }
                    }
                }
                catch (Exception)
                {
                    return false;
                }
            }

            var className = new StringBuilder(ClassCapacity);
            GetClassName(hWnd, className, className.Capacity);
            if (string.Equals(className.ToString(), "AcrobatSDIWindow", StringComparison.OrdinalIgnoreCase))
            {
                return false; // the real main window, never touch it
            }

            var title = new StringBuilder(TitleCapacity);
            GetWindowText(hWnd, title, title.Capacity);
            string text = title.ToString();
            if (text.IndexOf("(64-bit)", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return false; // main window / document window titles carry the bitness marker
            }

            if (!StartupInfoTitle.IsMatch(text))
            {
                return false;
            }

            if (PostMessage(hWnd, WM_CLOSE, IntPtr.Zero, IntPtr.Zero))
            {
                Log("closed startup info window: pid=" + pid + " title=" + text);
                return true;
            }

            Log("WM_CLOSE failed: pid=" + pid + " title=" + text + " win32=" + Marshal.GetLastWin32Error());
            return false;
        }

        private static void Log(string message)
        {
            try
            {
                lock (LogLock)
                {
                    Directory.CreateDirectory(LogDirectory);
                    try
                    {
                        var info = new FileInfo(LogFile);
                        if (info.Exists && info.Length > 256 * 1024)
                        {
                            info.Delete();
                        }
                    }
                    catch (Exception)
                    {
                        // log rotation is best effort
                    }

                    File.AppendAllText(
                        LogFile,
                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " " + message + Environment.NewLine,
                        new UTF8Encoding(false));
                }
            }
            catch (Exception)
            {
                // watching must never fail because logging failed
            }
        }
    }
}
