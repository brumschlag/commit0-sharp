#!/usr/bin/env python3
"""Emit shell exports for a manifest repo entry."""

from __future__ import annotations

import pathlib
import shlex
import sys

try:
    import yaml
except ImportError as exc:  # pragma: no cover
    raise SystemExit("PyYAML is required. Install with: pip install pyyaml") from exc


def _quote(value: str) -> str:
    return shlex.quote(value)


def _load_manifest(root: pathlib.Path) -> dict:
    manifest_path = root / "manifest.yaml"
    if not manifest_path.is_file():
        raise SystemExit(f"Manifest not found: {manifest_path}")
    data = yaml.safe_load(manifest_path.read_text(encoding="utf-8"))
    if not isinstance(data, dict):
        raise SystemExit("Invalid manifest.yaml: expected mapping at root")
    return data


def _find_repo(manifest: dict, repo_id: str) -> dict:
    repos = manifest.get("repos")
    if not isinstance(repos, list):
        raise SystemExit("Invalid manifest.yaml: missing repos list")

    for repo in repos:
        if isinstance(repo, dict) and repo.get("id") == repo_id:
            return repo

    known = ", ".join(
        sorted(str(r.get("id")) for r in repos if isinstance(r, dict) and r.get("id"))
    )
    raise SystemExit(f"Unknown repo id '{repo_id}'. Known repos: {known}")


def _resolve_oracle_root(root: pathlib.Path, manifest: dict) -> pathlib.Path:
    oracle_path = manifest.get("oracle_dir", "../commit0-sharp-oracle")
    path = pathlib.Path(oracle_path)
    if not path.is_absolute():
        path = (root / path).resolve()
    return path


def main() -> None:
    if len(sys.argv) != 2:
        raise SystemExit(f"Usage: {pathlib.Path(sys.argv[0]).name} <repo-id>")

    repo_id = sys.argv[1]
    root = pathlib.Path(__file__).resolve().parent.parent
    manifest = _load_manifest(root)
    repo = _find_repo(manifest, repo_id)
    oracle_root = _resolve_oracle_root(root, manifest)
    specs = repo.get("specs") or {}

    exports = {
        "COMMIT0_REPO_ID": repo_id,
        "COMMIT0_REPO_NAME": str(repo.get("name", repo_id)),
        "COMMIT0_ROOT": str(root),
        "COMMIT0_ORACLE_ROOT": str(oracle_root),
        "COMMIT0_ORACLE_DIR": str(oracle_root / repo_id),
        "COMMIT0_UPSTREAM": str(repo["upstream"]),
        "COMMIT0_PINNED_COMMIT": str(repo["pinned_commit"]),
        "COMMIT0_WORKSPACE": str(root / repo["workspace"]),
        "COMMIT0_SOURCE_DIR": str(root / repo["workspace"] / repo["source_dir"]),
        "COMMIT0_LIBRARY_PROJECT": str(repo["library_project"]),
        "COMMIT0_HIDDEN_TEST_PROJECT": str(repo["hidden_test_project"]),
        "COMMIT0_TEST_DIR": str(repo["test_dir"]),
        "COMMIT0_SPEC_FILE": str(root / repo["spec"]),
        "COMMIT0_SPEC_SOURCE": str(repo.get("spec_source", "README.md")),
        "COMMIT0_GHERKIN_DIR": str(root / repo["gherkin"]),
        "COMMIT0_SPECS_PROJECT": str(root / specs["project"]),
        "COMMIT0_SPECS_DIR": str(root / specs["dir"]),
        "COMMIT0_FEATURES_DIR": str(root / specs["features_dir"]),
        "COMMIT0_SCENARIOS_DIR": str(root / specs["scenarios_dir"]),
        "COMMIT0_SPECS_ROOT_NAMESPACE": str(specs.get("root_namespace", "")),
        "COMMIT0_SCENARIOS_NAMESPACE": str(specs["scenarios_namespace"]),
        "COMMIT0_ORACLE_TEST_NAMESPACE": str(specs["oracle_test_namespace"]),
        "COMMIT0_LIBRARY_PROJECT_REF": str(specs["library_project_ref"]),
    }

    skeleton_no_warn = repo.get("skeleton_no_warn", "")
    exports["COMMIT0_SKELETON_NO_WARN"] = str(skeleton_no_warn)

    sdk_override = repo.get("sdk_version_override", "")
    exports["COMMIT0_SDK_VERSION_OVERRIDE"] = str(sdk_override)

    add_specs_ivt = repo.get("add_specs_internals_visible_to", False)
    exports["COMMIT0_ADD_SPECS_IVT"] = "true" if add_specs_ivt else ""

    for key, value in exports.items():
        print(f"export {key}={_quote(value)}")

    renames = specs.get("scenario_renames") or {}
    if renames:
        pairs = [f"{src}={dest}" for src, dest in renames.items()]
        print(f"export COMMIT0_SCENARIO_RENAMES={_quote(','.join(pairs))}")
    else:
        print("export COMMIT0_SCENARIO_RENAMES=''")

    excludes = specs.get("scenario_excludes") or []
    if excludes:
        print(f"export COMMIT0_SCENARIO_EXCLUDES={_quote(','.join(excludes))}")
    else:
        print("export COMMIT0_SCENARIO_EXCLUDES=''")

    exclude_paths = specs.get("scenario_exclude_paths") or []
    if exclude_paths:
        print(f"export COMMIT0_SCENARIO_EXCLUDE_PATHS={_quote(','.join(exclude_paths))}")
    else:
        print("export COMMIT0_SCENARIO_EXCLUDE_PATHS=''")

    rewrites = specs.get("scenarios_namespace_rewrites")
    if not rewrites:
        rewrites = [
            {
                "from": specs["oracle_test_namespace"],
                "to": specs["scenarios_namespace"],
            }
        ]
    rewrite_pairs = [
        f"{entry['from']}={entry['to']}"
        for entry in sorted(rewrites, key=lambda entry: len(entry["from"]), reverse=True)
    ]
    print(f"export COMMIT0_NAMESPACE_REWRITES={_quote(','.join(rewrite_pairs))}")

    harness = specs.get("harness") or {}
    harness_path = root / specs["dir"] / "harness.json"
    print(f"export COMMIT0_HARNESS_CONFIG={_quote(str(harness_path))}")


if __name__ == "__main__":
    main()
