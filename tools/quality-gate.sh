#!/usr/bin/env bash
# Alle lokalen Prüfungen aus Gate 1 und Gate 2, im Pre-Push-Hook und in der CI gleich.
set -euo pipefail
cd "$(dirname "$0")/.."

readonly min_line_coverage=90
readonly min_branch_coverage=80
readonly min_view_model_coverage=70
readonly view_models=CredentialCleaner.App.ViewModels.*
readonly results=artifacts/tests

rm -rf "$results"
dotnet tool restore
dotnet restore --locked-mode
dotnet build --configuration Release --no-restore
# Ohne die Konfiguration des Builds fehlt der erzeugte XAML-Code und jeder Klick-Handler gälte als ungenutzt.
Configuration=Release dotnet format --verify-no-changes --no-restore
dotnet test --configuration Release --no-build --settings coverlet.runsettings \
  --collect "XPlat Code Coverage" --results-directory "$results"
dotnet reportgenerator "-reports:$results/**/coverage.cobertura.xml" -targetdir:artifacts/coverage \
  "-reporttypes:TextSummary" "-classfilters:-$view_models" \
  "minimumCoverageThresholds:lineCoverage=$min_line_coverage" \
  "minimumCoverageThresholds:branchCoverage=$min_branch_coverage"
dotnet reportgenerator "-reports:$results/**/coverage.cobertura.xml" -targetdir:artifacts/coverage-view-models \
  "-reporttypes:TextSummary" "-classfilters:+$view_models" \
  "minimumCoverageThresholds:lineCoverage=$min_view_model_coverage"
dotnet run --project tools/CredentialCleaner.Notices --configuration Release --no-build -- --check
