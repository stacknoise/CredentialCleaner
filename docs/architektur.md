# Architektur

Sechs Pakete, alle Abhängigkeiten zeigen nach innen. Die Fachlogik kennt weder Windows noch Dateien noch die Oberfläche.

| Paket | Aufgabe | Darf kennen |
| --- | --- | --- |
| `Domain` | Einträge, Befunde, `Result<T>` | nichts |
| `Analysis` | Regeln als reine Funktionen | `Domain` |
| `Application` | Anwendungsfälle und Schnittstellen für alles Externe | `Domain`, `Analysis` |
| `Windows` | Anmeldespeicher, DPAPI, Namensauflösung | `Domain`, `Application` |
| `Storage` | Sicherungen, Protokoll und Einstellungen als Dateien | `Domain`, `Application` |
| `App` | Oberfläche mit WinUI 3, baut beim Start alles zusammen | alle |

`PackageDependencyTests` prüft diese Tabelle. Dieselben Schichten stehen für CodeSkimr in `.codeskimr.toml`; ändert sich die Tabelle, ändern sich alle drei. Ein Paket `Common` oder `Utils` gibt es nicht: Gemeinsamer Code gehört in das innerste Paket, das ihn fachlich besitzt.

Zusätzlich kennt CodeSkimr die Schichten `Tests`, `Tools` und `Inspect`. Kommt ein neuer Namensraum dazu, werden die Schichten im selben Pull Request nachgezogen.

Dazu kommen drei Werkzeuge, die nicht ausgeliefert werden:

- `tools/CredentialCleaner.Analyzers`: die eigenen Coderegeln, läuft in jedem Build
- `tools/CredentialCleaner.Notices`: erzeugt den Verwendungsnachweis
- `tools/CredentialCleaner.Inspect`: zeigt die Befunde ohne Oberfläche, nur für die Entwicklung

## Änderungen am Speicher

Der Anmeldespeicher ist doppelt umhüllt: `AuditedCredentialStore` protokolliert jede Änderung, `DatePreservingCredentialStore` merkt sich das ursprüngliche Änderungsdatum wiederhergestellter Einträge. Ohne dieses Datum gälte ein alter Eintrag nach dem Zurückschreiben als der neueste.

Gelöscht wird erst, wenn die Sicherung geschrieben, zurückgelesen und entschlüsselbar ist. Dasselbe gilt für Einträge, die beim Wiederherstellen ersetzt werden. Die Daten liegen als JSON-Dateien in einem Ordner, den die App beim Start vorgibt. Kennwörter, Kommentar, Alias und Zusatzfelder stehen nur mit DPAPI verschlüsselt darin, Ziele und Benutzernamen im Klartext.

## Themes

Farbwerte stehen nur unter `src/CredentialCleaner.App/Themes`. Alle anderen Dateien verwenden die Schlüssel über `ThemeResource`. Tests prüfen das, die Vollständigkeit der drei Themes und einen Kontrast von mindestens 4,5:1.

Die Steuerelemente von Windows bekommen ihre Farben über `Services/ControlBrushes.cs` von denselben Pinseln.

## Oberfläche

Die Logik der Seiten liegt unter `src/CredentialCleaner.App/ViewModels` und kennt WinUI nicht. `CredentialCleaner.App.Tests` übersetzt diese Dateien mit und prüft sie mit den echten Texten aus `Resources.resw`. Die Ansichten unter `Views` und `Controls` binden nur daran. Verknüpft wird alles in `Composition/CompositionRoot.cs`.

## Beispieldaten

Mit `-p:DemoData=true` ersetzt die App Anmeldespeicher, Namensauflösung und Programmliste durch erfundene Daten aus `Demo`; `Platform` wird dann nicht übersetzt. Ihre Dateien liegen unter `%ProgramData%\CredentialCleaner-Demo`. Bildschirmfotos und Vorführungen entstehen nur mit diesem Bau.

```powershell
dotnet run --project src/CredentialCleaner.App -p:DemoData=true
```
