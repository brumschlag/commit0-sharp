#!/usr/bin/env bash
# Resolves the oracle (gold reference) directory — outside the agent workspace.
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"

if [[ -n "${COMMIT0_SHARP_ORACLE:-}" ]]; then
  echo "${COMMIT0_SHARP_ORACLE%/}"
  exit 0
fi

if [[ -f "$ROOT/oracle.path" ]]; then
  oracle_path="$(tr -d '[:space:]' < "$ROOT/oracle.path")"
  if [[ "$oracle_path" != /* ]]; then
    oracle_path="$ROOT/$oracle_path"
  fi
  echo "${oracle_path%/}"
  exit 0
fi

echo "${ROOT%/}/../commit0-sharp-oracle"
