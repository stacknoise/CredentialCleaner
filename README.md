# CredentialCleaner

**Tidy up the logins Windows has saved for you.**

Windows remembers the passwords you use for network drives, websites and programs. Over the years, a lot of them pile up: the old server at work, a program you removed long ago, the same login saved twice. CredentialCleaner shows you which ones you probably no longer need, tells you why, and removes only what you choose.

![The overview page after a check: number of saved logins and cleanup suggestions](docs/images/overview.png)

*The pictures show the app with made-up example data. The app is in German for now.*

> **Early test version.** Version 0.9.0 is a pre-release. It really deletes the logins you confirm, so keep the backup option on. Version 1.0.0 will follow after testing.

**Manual:** [English](docs/user-guide.md) · [Deutsch](docs/benutzerhandbuch.md)

## How it works

1. **Check.** Press "Jetzt analysieren" (Analyze now). This only reads; nothing changes.
2. **Choose.** Look through the suggestions. Each one comes with its reason.
3. **Remove.** Confirm your choice. Unless you turn it off, a backup is made first, so you can bring entries back.

![The list of saved logins with a reason for each suggestion](docs/images/entries.png)

## What it looks for

| Finding | What it means | Selected for you? |
| --- | --- | --- |
| Duplicate (*Duplikat*) | The same login is saved more than once. The newest one stays. | Yes, if it is clearly the same service |
| Left behind (*Verwaist*) | Belongs to a program you no longer have. For now this knows Adobe and OneDrive. | Yes |
| Old (*Veraltet*) | Not changed for a long time (12 months, adjustable). | No, you decide |
| Not reachable (*Nicht erreichbar*) | The server name cannot be found right now. | No, you decide |

Logins that Windows and your Microsoft account need are locked, and you can add your own exceptions.

## Download and start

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
5. On the first start, the app asks you to agree to [Microsoft's terms](docs/nutzungsbedingungen.txt) for the Microsoft software it contains.

**You need** a PC with Windows 11 and an Intel or AMD processor (64-bit). You do not need to be an administrator. Windows 10 is not supported.

## Your passwords stay private

- Saved passwords are never shown on screen.
- Nothing is uploaded. The app uses the network only to check whether a server name still exists, and you can turn that off.
- Passwords in a backup are encrypted and can normally only be opened with your Windows account on your PC. The server and user names in backups and in the log are **not** encrypted, so do not pass these files on.
- Windows does not hand out the passwords of Windows logins (for example for network drives). A backup cannot contain them; you type them again after restoring. The app tells you before it removes anything.

## Good to know

- **Smart App Control:** if it is turned on in Windows 11, it blocks the app. We do not recommend turning it off.
- **Virus scanners:** an unsigned tool that reads and deletes saved logins may be reported as suspicious. You can report a false alarm to your scanner's maker, for Microsoft Defender at <https://www.microsoft.com/wdsi/filesubmission>.
- **Removing the app:** delete the folder you unpacked. Settings, backups and log are kept separately, by default in `%LOCALAPPDATA%\CredentialCleaner`, and you can delete them there.
- **Old backups:** backups and log entries older than 90 days are removed automatically when the app starts. You can change that period.

## Questions and problems

Found a mistake or have an idea? [Open an issue](https://github.com/stacknoise/CredentialCleaner/issues/new/choose). Please never include real passwords, user names or server names. If you find a security problem, [report it privately](https://github.com/stacknoise/CredentialCleaner/security/advisories/new).

## For developers

Want to help build it? Start with [CONTRIBUTING.md](CONTRIBUTING.md) (in German).

## License

CredentialCleaner is free to use under the [MIT License](LICENSE). It also contains [software from others](THIRD-PARTY-NOTICES.md).
