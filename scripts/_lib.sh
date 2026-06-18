#!/usr/bin/env bash
# Shared helpers for manifest-driven harness scripts.
set -euo pipefail

commit0_root() {
  cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd
}

load_repo_env() {
  local repo_id="$1"
  if [[ -z "$repo_id" ]]; then
    echo "load_repo_env: repo id required" >&2
    return 1
  fi

  COMMIT0_ROOT="$(commit0_root)"
  eval "$(python3 "$COMMIT0_ROOT/scripts/manifest-query.py" "$repo_id")"
  COMMIT0_ORACLE_ROOT="$("$COMMIT0_ROOT/scripts/oracle-path.sh")"
  COMMIT0_ORACLE_DIR="$COMMIT0_ORACLE_ROOT/$COMMIT0_REPO_ID"
  COMMIT0_ORACLE_TEST_DIR="$COMMIT0_ORACLE_DIR/$COMMIT0_TEST_DIR"
}

run_hidden_tests() {
  local work_dir="$1"
  local test_project_rel="$2"
  local test_project_abs="$work_dir/$test_project_rel"

  if [[ ! -f "$test_project_abs" ]]; then
    echo "Test project not found: $test_project_abs" >&2
    return 1
  fi

  cd "$work_dir"
  if grep -q 'TestingPlatformDotnetTestSupport' "$test_project_abs"; then
    dotnet test --project "$test_project_rel" -c Release
  else
    dotnet test "$test_project_rel" -c Release
  fi
}
