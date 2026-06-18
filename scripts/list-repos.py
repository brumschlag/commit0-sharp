#!/usr/bin/env python3
"""List repo ids from manifest.yaml."""

from __future__ import annotations

import pathlib
import sys

try:
    import yaml
except ImportError as exc:  # pragma: no cover
    raise SystemExit("PyYAML is required. Install with: pip install pyyaml") from exc


def main() -> None:
    root = pathlib.Path(__file__).resolve().parent.parent
    manifest = yaml.safe_load((root / "manifest.yaml").read_text(encoding="utf-8"))
    repos = manifest.get("repos") or []
    for repo in repos:
        if isinstance(repo, dict) and repo.get("id"):
            print(repo["id"])


if __name__ == "__main__":
    main()
