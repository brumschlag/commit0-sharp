#!/usr/bin/env python3
"""Write harness.json for a Reqnroll specs project from manifest.yaml."""

from __future__ import annotations

import json
import pathlib
import sys

try:
    import yaml
except ImportError as exc:  # pragma: no cover
    raise SystemExit("PyYAML is required. Install with: pip install pyyaml") from exc


def main() -> None:
    if len(sys.argv) != 2:
        raise SystemExit(f"Usage: {pathlib.Path(sys.argv[0]).name} <repo-id>")

    repo_id = sys.argv[1]
    root = pathlib.Path(__file__).resolve().parent.parent
    manifest = yaml.safe_load((root / "manifest.yaml").read_text(encoding="utf-8"))
    repo = next(r for r in manifest["repos"] if r["id"] == repo_id)
    specs = repo["specs"]
    harness = specs.get("harness") or {}

    payload = {
        "repoId": repo_id,
        "repoName": repo.get("name", repo_id),
        "implementationPathSegments": harness.get("implementation_path_segments", []),
        "readmeExampleClasses": harness.get("readme_example_classes", {}),
    }

    output = root / specs["dir"] / "harness.json"
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(json.dumps(payload, indent=2) + "\n", encoding="utf-8")
    print(f"Wrote harness config: {output}")


if __name__ == "__main__":
    main()
