# Mitarbeiten

## Sprache

Commits, Branches, Pull Requests und Issues sind englisch, ebenso die README und alle Bezeichner im Code. Oberfläche, übrige Dokumentation und Kommentare sind deutsch.

## Einrichten

Voraussetzungen sind Windows, Git und das .NET-11-SDK.

```powershell
git config core.hooksPath .githooks
dotnet build
dotnet test
```

Der erste Befehl sorgt dafür, dass vor jedem Push `bash tools/quality-gate.sh` läuft. Die CI prüft dasselbe und zusätzlich auf doppelten Code und Geheimnisse. Den Aufbau des Codes beschreibt [docs/architektur.md](docs/architektur.md).

## Coderegeln

Sie gelten für Produktiv- und Testcode. Ausnahmen per Kommentar oder Attribut gibt es nicht.

| Regel | Prüfung |
| --- | --- |
| Keine Zahlen, Zeichenketten oder Zeichen in Methodenrümpfen, erlaubt sind `true`, `false`, `null` und `nameof` | CC0001 |
| Methoden höchstens 20 Zeilen, von der Signatur bis zur letzten Zeile | CC0002 |
| Typen höchstens 200 Zeilen, alle Teile zusammen | CC0003 |
| Keine Regel und keine Nullprüfung im Code abschalten | CC0004 |
| Zyklomatische Komplexität höchstens 10 | CA1502 |
| Kein doppelter Code ab 50 Token | PMD CPD |
| Paketgrenzen | Architekturtests |
| Stil, Nullprüfung, Warnungen als Fehler | Build |

Außerdem:

- Eine Konstante beschreibt ihre Bedeutung, nicht ihren Wert. Konstanten stehen je Thema in einer eigenen Klasse, eine Sammelklasse `Constants` gibt es nicht.
- Datenobjekte sind unveränderliche `record`-Typen.
- Berechnung und Seiteneffekt stehen nie in derselben Methode.
- Erwartbare Fehler kommen als `Result<T>` zurück, Ausnahmen bleiben Programmierfehlern vorbehalten.
- Keine rohen Zeichenketten mit `"""`: PMD CPD kann solche Dateien nicht lesen und die Prüfung schlägt fehl.
- Von Werkzeugen erzeugter Code ist von den Regeln ausgenommen.

Schwellen stehen in `.editorconfig`, `CodeMetricsConfig.txt` und `tools/quality-gate.sh`, die für doppelten Code in `.github/workflows/ci.yml`. Sie ändern sich nur über einen eigenen Pull Request.

## Ablauf

1. Branch von `main` anlegen: `feature/`, `fix/` oder `chore/`.
2. Pull Request öffnen und die Vorlage ausfüllen.
3. Jemand, der den Code nicht geschrieben hat, prüft ihn und hält das Ergebnis im Pull Request fest. Eine formale Freigabe ist nicht Pflicht.
4. Gemergt wird per Squash, wenn alle Prüfungen grün und alle Befunde erledigt sind.

Ändern sich ausgelieferte Pakete, muss der Verwendungsnachweis neu erzeugt werden:

```powershell
dotnet run --project tools/CredentialCleaner.Notices
```

Eine unbekannte oder nicht erlaubte Lizenz bricht diesen Schritt ab. Die erlaubten Lizenzen stehen in `tools/licenses/allowed-licenses.json`.

## Ende einer Etappe

Die Mutationstests der Regeln laufen nicht in der CI. Sie brechen unter 80 % ab:

```powershell
dotnet tool restore
cd tests/CredentialCleaner.Core.Tests
dotnet stryker --output ../../artifacts/mutation
```

Die Befunde für einen echten Anmeldespeicher zeigt ein Entwicklungswerkzeug. Es liest nur und wird nicht ausgeliefert. Im eigenen Konto startet es nur, wer die Ausgabe selbst sieht; weitergegeben werden höchstens die Anzahlen (zusätzlich `--counts`):

```powershell
dotnet run --project tools/CredentialCleaner.Inspect -- --read-store
```

## Release

1. `Version` in `Directory.Build.props` setzen, in `CHANGELOG.md` eine Überschrift `## x.y.z` anlegen und mergen.
2. Die [Testliste](docs/testliste.md) auf Windows 10 und 11 mit dem ZIP eines Probelaufs durchgehen: Actions → Release → „Run workflow“. Keine offenen schweren Fehler.
3. Danach den Tag `vx.y.z` auf `main` setzen. Der Workflow baut, erzeugt den Build-Nachweis und veröffentlicht.

## Testdaten

Tests und Beispiele enthalten nur erfundene Daten.

Schreibende Tests am Anmeldespeicher stehen in `tests/CredentialCleaner.Windows.StoreTests` und laufen nur auf den Testrechnern von GitHub. Ein gewöhnliches `dotnet test` führt sie nicht aus, und außerhalb von GitHub brechen sie vor dem ersten Zugriff ab. Sie fassen nur selbst angelegte Einträge mit eigenem Präfix an.

## Verhalten

Wir gehen respektvoll miteinander um und kritisieren Code, nicht Menschen. Beleidigungen, Belästigung und das Veröffentlichen privater Daten werden nicht geduldet. Wer sich nicht daran hält, kann ausgeschlossen werden.
