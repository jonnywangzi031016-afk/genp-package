# Legal Disclaimer

Last updated: 2026-12-27

**genp-package is an independent, community-maintained collection of package data for the generic Patchbay host. It is provided strictly for educational, research, interoperability testing, and archival purposes only.**

> **Important**
>
> This repository is **not affiliated with, endorsed by, sponsored by, or connected to Adobe Inc., any Adobe product or service, the original GenP project, the Patchbay host project, or any other vendor, publisher, community, or distributor.**
>
> We **do not encourage or support** software piracy, copyright infringement, unauthorized access, or any unlawful use. Do not use this repository or its packages unless you own the affected software and devices or have clear permission to modify them, and unless your intended use is lawful in your jurisdiction.

## 1. Purpose and Scope

- `genp-package` is **not** a copy of, and does not contain, the Patchbay host application. Patchbay is a separate open-source project distributed from its own repository.
- This repository contains package metadata, declarative patch-rule data, checksums, documentation, and a compiled generic file-patching framework container (`.pbfw`) with its unpacked files. It does not contain Adobe installers, license keys, account credentials, or complete third-party applications.
- The rules and profiles describe file-level modifications that may change application behavior, including licensing-related behavior. They are intended for controlled testing of software you are authorized to modify. They are not a general-purpose license grant and do not make any use authorized by the software vendor.
- Package names, hashes, and compatibility notes are factual identifiers or observations. Inclusion of a product does not imply that every feature, build, or component is covered or supported.

## 2. No Warranty

This repository and all files in it are provided **"AS IS"** and **"AS AVAILABLE"**, without warranties or conditions of any kind, whether express, implied, or statutory. To the fullest extent permitted by law, the authors and contributors disclaim all warranties, including merchantability, fitness for a particular purpose, title, non-infringement, accuracy, completeness, compatibility, availability, and uninterrupted or error-free operation. No statement in the documentation is a promise that a patch will work, remain available, or produce a particular result.

## 3. User Responsibilities and Risks

By downloading, installing, importing, or using any part of this repository, you acknowledge and accept that:

1. **You are solely responsible** for determining whether your use is lawful and permitted. Modifying proprietary software may violate software licenses, terms of service, subscription agreements, or local laws. Lack of technical protection measures or availability of a rule does not create permission.
2. Use this material only on software, devices, accounts, and files that **you own or are explicitly authorized to modify**. Do not use it on another person's system or to evade access controls for unlawful purposes.
3. **Always back up important files and use an isolated test environment first.** File patching can corrupt binaries, cause crashes, break updates or online services, and prevent an application from starting. Recovery, rollback, or undo receipts are best-effort features and are not guaranteed.
4. Some modules are **partial, inherited, or version-specific**. Exact original and patched hashes apply only to the named builds. Changes made by the software vendor, patch failure, previous third-party modifications, or different regional builds can invalidate results.
5. You are responsible for inspecting package contents, verifying checksums, and understanding any rule before applying it. Do not run or import packages from untrusted mirrors or modified forks.

## 4. Known Coverage Limitations

- The repository is intentionally limited to modules that were checked against software installed on the maintainer's test machine. It is not a complete catalog for every Adobe product or version.
- **Coverage is limited to recorded hashes and versions.** The Creative Cloud module includes an exact `HDpim.dll 6.11.1.6` profile whose recovered original validates with an Adobe Authenticode signature and whose patched output matches the reviewed hash. This does not claim compatibility with other HDpim builds, future updates, or every Creative Cloud component. Any file not matching a listed original or patched hash is outside the reviewed profile set.
- Inherited modules that were not verified locally have been removed to avoid misleading claims. Historical material under development branches or archives is not a supported release.

## 5. Limitation of Liability

To the fullest extent permitted by applicable law, the authors, maintainers, and contributors shall **not be liable** for any direct, indirect, incidental, special, consequential, exemplary, or punitive damages, or for any loss of data, profits, revenue, goodwill, access, or business, service interruption, software or hardware damage, license termination, legal claims, fines, or other harm arising from or related to this repository, even if advised of the possibility of such damage.

## 6. Third-Party Names, Material, and Licensing

- All product names, trademarks, service marks, and logos are the property of their respective owners and are used only for identification and compatibility reference.
- The MIT License in this repository applies to the original repository packaging, documentation, metadata, and rule expressions contributed here. It does **not** grant any license to third-party software, trademarks, binaries, or other material owned by others, and it cannot waive third-party rights or contractual obligations.
- If you redistribute this repository or modified packages, you are responsible for complying with all applicable licenses and notices. Nothing in this repository grants permission to distribute proprietary software, license keys, or third-party copyrighted material.

## 7. No Support or Endorsement

The maintainers do not provide legal advice, do not guarantee that any package is safe, complete, accurate, or suitable for your circumstances, and do not endorse third-party forks, mirrors, or repackaged installers. No support obligation arises from publication of this repository.

**If you do not agree with this disclaimer, do not download, install, import, or use this repository or any package from it.**
