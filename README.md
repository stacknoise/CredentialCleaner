# CredentialCleaner

Windows remembers the passwords you use for network drives, websites and programs. Over the years, a lot of them pile up: the old server at work, a program you removed long ago, the same login saved twice.

CredentialCleaner helps you tidy up. It shows you which saved logins you probably no longer need, tells you why, and removes only what you choose.

> **Not ready yet.** CredentialCleaner is still being built, and there is nothing to download so far. This page describes what the first version will do.

## What it will do for you

- **Find what is left over:** logins that have not changed in a long time, exist twice, or belong to programs you no longer have. It also points out servers it cannot reach.
- **Explain every suggestion**, so you can decide for yourself.
- **Make a backup first.** If you remove something by mistake, you can bring it back. For some Windows logins you will have to type the password again, and the app tells you so beforehand.
- **Leave important entries alone.** Logins that Windows itself needs are protected.

## Installation

There is no download yet. This is how it will work once the first version is out.

1. Download `CredentialCleaner-x.y.z.zip` from the [releases page](https://github.com/stacknoise/CredentialCleaner/releases).
2. Check the file. The app is not signed, so Windows cannot tell you who made it. Open PowerShell in your download folder and compare the result with the checksum in the release description:

   ```powershell
   Get-FileHash .\CredentialCleaner-x.y.z.zip -Algorithm SHA256
   ```

3. If you have the [GitHub CLI](https://cli.github.com/) and are signed in, you can also confirm that the file was built from this project:

   ```powershell
   gh attestation verify .\CredentialCleaner-x.y.z.zip --repo stacknoise/CredentialCleaner
   ```

4. Unpack the ZIP and open `CredentialCleaner.App.exe`. Windows shows "Windows protected your PC" the first time. Only if your checks were successful, choose "More info" and then "Run anyway".

Good to know:

- **Smart App Control:** if it is turned on in Windows 11, it blocks the app. We do not recommend turning it off.
- **Virus scanners:** an unsigned tool that reads and deletes saved logins may be reported as suspicious. You can report a false alarm to your scanner's maker, for Microsoft Defender at <https://www.microsoft.com/wdsi/filesubmission>.
- **Removing it:** delete the folder you unpacked. Settings, backups and log are kept separately, by default in `%LOCALAPPDATA%\CredentialCleaner`, and you can delete them there. While you use the app, it removes backups and log entries older than 90 days; you can change that period.
- **Microsoft components:** the ZIP contains software from Microsoft with [its own terms](docs/nutzungsbedingungen.txt). The app asks you to agree to them when you start it for the first time.

## Your passwords stay private

- Passwords are never shown on screen.
- Nothing is uploaded. The app only uses the network to check whether a server still exists, and you can turn that off.
- Backups are encrypted and can normally only be opened with your Windows account on your PC.

## What you need

A 64-bit PC with Windows 10 (version 22H2) or Windows 11 and an Intel or AMD processor. You do not need to be an administrator. The app itself will be in German at first.

About Windows 10: the app has **not been tested** on Windows 10, and Microsoft [does not officially support](https://github.com/dotnet/core/blob/main/release-notes/11.0/supported-os.md) the technology it is built on (.NET 11) on that version. Microsoft has also ended regular support for Windows 10 itself.

## Questions and problems

Found a mistake or have an idea? [Open an issue](https://github.com/stacknoise/CredentialCleaner/issues/new/choose). Please never include real passwords, user names or server names. If you find a security problem, [report it privately](https://github.com/stacknoise/CredentialCleaner/security/advisories/new).

## For developers

Want to help build it? Start with [CONTRIBUTING.md](CONTRIBUTING.md) (in German).

## License

CredentialCleaner is free to use under the [MIT License](LICENSE). It also contains [software from others](THIRD-PARTY-NOTICES.md).
