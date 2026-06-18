#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
# shellcheck source=_lib.sh
source "$SCRIPT_DIR/_lib.sh"

REPO_ID="${1:-}"
if [[ -z "$REPO_ID" ]]; then
  echo "Usage: $0 <repo-id>" >&2
  echo "Repos: $(python3 "$SCRIPT_DIR/list-repos.py" | tr '\n' ' ')" >&2
  exit 1
fi

load_repo_env "$REPO_ID"
GHERKIN_GEN="$COMMIT0_ROOT/tools/GherkinGenerator/bin/Release/net8.0/GherkinGenerator.dll"

dotnet build "$COMMIT0_ROOT/tools/GherkinGenerator/GherkinGenerator.csproj" -c Release -v q

if [[ ! -d "$COMMIT0_ORACLE_TEST_DIR" ]]; then
  echo "Oracle tests not found. Run scripts/setup.sh $REPO_ID first." >&2
  exit 1
fi

mkdir -p "$COMMIT0_GHERKIN_DIR"
rm -f "$COMMIT0_GHERKIN_DIR"/*.feature
COMMIT0_REPO_ID="$REPO_ID" COMMIT0_REPO_NAME="$COMMIT0_REPO_NAME" \
COMMIT0_SCENARIO_EXCLUDE_PATHS="${COMMIT0_SCENARIO_EXCLUDE_PATHS:-}" \
COMMIT0_SCENARIO_EXCLUDES="${COMMIT0_SCENARIO_EXCLUDES:-}" \
  dotnet "$GHERKIN_GEN" \
  "$COMMIT0_ORACLE_TEST_DIR" \
  "$COMMIT0_SPEC_FILE" \
  "$COMMIT0_GHERKIN_DIR"

mkdir -p "$COMMIT0_FEATURES_DIR"
rm -f "$COMMIT0_FEATURES_DIR"/*.feature "$COMMIT0_FEATURES_DIR"/*.feature.cs
cp "$COMMIT0_GHERKIN_DIR"/*.feature "$COMMIT0_FEATURES_DIR/"

echo "Regenerated Gherkin in $COMMIT0_GHERKIN_DIR"
echo "Copied features to $COMMIT0_FEATURES_DIR"
