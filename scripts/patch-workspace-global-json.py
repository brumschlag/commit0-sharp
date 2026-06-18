#!/usr/bin/env python3
"""Patch agent workspace global.json to use an installed SDK version."""

from __future__ import annotations

import json
import pathlib
import sys


def main() -> None:
    if len(sys.argv) != 3:
        raise SystemExit(f"Usage: {pathlib.Path(sys.argv[0]).name} <workspace-dir> <sdk-version>")

    workspace = pathlib.Path(sys.argv[1])
    sdk_version = sys.argv[2]
    global_json = workspace / "global.json"

    if not global_json.is_file():
        return

    data = json.loads(global_json.read_text(encoding="utf-8"))
    sdk = data.setdefault("sdk", {})
    sdk["version"] = sdk_version
    sdk["rollForward"] = "latestFeature"
    global_json.write_text(json.dumps(data, indent=2) + "\n", encoding="utf-8")
    print(f"Patched global.json SDK version to {sdk_version}")


if __name__ == "__main__":
    main()
