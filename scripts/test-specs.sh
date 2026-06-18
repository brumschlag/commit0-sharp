#!/usr/bin/env bash
# Run visible Reqnroll/Gherkin tests against repos/<repo> implementation.
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
# shellcheck source=_lib.sh
source "$SCRIPT_DIR/_lib.sh"

REPO_ID="${1:-scrutor}"
load_repo_env "$REPO_ID"

SPECS_ASSEMBLY="$(basename "$COMMIT0_SPECS_PROJECT" .csproj)"
SPECS_DLL="$COMMIT0_SPECS_DIR/bin/Release/net10.0/${SPECS_ASSEMBLY}.dll"

if [[ ! -f "$COMMIT0_SPECS_PROJECT" ]]; then
  echo "Reqnroll project not found: $COMMIT0_SPECS_PROJECT" >&2
  exit 1
fi

echo "Running visible Gherkin specs for $COMMIT0_REPO_NAME..."
dotnet build "$COMMIT0_SPECS_PROJECT" -c Release --nologo -v q
dotnet vstest "$SPECS_DLL" --logger "console;verbosity=normal"
