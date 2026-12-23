# Änderungen

## Unveröffentlicht

- Beim ersten Start wird „Zustimmen“ erst aktiv, wenn die Bedingungen bis zum Ende gescrollt wurden
- Alle Tabellen lassen sich per Klick auf den Spaltenkopf sortieren (absteigend, aufsteigend, aus), und die Spaltenbreiten lassen sich ziehen
- Die App sagt bei Sicherungen jetzt genau, was verschlüsselt ist: die Kennwörter, nicht die Ziele und Benutzernamen

## 0.9.0

Vorabversion zum Ausprobieren.

- Grundgerüst mit sechs Paketen, eigenen Coderegeln, Architekturtests, Themes und CI
- Analyse: liest die Einträge und bewertet sie nach den Regeln veraltet, nicht erreichbar, Duplikat und verwaist
- Sichern, Löschen und Wiederherstellen: Vor dem Löschen entsteht eine zurückgelesene Sicherung mit verschlüsselten Kennwörtern; vorhandene Einträge werden beim Wiederherstellen nur auf Wunsch ersetzt
- Protokoll und Einstellungen; Sicherungen und Protokolleinträge verfallen nach 90 Tagen, die Frist ist einstellbar
- Oberfläche mit Übersicht, Einträgen, Bereinigung, Sicherungen, Protokoll, Einstellungen und „Über“ in den Themes Fjord, Graphit und Sand
- Unterstützt wird Windows 11 (x64), Windows 10 nicht
- Beim ersten Start muss den Bedingungen für die Microsoft-Bestandteile zugestimmt werden
- Auslieferung: Anleitung zum Prüfen des Downloads, Nutzungsbedingungen für die Microsoft-Bestandteile, Probelauf des Release-Workflows und Testliste
- Duplikate auch zwischen Servername und IP-Adresse, wenn beide gespeichert sind; das Protokoll hält auch Analysen und Sicherungen fest; der Datenordner lässt sich ändern; Ausnahmen dürfen einen Stern enthalten
