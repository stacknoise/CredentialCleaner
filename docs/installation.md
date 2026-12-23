## Download prüfen und starten

CredentialCleaner läuft unter Windows 11 (x64). Windows 10 wird nicht unterstützt.

CredentialCleaner ist nicht signiert. Windows kennt den Herausgeber deshalb nicht. Prüfe die Datei, bevor du sie startest.

1. **Prüfsumme:** Der Wert muss mit dem in der Release-Beschreibung übereinstimmen.

   ```powershell
   Get-FileHash .\CredentialCleaner-x.y.z.zip -Algorithm SHA256
   ```

2. **Build-Nachweis:** Er belegt, dass der Release-Workflow dieses Repositorys die Datei gebaut hat.

   ```powershell
   gh attestation verify .\CredentialCleaner-x.y.z.zip --repo stacknoise/CredentialCleaner
   ```

3. **Starten:** Entpacke das ZIP und öffne `CredentialCleaner.App.exe`. SmartScreen meldet beim ersten Start „Der Computer wurde durch Windows geschützt“. Nur wenn beide Prüfungen erfolgreich waren: „Weitere Informationen“ und dann „Trotzdem ausführen“.

**Nutzungsbedingungen:** Mit dem Benutzen stimmst du auch den Bedingungen in `nutzungsbedingungen.txt` im ZIP zu, denn die App enthält Bestandteile von Microsoft.

**Smart App Control:** Ist es unter Windows 11 aktiv, blockiert es die App. Wir raten nicht dazu, es abzuschalten.

**Virenscanner:** Ein unsigniertes Werkzeug, das Anmeldeinformationen liest und löscht, kann als verdächtig gemeldet werden. Melde einen Fehlalarm beim Hersteller des Virenscanners, bei Microsoft Defender über <https://www.microsoft.com/wdsi/filesubmission>.
