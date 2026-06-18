#!/usr/bin/env bash
# Copy oracle xUnit scenario logic into visible Reqnroll project (strips [Fact], renames namespace).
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

if [[ ! -d "$COMMIT0_ORACLE_TEST_DIR" ]]; then
  echo "Oracle tests not found: $COMMIT0_ORACLE_TEST_DIR" >&2
  echo "Run scripts/setup.sh $REPO_ID first." >&2
  exit 1
fi

declare -A SCENARIO_RENAMES=()
if [[ -n "$COMMIT0_SCENARIO_RENAMES" ]]; then
  IFS=',' read -ra rename_pairs <<< "$COMMIT0_SCENARIO_RENAMES"
  for pair in "${rename_pairs[@]}"; do
    [[ -z "$pair" ]] && continue
    src="${pair%%=*}"
    dest="${pair#*=}"
    SCENARIO_RENAMES["$src"]="$dest"
  done
fi

declare -A SCENARIO_EXCLUDES=()
if [[ -n "$COMMIT0_SCENARIO_EXCLUDES" ]]; then
  IFS=',' read -ra exclude_names <<< "$COMMIT0_SCENARIO_EXCLUDES"
  for name in "${exclude_names[@]}"; do
    [[ -z "$name" ]] && continue
    SCENARIO_EXCLUDES["$name"]=1
  done
fi

apply_namespace_rewrites() {
  local file="$1"
  python3 - "$file" "$COMMIT0_NAMESPACE_REWRITES" <<'PY'
import pathlib
import sys

path = pathlib.Path(sys.argv[1])
rewrites = sys.argv[2]
text = path.read_text(encoding="utf-8")
for pair in rewrites.split(","):
    if not pair:
        continue
    src, dst = pair.split("=", 1)
    text = text.replace(src, dst)
text = "\n".join(
    line
    for line in text.splitlines()
    if line.strip() != "[Fact]" and line.strip() != "using Xunit.Abstractions;"
)
import re

text = re.sub(
    r"\n\s*private readonly ITestOutputHelper _output;\n\n\s*public \w+\(ITestOutputHelper output\) => _output = output;\n",
    "\n",
    text,
)
text = re.sub(r"^\s*\[(Fact|Theory|InlineData|MemberData|ClassData)([^\]]*\])?\]\s*\n", "", text, flags=re.MULTILINE)
path.write_text(text + ("\n" if text and not text.endswith("\n") else ""), encoding="utf-8")
PY
}

rm -rf "$COMMIT0_SCENARIOS_DIR"
mkdir -p "$COMMIT0_SCENARIOS_DIR"

synced=0
while IFS= read -r file; do
  base="$(basename "$file")"
  if [[ -n "${SCENARIO_EXCLUDES[$base]:-}" ]]; then
    continue
  fi

  rel="${file#"$COMMIT0_ORACLE_TEST_DIR"/}"
  if [[ -n "${COMMIT0_SCENARIO_EXCLUDE_PATHS:-}" ]]; then
    IFS=',' read -ra exclude_paths <<< "$COMMIT0_SCENARIO_EXCLUDE_PATHS"
    skip=false
    for path_prefix in "${exclude_paths[@]}"; do
      [[ -z "$path_prefix" ]] && continue
      if [[ "$rel" == "$path_prefix/"* ]] || [[ "$rel" == "$path_prefix" ]]; then
        skip=true
        break
      fi
    done
    if [[ "$skip" == true ]]; then
      continue
    fi
  fi
  dest_name="$(basename "$rel")"
  if [[ -n "${SCENARIO_RENAMES[$dest_name]:-}" ]]; then
    rel="$(dirname "$rel")/${SCENARIO_RENAMES[$dest_name]}"
  fi

  dest="$COMMIT0_SCENARIOS_DIR/$rel"
  mkdir -p "$(dirname "$dest")"
  cp "$file" "$dest"
  apply_namespace_rewrites "$dest"
  synced=$((synced + 1))
done < <(find "$COMMIT0_ORACLE_TEST_DIR" -name '*.cs' -type f ! -path '*/obj/*' ! -path '*/bin/*' | sort)

echo "Synced $synced scenario files to $COMMIT0_SCENARIOS_DIR"
