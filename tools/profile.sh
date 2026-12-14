#!/bin/sh
# Запускать из корня решения: sh tools/profile.sh [число_строк].
set -eu
cd "$(dirname "$0")/.."
count=${1:-1000000}
mkdir -p artifacts
dotnet tool restore
dotnet build FileCatalog.sln -c Release
python3 tools/generate-input.py --count "$count"
app=src/FileCatalog.Cli/bin/Release/net10.0/FileCatalog.Cli.dll
dotnet "$app" --import artifacts/profile-input.txt --metrics artifacts/import-metrics.json
dotnet trace collect --profile dotnet-sampled-thread-time,dotnet-common \
  --output artifacts/cpu.nettrace -- dotnet "$app" --import artifacts/profile-input.txt
dotnet trace report artifacts/cpu.nettrace topN -n 15 --inclusive > artifacts/cpu-top.txt
dotnet counters collect --format json --counters System.Runtime \
  --output artifacts/runtime-counters.json -- dotnet "$app" --import artifacts/profile-input.txt
printf 'Результаты: artifacts/import-metrics.json, cpu.nettrace, cpu-top.txt, runtime-counters.json\n'
