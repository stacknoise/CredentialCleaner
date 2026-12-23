# Testliste vor dem Release

Rauchtest aus Gate 4. Er läuft vollständig auf Windows 10 22H2 und auf Windows 11 (beide x64), immer in einer virtuellen Maschine, nie in einem Konto mit echten Einträgen. Ergebnis mit Datum, Windows-Build und Prüfsumme des ZIP im Release-Issue festhalten.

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
- [ ] `Get-FileHash` liefert die Prüfsumme aus der Release-Beschreibung (im Probelauf: aus den Release-Notizen im Artefakt)
- [ ] `gh attestation verify` ist erfolgreich (erst beim veröffentlichten Release möglich)
- [ ] Entpacken; das ZIP enthält `LICENSE`, `THIRD-PARTY-NOTICES.md` und `nutzungsbedingungen.txt`
- [ ] SmartScreen meldet sich wie beschrieben, „Weitere Informationen“ → „Trotzdem ausführen“ startet die App
- [ ] Die App startet ohne Nachfrage nach Administratorrechten und ohne fehlende Laufzeit

## Funktionen

Je einmal in Fjord.

- [ ] Übersicht zeigt die Anzahl der Einträge, „Erneut analysieren“ läuft durch
- [ ] Einträge: die drei Testeinträge erscheinen, Suche und Filter wirken, Kennwörter sind nirgends zu sehen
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
