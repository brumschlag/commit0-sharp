#!/usr/bin/env python3
"""Add InternalsVisibleToProject entry to a library csproj for the visible specs assembly."""

from __future__ import annotations

import pathlib
import sys


def main() -> None:
    if len(sys.argv) != 3:
        raise SystemExit(f"Usage: {pathlib.Path(sys.argv[0]).name} <csproj-path> <assembly-name>")

    csproj = pathlib.Path(sys.argv[1])
    assembly = sys.argv[2]
    text = csproj.read_text(encoding="utf-8")
    marker = f'<InternalsVisibleToProject Include="{assembly}" />'
    if marker in text:
        return

    anchor = "  </ItemGroup>"
    insertion = f"    {marker}\n"
    if anchor not in text:
        raise SystemExit(f"Could not find insertion point in {csproj}")

    text = text.replace(anchor, insertion + anchor, 1)
    csproj.write_text(text, encoding="utf-8")
    print(f"Added InternalsVisibleTo for {assembly} in {csproj}")


if __name__ == "__main__":
    main()
