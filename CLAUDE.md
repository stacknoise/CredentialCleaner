# Hinweise für Claude

Verbindlich sind die [Coderegeln und der Ablauf](CONTRIBUTING.md) und die [Architektur](docs/architektur.md).

## CodeSkimr

Das Projekt ist in CodeSkimr unter dem Namen CredentialCleaner indexiert. Frage den MCP-Server `codeskimr`, bevor du viele Dateien liest. Als Client-Name dient `CredentialCleaner`.

1. Vor neuem Code: `find_similar_code` und `find_constants`, Vorhandenes wiederverwenden.
2. Vor der Änderung eines Symbols: `get_context`, dann `find_usages`, `impact_of_change` und `find_tests`.
3. Nach der Änderung: `verify_change`, offene Punkte beheben, die genannten Tests ausführen.

Steht `snapshot.stale` auf `true`, zuerst `rescan` aufrufen. Eine leere Liste beweist nicht, dass ein Symbol ungenutzt ist. Ressourcenschlüssel der Themes liest CodeSkimr nicht, suche sie selbst.

## Grenzen

- Schreibende Tests am Anmeldespeicher (`CredentialCleaner.Windows.StoreTests`) laufen nur auf den Testrechnern von GitHub, nie auf einem Entwicklungsrechner.
- Keine echten Ziele, Benutzernamen, lokalen Pfade oder Rechnernamen einchecken.
- Vor jedem Push `bash tools/quality-gate.sh`.
