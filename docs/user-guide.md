# CredentialCleaner – User Guide

For version 0.9.0 · [Deutsche Fassung](benutzerhandbuch.md)

CredentialCleaner tidies up the logins Windows has saved for your user account. The app is in German for now, so this guide shows each German label in **bold** with its meaning. The pictures show made-up example data.

**Contents:** [Before you start](#before-you-start) · [First start](#first-start) · [Check your logins](#check-your-logins) · [Findings](#findings) · [Choose entries](#choose-entries) · [Clean up](#clean-up) · [Restore](#restore) · [Log](#log) · [Settings](#settings) · [Privacy](#privacy) · [Troubleshooting](#troubleshooting) · [Remove the app](#remove-the-app)

## Before you start

You need Windows 11 on an Intel or AMD PC (x64). Windows 10 is not supported. You do not need to be an administrator.

The [README](../README.md#download-and-start) explains how to download, check and start the app.

CredentialCleaner only sees the logins of the Windows account you are signed in with. Windows shows the same entries in "Credential Manager".

## First start

On the first start you see the terms for the Microsoft software the app contains. **Zustimmen** (agree) becomes active once you have scrolled to the end of the text (with the keyboard: move to the text box and press End) and opens the app. **Beenden** (quit) closes it.

The pages on the left are:

| Label | Page |
| --- | --- |
| **Übersicht** | Overview |
| **Einträge** | Entries |
| **Bereinigung** | Cleanup |
| **Sicherungen** | Backups |
| **Protokoll** | Log |
| **Einstellungen** | Settings |
| **Über CredentialCleaner** | About |

## Check your logins

On the overview, press **Jetzt analysieren** (analyze now). The app reads your entries, checks the server names and rates everything. Nothing is changed. You can cancel the check.

![Overview after the check](images/overview.png)

You then see how many entries there are (**Einträge gesamt**), how many are suggested for removal (**Bereinigungsvorschläge**), how many are fine (**Unauffällig**) and how many are protected (**Geschützte Systemeinträge**). Below that are the findings by rule (**Ansehen** opens the matching list), the entries by type and the date of your last backup.

## Findings

| Label | Meaning | Selected for you? |
| --- | --- | --- |
| **Duplikat** (duplicate) | Same type, same user, same server. The newest entry stays. | Yes, if it is the same service |
| **Verwaist** (left behind) | Belongs to a program that is no longer installed. For now this knows Adobe and OneDrive. | Yes |
| **Veraltet** (old) | Not changed for a while (12 months by default). Not changed is not the same as not used: an old entry may still be needed. | No |
| **Nicht erreichbar** (not reachable) | The server name cannot be found right now, for example without your VPN. | No |
| **Geschützt** (protected) | A system entry or one of your exceptions. It cannot be selected. | Locked |
| **Unauffällig** (fine) | Nothing found. | No |

A duplicate is only a hint if the two entries differ in the service (such as another protocol or path) or if a date is missing. Web logins have no date: they are never marked as old and never selected as duplicates. A server name and its IP address count as the same server if both are saved, the match is unambiguous and the reachability check is on.

## Tables

You can sort and resize every table in the app.

- **Sort:** click a column header once for descending, again for ascending, and a third time to switch sorting off. The **Wahl** (choice) column cannot be sorted.
- **Column width:** drag the line to the right of a column header. With the keyboard, move to the line with Tab and press the left and right arrow keys. The neighbouring column shrinks or grows by the same amount, so the table stays as wide as before.

Sorting and widths last until you close the app.

## Choose entries

![List of entries with the reason for each](images/entries.png)

The **Einträge** page shows target, user, type, last change, finding and reason for every entry. Left-behind entries and suggested duplicates are already ticked; duplicates that are only a hint are not.

- Search by target or user in the box at the top right, or filter by finding.
- **Alle Vorschläge wählen** (select all suggestions) ticks what the app suggests. **Auswahl aufheben** (clear selection) removes all ticks.
- **Bereinigung prüfen** (review cleanup) takes you to the next step. Nothing is deleted yet.

## Clean up

![Confirmation before deleting](images/cleanup.png)

Check the list. **Vorher eine Sicherung anlegen** (make a backup first) is ticked; leave it that way. Without a backup nothing can be brought back.

What can be restored depends on the type:

- **Vollständig wiederherstellbar** (fully restorable): most entries, including the password.
- **Kennwort beim Wiederherstellen neu eingeben** (type the password again): Windows logins, for example for network drives or Remote Desktop. Windows does not hand out their passwords. Make sure you know the password.

The button **… entfernen** (remove) deletes. You then see for each entry whether it was removed (**Entfernt**), skipped (**Übersprungen**) or failed (**Fehlgeschlagen**). An entry is skipped, for example, if it has changed since the check. If the backup fails, nothing at all is deleted.

![Result of the cleanup](images/result.png)

A program whose login was removed will ask for it again the next time it connects.

## Restore

![Backups page](images/backups.png)

1. Open **Sicherungen** and pick the backup by its date.
2. Tick the entries and press **Auswahl wiederherstellen** (restore selection).
3. If an entry already exists, choose **Vorhandenen behalten** (keep the existing one) or **Durch die Sicherung ersetzen** (replace it with the backup). Whatever is replaced is backed up first.
4. For Windows logins you can type the password again. It is required if you replace an existing entry. Without it, Windows asks for it the next time you connect.

**Sicherung löschen** (delete backup) removes a backup for good. Backups are also deleted automatically, when the app starts, after the period you set; the date is shown at the top of the page.

Backups are tied to your Windows account. They are not a way to move logins to another PC.

## Log

![Log page](images/log.png)

**Protokoll** lists checks, backups and removed, skipped and restored entries, newest first. It never contains passwords. **Als CSV exportieren** (export as CSV) writes a file you can open in Excel.

## Settings

![Settings page](images/settings.png)

Changes are saved at once. Changes to the detection apply from the next check.

| Label | What it does | Default |
| --- | --- | --- |
| **Als veraltet gilt ein Eintrag nach** | How long without change counts as old: 6, 12, 24 or 36 months | 12 months |
| **Erreichbarkeit der Ziele prüfen** | Looks up server names. When off, the app does not use the network. | on |
| **Duplikate erkennen** | The duplicate rule | on |
| **Verwaiste Einträge erkennen** | The left-behind rule | on |
| **Sicherung vor jeder Bereinigung vorauswählen** | Pre-tick the backup box | on |
| **Sicherungen und Protokoll aufbewahren für** | Keep backups and log for 30 days, 90 days, 1 year or without limit. Older ones are deleted when the app starts. | 90 days |
| **Ordner ändern** | Moves backups and log. Settings stay in the default folder. A folder that already holds CredentialCleaner data is refused. | `%LOCALAPPDATA%\CredentialCleaner` |
| **Darstellung** | Look: System, Fjord (light, cool), Graphit (dark) or Sand (light, warm). A Windows contrast theme takes precedence. | System |
| **Ausnahmen** | Targets that are never suggested. `*` stands for any characters; upper and lower case do not matter. Example: `TERMSRV/*.company.example` | none |

## Privacy

- Saved passwords are never shown.
- Nothing is uploaded. The only network use is looking up server names, and you can turn it off.
- In backups, passwords, comments and extra fields are encrypted by Windows (DPAPI). **Targets and user names are readable in backups, the log and the CSV export.** Do not pass these files on.

## Troubleshooting

| Problem | What to do |
| --- | --- |
| "Windows protected your PC" | Check the file first as described in the [README](../README.md#download-and-start), then "More info" → "Run anyway". |
| Smart App Control blocks the app | The app will not run. We do not recommend turning the protection off. |
| Many entries are **Nicht erreichbar** | Connect your VPN or network and check again. |
| **Seit der Analyse geändert** (changed since the check) | Run the check again and look at the entry once more. |
| The settings file is damaged | The app does not overwrite it. Fix `settings.json` in the default folder and restart. If you delete the file, the defaults apply again, and backups and log entries older than 90 days are deleted when the app starts. So copy the `backups` folder somewhere safe first. Your exceptions and a folder you chose are forgotten. |
| A login is missing after cleaning up | Restore it under **Sicherungen**. |

Mistakes or ideas: [open an issue](https://github.com/stacknoise/CredentialCleaner/issues/new/choose), without real passwords, user names or server names.

## Remove the app

Delete the folder you unpacked. Settings, backups and log are kept separately, by default in `%LOCALAPPDATA%\CredentialCleaner`. Delete them only when you no longer want to restore anything.
