#!/usr/bin/env bash
# Grade repos/<repo> implementation using hidden oracle xUnit tests.
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
# shellcheck source=_lib.sh
source "$SCRIPT_DIR/_lib.sh"

REPO_ID="${1:-}"
if [[ -z "$REPO_ID" ]]; then
  echo "Usage: $0 <repo-id>" >&2
  exit 1
fi

load_repo_env "$REPO_ID"

if [[ ! -d "$COMMIT0_SOURCE_DIR" ]]; then
  echo "Library source not found: $COMMIT0_SOURCE_DIR" >&2
  exit 1
fi

if [[ ! -d "$COMMIT0_ORACLE_TEST_DIR" ]]; then
  echo "Oracle tests not found. Run scripts/setup.sh $REPO_ID first." >&2
  exit 1
fi

GRADE_DIR="$(mktemp -d)"
cleanup() { rm -rf "$GRADE_DIR"; }
trap cleanup EXIT

echo "Grading $COMMIT0_WORKSPACE with hidden oracle tests..."

# Mirror oracle layout so MTP/xUnit v3 test discovery works.
cp -a "$COMMIT0_ORACLE_DIR/." "$GRADE_DIR/"
LIB_DIR_REL="$(dirname "$COMMIT0_LIBRARY_PROJECT")"
rm -rf "$GRADE_DIR/$LIB_DIR_REL"
cp -a "$COMMIT0_SOURCE_DIR" "$GRADE_DIR/$LIB_DIR_REL"
rm -rf "$GRADE_DIR/.git"

run_hidden_tests "$GRADE_DIR" "$COMMIT0_HIDDEN_TEST_PROJECT"
