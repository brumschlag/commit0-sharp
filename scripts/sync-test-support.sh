#!/usr/bin/env bash
# Copy oracle test-support projects referenced by visible Reqnroll scenarios.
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

python3 - "$REPO_ID" "$COMMIT0_ROOT" <<'PY'
import pathlib
import shutil
import sys

import yaml

repo_id = sys.argv[1]
root = pathlib.Path(sys.argv[2])
manifest = yaml.safe_load((root / "manifest.yaml").read_text(encoding="utf-8"))
repo = next(r for r in manifest["repos"] if r["id"] == repo_id)
specs = repo.get("specs") or {}
entries = specs.get("test_support") or []
if not entries:
    sys.exit(0)

oracle_root = root / manifest.get("oracle_dir", "../commit0-sharp-oracle")
if not oracle_root.is_absolute():
    oracle_root = (root / oracle_root).resolve()
oracle_dir = oracle_root / repo_id

for entry in entries:
    src = oracle_dir / entry["oracle_path"]
    dest = root / entry["workspace_path"]
    if not src.is_dir():
        raise SystemExit(f"Oracle test support not found: {src}")
    if dest.exists():
        shutil.rmtree(dest)
    shutil.copytree(src, dest)
    print(f"Synced test support: {dest.relative_to(root)}")

    csproj = dest / f"{dest.name}.csproj"
    if csproj.is_file():
        text = csproj.read_text(encoding="utf-8")
        text = text.replace(
            r'<ProjectReference Include="..\..\src\Polly.Core\Polly.Core.csproj" />',
            r'<ProjectReference Include="../../../../repos/polly/src/Polly.Core/Polly.Core.csproj" />',
        )
        text = text.replace(
            "<PackageReference Include=\"Microsoft.Extensions.DependencyInjection\" />",
            '<PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="10.0.0" />',
        )
        text = text.replace(
            "<PackageReference Include=\"Microsoft.Extensions.Logging\" />",
            '<PackageReference Include="Microsoft.Extensions.Logging" Version="10.0.0" />',
        )
        text = text.replace(
            "<PackageReference Include=\"Microsoft.Extensions.Logging.Abstractions\" />",
            '<PackageReference Include="Microsoft.Extensions.Logging.Abstractions" Version="10.0.0" />',
        )
        text = text.replace(
            "<PackageReference Include=\"NSubstitute\" />",
            '<PackageReference Include="NSubstitute" Version="5.3.0" />',
        )
        csproj.write_text(text, encoding="utf-8")

    if dest.name == "Helpers" or "Helpers" in str(dest):
        for cs_file in dest.rglob("*.cs"):
            text = cs_file.read_text(encoding="utf-8")
            text = text.replace("Polly.Core.Tests.Helpers", "Polly.Specs.Scenarios.Helpers")
            cs_file.write_text(text, encoding="utf-8")
PY
