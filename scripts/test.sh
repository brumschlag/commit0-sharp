#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
# shellcheck source=_lib.sh
source "$SCRIPT_DIR/_lib.sh"

if [[ $# -ne 2 ]]; then
  echo "Usage: $0 <oracle|repos> <repo-id>" >&2
  echo "Example: $0 repos scrutor" >&2
  echo "Repos: $(python3 "$SCRIPT_DIR/list-repos.py" | tr '\n' ' ')" >&2
  exit 1
fi

KIND="$1"
REPO_ID="$2"
load_repo_env "$REPO_ID"

case "$KIND" in
  oracle|reference)
    TEST_PROJECT="$COMMIT0_ORACLE_DIR/$COMMIT0_HIDDEN_TEST_PROJECT"
    if [[ ! -f "$TEST_PROJECT" ]]; then
      echo "Oracle test project not found: $TEST_PROJECT" >&2
      exit 1
    fi
    echo "Running hidden oracle tests in $COMMIT0_ORACLE_DIR ..."
    run_hidden_tests "$COMMIT0_ORACLE_DIR" "$COMMIT0_HIDDEN_TEST_PROJECT"
    ;;
  repos)
    exec "$SCRIPT_DIR/grade-repos.sh" "$REPO_ID"
    ;;
  *)
    echo "Unknown kind: $KIND (use oracle or repos)" >&2
    exit 1
    ;;
esac
