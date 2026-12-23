# Testliste vor dem Release

Rauchtest vor jedem Release. Er läuft vollständig auf Windows 11 (x64), immer in einer virtuellen Maschine, nie in einem Konto mit echten Einträgen. Ergebnis mit Datum, Windows-Build und Prüfsumme des ZIP im Release-Issue festhalten.

Getestet wird vor dem Tag mit dem ZIP aus einem Probelauf (Actions → Release → „Run workflow“, mit der Version des Releases). Der Tag baut neu, die Prüfsumme ist dann eine andere. Nach dem Veröffentlichen deshalb den Abschnitt „Erster Start aus dem Download“ mit der Datei vom Release wiederholen.

## Vorbereitung

1. In der Maschine ein lokales Konto ohne Administratorrechte verwenden.
2. Testeinträge anlegen, alle Werte sind erfunden:

   ```powershell
   cmdkey /generic:demo-alt /user:test /pass:test
   cmdkey /add:fileserver.example /user:test /pass:test
   cmdkey /generic:git:https://git.example /user:test /pass:test
   ```

## Erster Start aus dem Download

Genau nach dem Abschnitt „Installation“ der [README](../README.md).

- [ ] ZIP mit dem Browser herunterladen, damit Windows es als Datei aus dem Internet markiert
- [ ] Nur im Probelauf: Das Artefakt braucht eine Anmeldung bei GitHub und ist ein äußeres ZIP `release`. Dieses mit dem Explorer entpacken, darin liegen die App als ZIP und die Release-Notizen
- [ ] `Get-FileHash` liefert die Prüfsumme aus der Release-Beschreibung (im Probelauf: aus den Release-Notizen im Artefakt)
- [ ] `gh attestation verify` ist erfolgreich (erst beim veröffentlichten Release möglich)
- [ ] Entpacken; das ZIP enthält `LICENSE`, `THIRD-PARTY-NOTICES.md` und `nutzungsbedingungen.txt`
- [ ] SmartScreen meldet sich wie beschrieben, „Weitere Informationen“ → „Trotzdem ausführen“ startet die App
- [ ] Die App startet ohne Nachfrage nach Administratorrechten und ohne fehlende Laufzeit
- [ ] Beim ersten Start erscheinen die Nutzungsbedingungen; „Beenden“ und Esc schließen die App, beim nächsten Start wird wieder gefragt
- [ ] „Zustimmen“ ist erst aktiv, nachdem der Text bis zum Ende gescrollt wurde, mit der Maus und nur mit der Tastatur (Ende-Taste)
- [ ] Nach „Zustimmen“ wird auch nach einem Neustart nicht mehr gefragt

## Funktionen

Je einmal in Fjord.

- [ ] Übersicht: „Jetzt analysieren“ läuft durch und zeigt die Anzahl der Einträge, danach auch „Erneut analysieren“
- [ ] Einträge: die drei Testeinträge erscheinen, Suche und Filter wirken, Kennwörter sind nirgends zu sehen
- [ ] Tabellen: dreimal auf einen Spaltenkopf klicken sortiert absteigend, aufsteigend, gar nicht; der Spaltenrand lässt sich mit der Maus ziehen, ohne zu sortieren
- [ ] Bereinigung: Testeinträge wählen, mit Sicherung entfernen; in der Anmeldeinformationsverwaltung sind sie weg
- [ ] Sicherungen: wiederherstellen; die Einträge sind wieder da, beim Windows-Eintrag fragt die App nach dem Kennwort
- [ ] Wiederherstellen über einen vorhandenen Eintrag fragt „behalten“ oder „ersetzen“
- [ ] Sicherung löschen
- [ ] Protokoll zeigt alle Aktionen, der CSV-Export lässt sich öffnen
- [ ] Einstellungen: Schwellenwert, Ausnahme und Datenordner ändern, App neu starten, alles ist erhalten
- [ ] Über CredentialCleaner zeigt Version, alle Komponenten und ihre Lizenztexte

## Darstellung

Je Theme alle sieben Seiten ansehen: nichts abgeschnitten, alles lesbar, mit der Tastatur erreichbar.

- [ ] Fjord
- [ ] Graphit
- [ ] Sand
- [ ] Kontrastdesign von Windows, dazu Accessibility Insights (FastPass) ohne Fehler

Stand 2026-12-23: Das Zustimmungsfenster wurde nicht mit Accessibility Insights geprüft. Ersatzweise geprüft sind
Namen und Rollen der Elemente, die Tab-Reihenfolge und die Textkontraste (rechnerisch aus den Farbwerten der Themes).
