#!/usr/bin/env bash
# Load manifest exports for a repo id into the current shell.
set -euo pipefail

if [[ $# -ne 1 ]]; then
  echo "Usage: source $0 <repo-id>" >&2
  echo "Example: eval \"\$(./scripts/repo-env.sh scrutor)\"" >&2
  return 1 2>/dev/null || exit 1
fi

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
python3 "$ROOT/scripts/manifest-query.py" "$1"
