# CredentialCleaner – Benutzerhandbuch

Für Version 0.9.0 · [English version](user-guide.md)

CredentialCleaner räumt die Anmeldeinformationen auf, die Windows für dein Benutzerkonto gespeichert hat. Die Bilder zeigen erfundene Beispieldaten.

**Inhalt:** [Vor dem Start](#vor-dem-start) · [Erster Start](#erster-start) · [Analysieren](#analysieren) · [Befunde](#befunde) · [Einträge auswählen](#einträge-auswählen) · [Bereinigen](#bereinigen) · [Wiederherstellen](#wiederherstellen) · [Protokoll](#protokoll) · [Einstellungen](#einstellungen) · [Datenschutz](#datenschutz) · [Probleme lösen](#probleme-lösen) · [App entfernen](#app-entfernen)

## Vor dem Start

Du brauchst Windows 11 (x64). Windows 10 wird nicht unterstützt. Administratorrechte sind nicht nötig.

Wie du die Datei herunterlädst, prüfst und startest, steht in der [Installationsanleitung](installation.md).

CredentialCleaner sieht nur die Einträge des angemeldeten Windows-Kontos. Dieselben Einträge zeigt Windows in der „Anmeldeinformationsverwaltung“.

## Erster Start

Beim ersten Start erscheinen die Nutzungsbedingungen für die enthaltenen Bestandteile von Microsoft. „Zustimmen“ wird aktiv, sobald du im Text bis zum Ende gescrollt hast (mit der Tastatur: ins Textfeld wechseln und Ende drücken), und öffnet die App. „Beenden“ schließt sie.

Links findest du die Seiten **Übersicht**, **Einträge**, **Bereinigung**, **Sicherungen**, **Protokoll**, **Einstellungen** und **Über CredentialCleaner**.

## Analysieren

Klicke auf der Übersicht auf **Jetzt analysieren**. Die App liest die Einträge, prüft die Servernamen und bewertet alles. Dabei wird nichts verändert. Du kannst die Analyse abbrechen.

![Übersicht nach der Analyse](images/overview.png)

Danach siehst du:

- wie viele Einträge es gibt, wie viele zum Entfernen vorgeschlagen werden, wie viele unauffällig und wie viele geschützt sind,
- die Befunde nach Regel; **Ansehen** öffnet die passende Liste,
- die Einträge nach Typ und das Datum der letzten Sicherung.

## Befunde

| Befund | Bedeutung | Vorausgewählt |
| --- | --- | --- |
| **Duplikat** | Gleicher Typ, gleicher Benutzer, gleicher Server. Der neueste Eintrag bleibt. | Ja, wenn es derselbe Dienst ist |
| **Verwaist** | Gehört zu einem Programm, das nicht mehr installiert ist. Erkannt werden derzeit Adobe und OneDrive. | Ja |
| **Veraltet** | Seit längerem nicht geändert (Vorgabe 12 Monate). Geändert heißt nicht benutzt: Ein alter Eintrag kann noch gebraucht werden. | Nein |
| **Nicht erreichbar** | Der Servername lässt sich gerade nicht auflösen, etwa ohne VPN. | Nein |
| **Geschützt** | Systemeintrag oder eigene Ausnahme. Lässt sich nicht auswählen. | Gesperrt |
| **Unauffällig** | Kein Befund. | Nein |

Ein Duplikat ist nur ein Hinweis, wenn sich die beiden Einträge im Dienst unterscheiden (etwa anderes Protokoll oder anderer Pfad) oder wenn ein Änderungsdatum fehlt. Webanmeldeinformationen haben kein Datum: Sie gelten nie als veraltet und werden nicht als Duplikat vorausgewählt. Ein Servername und seine IP-Adresse gelten als derselbe Server, wenn beide gespeichert sind, die Zuordnung eindeutig ist und die Erreichbarkeit geprüft wird.

## Tabellen

Alle Tabellen der App lassen sich sortieren und in der Breite anpassen.

- **Sortieren:** Ein Klick auf einen Spaltenkopf sortiert absteigend, der zweite aufsteigend, der dritte schaltet die Sortierung wieder aus. Die Spalte **Wahl** lässt sich nicht sortieren.
- **Spaltenbreite:** Ziehe den Strich rechts neben einem Spaltenkopf. Mit der Tastatur: den Strich mit Tab ansteuern und die Pfeiltasten links und rechts drücken. Die Nachbarspalte wird um so viel schmaler oder breiter, die Tabelle bleibt gleich breit.

Sortierung und Breiten gelten, bis du die App schließt.

## Einträge auswählen

![Liste der Einträge mit Begründung](images/entries.png)

Auf der Seite **Einträge** steht zu jedem Eintrag Ziel, Benutzer, Typ, Änderungsdatum, Befund und Begründung. Verwaiste Einträge und vorgeschlagene Duplikate sind schon angehakt; Duplikate, die nur ein Hinweis sind, nicht.

- Suche oben rechts nach Ziel oder Benutzer, oder filtere nach Befund.
- **Alle Vorschläge wählen** hakt die vorgeschlagenen Einträge an, **Auswahl aufheben** entfernt alle Haken.
- **Bereinigung prüfen** führt zum nächsten Schritt. Gelöscht wird hier noch nichts.

## Bereinigen

![Bestätigung vor dem Löschen](images/cleanup.png)

Prüfe die Liste. **Vorher eine Sicherung anlegen** ist vorausgewählt; lass den Haken gesetzt. Ohne Sicherung lässt sich nichts zurückholen.

Was sich zurückholen lässt, hängt vom Typ ab:

- **Vollständig wiederherstellbar:** die meisten Einträge, mit Kennwort.
- **Kennwort beim Wiederherstellen neu eingeben:** Windows-Anmeldeinformationen, etwa für Netzlaufwerke oder Remotedesktop. Windows gibt deren Kennwörter nicht heraus. Stelle sicher, dass du das Kennwort kennst.

Mit **… entfernen** wird gelöscht. Danach siehst du je Eintrag, ob er entfernt, übersprungen oder fehlgeschlagen ist. Übersprungen wird zum Beispiel ein Eintrag, der sich seit der Analyse geändert hat. Scheitert die Sicherung, wird gar nichts gelöscht.

![Ergebnis der Bereinigung](images/result.png)

Programme, deren Eintrag entfernt wurde, fragen beim nächsten Verbinden erneut nach den Zugangsdaten.

## Wiederherstellen

![Seite Sicherungen](images/backups.png)

1. Öffne **Sicherungen** und wähle die Sicherung nach ihrem Datum.
2. Hake die Einträge an und klicke auf **Auswahl wiederherstellen**.
3. Gibt es einen Eintrag schon, entscheide: **Vorhandenen behalten** oder **Durch die Sicherung ersetzen**. Was ersetzt wird, wird vorher gesichert.
4. Bei Windows-Anmeldeinformationen kannst du das Kennwort neu eingeben. Ersetzt du einen vorhandenen Eintrag, ist es Pflicht. Ohne Kennwort fragt Windows beim nächsten Verbinden danach.

**Sicherung löschen** entfernt eine Sicherung endgültig. Sicherungen werden außerdem nach der eingestellten Frist beim Start der App automatisch gelöscht; das Datum steht oben auf der Seite.

Sicherungen sind an dein Windows-Konto gebunden. Sie eignen sich nicht, um Einträge auf einen anderen Rechner zu übertragen.

## Protokoll

![Protokoll](images/log.png)

Das **Protokoll** zeigt Analysen, Sicherungen, entfernte, übersprungene und wiederhergestellte Einträge, die neueste Aktion zuerst. Kennwörter stehen nie darin. **Als CSV exportieren** schreibt eine Datei, die sich mit Excel öffnen lässt.

## Einstellungen

![Einstellungen](images/settings.png)

Änderungen werden sofort gespeichert. Änderungen an der Erkennung gelten ab der nächsten Analyse.

| Einstellung | Wirkung | Vorgabe |
| --- | --- | --- |
| Als veraltet gilt ein Eintrag nach | 6, 12, 24 oder 36 Monate ohne Änderung | 12 Monate |
| Erreichbarkeit der Ziele prüfen | Löst Servernamen auf. Ausgeschaltet gibt es keine Netzwerkaktivität. | an |
| Duplikate erkennen | Regel „Duplikat“ | an |
| Verwaiste Einträge erkennen | Regel „Verwaist“ | an |
| Sicherung vor jeder Bereinigung vorauswählen | Haken im Bestätigungsschritt | an |
| Sicherungen und Protokoll aufbewahren für | 30 Tage, 90 Tage, 1 Jahr oder unbegrenzt. Älteres wird beim Start der App gelöscht. | 90 Tage |
| Ordner ändern | Verschiebt Sicherungen und Protokoll. Die Einstellungen bleiben im Standardordner. Ein Ordner, der schon Daten von CredentialCleaner enthält, wird abgelehnt. | `%LOCALAPPDATA%\CredentialCleaner` |
| Darstellung | System, Fjord, Graphit oder Sand. Ein Kontrastdesign von Windows hat Vorrang. | System |
| Ausnahmen | Ziele, die nie vorgeschlagen werden. `*` steht für beliebige Zeichen, Groß- und Kleinschreibung zählt nicht. Beispiel: `TERMSRV/*.firma.example` | keine |

## Datenschutz

- Gespeicherte Kennwörter werden nie angezeigt.
- Nichts wird hochgeladen. Ins Netz geht nur die Auflösung der Servernamen, und die ist abschaltbar.
- In Sicherungen sind Kennwörter, Kommentare und Zusatzfelder mit Windows verschlüsselt (DPAPI). **Ziele und Benutzernamen stehen in Sicherungen, Protokoll und CSV-Export lesbar.** Gib diese Dateien nicht weiter.

## Probleme lösen

| Problem | Was du tun kannst |
| --- | --- |
| „Der Computer wurde durch Windows geschützt“ | Erst die Datei prüfen wie in der [Installationsanleitung](installation.md), dann „Weitere Informationen“ → „Trotzdem ausführen“. |
| Smart App Control blockiert die App | Die App läuft dann nicht. Wir raten nicht dazu, den Schutz abzuschalten. |
| Viele Einträge „Nicht erreichbar“ | VPN oder Netzwerk verbinden und erneut analysieren. |
| „Seit der Analyse geändert“ | Erneut analysieren und den Eintrag noch einmal prüfen. |
| Die Einstellungsdatei ist beschädigt | Die App überschreibt sie nicht. Korrigiere `settings.json` im Standardordner und starte neu. Löschst du die Datei, gelten wieder die Vorgaben, und beim Start werden Sicherungen und Protokolleinträge gelöscht, die älter als 90 Tage sind. Kopiere deshalb vorher den Ordner `backups` an einen sicheren Ort. Ausnahmen und ein selbst gewählter Ordner gehen verloren. |
| Ein Eintrag fehlt nach dem Löschen | Unter **Sicherungen** wiederherstellen. |

Fehler oder Ideen: [Issue anlegen](https://github.com/stacknoise/CredentialCleaner/issues/new/choose), bitte ohne echte Kennwörter, Benutzer- oder Servernamen.

## App entfernen

Lösche den entpackten Ordner. Einstellungen, Sicherungen und Protokoll liegen getrennt davon, ohne Änderung in `%LOCALAPPDATA%\CredentialCleaner`. Lösche sie erst, wenn du nichts mehr wiederherstellen willst.
