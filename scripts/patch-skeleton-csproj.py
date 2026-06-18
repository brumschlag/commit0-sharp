#!/usr/bin/env python3
"""Append NoWarn codes to a library csproj after skeleton generation."""

from __future__ import annotations

import pathlib
import sys
import xml.etree.ElementTree as ET


def main() -> None:
    if len(sys.argv) != 3:
        raise SystemExit(f"Usage: {pathlib.Path(sys.argv[0]).name} <csproj-path> <no-warn-codes>")

    csproj_path = pathlib.Path(sys.argv[1])
    no_warn_codes = sys.argv[2].strip()
    if not no_warn_codes:
        return

    if not csproj_path.is_file():
        raise SystemExit(f"Project file not found: {csproj_path}")

    ET.register_namespace("", "http://schemas.microsoft.com/developer/msbuild/2003")
    tree = ET.parse(csproj_path)
    root = tree.getroot()
    property_group = root.find("PropertyGroup")
    if property_group is None:
        property_group = ET.SubElement(root, "PropertyGroup")

    existing = property_group.find("NoWarn")
    if existing is None:
        existing = ET.SubElement(property_group, "NoWarn")
        existing.text = "$(NoWarn)"

    for code in no_warn_codes.split(";"):
        code = code.strip()
        if code and code not in existing.text:
            existing.text = f"{existing.text};{code}"

    tree.write(csproj_path, encoding="utf-8", xml_declaration=True)
    print(f"Patched NoWarn in {csproj_path}")


if __name__ == "__main__":
    main()
