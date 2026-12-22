# CredentialCleaner

Windows remembers the passwords you use for network drives, websites and programs. Over the years, a lot of them pile up: the old server at work, a program you removed long ago, the same login saved twice.

CredentialCleaner helps you tidy up. It shows you which saved logins you probably no longer need, tells you why, and removes only what you choose.

> **Not ready yet.** CredentialCleaner is still being built, and there is nothing to download so far. This page describes what the first version will do.

## What it will do for you

- **Find what is left over:** logins that have not changed in a long time, exist twice, or belong to programs you no longer have. It also points out servers it cannot reach.
- **Explain every suggestion**, so you can decide for yourself.
- **Make a backup first.** If you remove something by mistake, you can bring it back. For some Windows logins you will have to type the password again, and the app tells you so beforehand.
- **Leave important entries alone.** Logins that Windows itself needs are protected.

## Your passwords stay private

- Passwords are never shown on screen.
- Nothing is uploaded. The app only uses the network to check whether a server still exists, and you can turn that off.
- Backups are encrypted and can normally only be opened with your Windows account on your PC.

## What you need

A 64-bit PC with Windows 10 or Windows 11 and an Intel or AMD processor. You do not need to be an administrator. The app itself will be in German at first.

## Questions and problems

Found a mistake or have an idea? [Open an issue](https://github.com/stacknoise/CredentialCleaner/issues/new/choose). Please never include real passwords, user names or server names. If you find a security problem, [report it privately](https://github.com/stacknoise/CredentialCleaner/security/advisories/new).

## For developers

Want to help build it? Start with [CONTRIBUTING.md](CONTRIBUTING.md) (in German).

## License

CredentialCleaner is free to use under the [MIT License](LICENSE). It also contains [software from others](THIRD-PARTY-NOTICES.md).
