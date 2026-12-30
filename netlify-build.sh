#!/usr/bin/env bash
# Bygger WebGUI på Netlify: installerar .NET 8 SDK och wasm-tools (för SQLite i WebAssembly)
set -euo pipefail

export DOTNET_ROOT="$HOME/.dotnet"
export PATH="$DOTNET_ROOT:$PATH"
export DOTNET_CLI_TELEMETRY_OPTOUT=1
export DOTNET_NOLOGO=1

if ! command -v dotnet >/dev/null || ! dotnet --list-sdks | grep -q '^8\.'; then
    curl -sSL https://dot.net/v1/dotnet-install.sh -o /tmp/dotnet-install.sh
    bash /tmp/dotnet-install.sh --channel 8.0 --install-dir "$DOTNET_ROOT"
fi

dotnet workload install wasm-tools --skip-manifest-update
dotnet publish WebGUI/WebGUI.csproj -c Release -o out
