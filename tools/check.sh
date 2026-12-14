#!/bin/sh
set -eu
cd "$(dirname "$0")/.."
mkdir -p artifacts
dotnet restore FileCatalog.sln
dotnet build FileCatalog.sln -c Release --no-restore
dotnet test FileCatalog.sln -c Release --no-build --collect:"XPlat Code Coverage" \
  --logger "trx;LogFileName=tests.trx" --results-directory artifacts/tests
dotnet run --project src/FileCatalog.Cli -c Release --no-build -- --import examples/items.txt
dotnet tool restore
dotnet reportgenerator "-reports:artifacts/tests/**/coverage.cobertura.xml" \
  "-targetdir:artifacts/coverage" "-reporttypes:Html;TextSummary"
dotnet docfx docs/docfx.json
