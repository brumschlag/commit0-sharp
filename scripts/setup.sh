#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
# shellcheck source=_lib.sh
source "$SCRIPT_DIR/_lib.sh"

REPO_ID=""
FORCE_SKELETON=false

usage() {
  echo "Usage: $0 <repo-id> [--force-skeleton]"
  echo ""
  echo "Repos:"
  python3 "$SCRIPT_DIR/list-repos.py" | sed 's/^/  /'
  echo ""
  echo "  Clones oracle, creates agent workspace (src only), generates Gherkin spec."
}

for arg in "$@"; do
  case "$arg" in
    --force-skeleton) FORCE_SKELETON=true ;;
    -h|--help)
      usage
      exit 0
      ;;
    -*)
      echo "Unknown option: $arg" >&2
      usage >&2
      exit 1
      ;;
    *)
      if [[ -z "$REPO_ID" ]]; then
        REPO_ID="$arg"
      else
        echo "Unexpected argument: $arg" >&2
        usage >&2
        exit 1
      fi
      ;;
  esac
done

if [[ -z "$REPO_ID" ]]; then
  usage >&2
  exit 1
fi

load_repo_env "$REPO_ID"

SKELETON_GEN="$COMMIT0_ROOT/tools/SkeletonGenerator/bin/Release/net8.0/SkeletonGenerator.dll"

dotnet build "$COMMIT0_ROOT/tools/SkeletonGenerator/SkeletonGenerator.csproj" -c Release -v q
dotnet build "$COMMIT0_ROOT/tools/GherkinGenerator/GherkinGenerator.csproj" -c Release -v q

mkdir -p "$COMMIT0_ORACLE_ROOT"

if [[ ! -d "$COMMIT0_ORACLE_DIR/.git" ]]; then
  echo "Cloning $COMMIT0_REPO_NAME oracle at $COMMIT0_PINNED_COMMIT..."
  git clone "$COMMIT0_UPSTREAM" "$COMMIT0_ORACLE_DIR"
  git -C "$COMMIT0_ORACLE_DIR" checkout "$COMMIT0_PINNED_COMMIT"
else
  echo "Oracle clone exists; verifying commit..."
  current="$(git -C "$COMMIT0_ORACLE_DIR" rev-parse HEAD)"
  if [[ "$current" != "$COMMIT0_PINNED_COMMIT" ]]; then
    git -C "$COMMIT0_ORACLE_DIR" fetch --depth 1 origin "$COMMIT0_PINNED_COMMIT" 2>/dev/null || true
    git -C "$COMMIT0_ORACLE_DIR" checkout "$COMMIT0_PINNED_COMMIT"
  fi
fi

if [[ -n "${COMMIT0_SDK_VERSION_OVERRIDE:-}" ]] && [[ -f "$COMMIT0_ORACLE_DIR/global.json" ]]; then
  python3 "$SCRIPT_DIR/patch-workspace-global-json.py" \
    "$COMMIT0_ORACLE_DIR" \
    "$COMMIT0_SDK_VERSION_OVERRIDE"
fi

mkdir -p "$(dirname "$COMMIT0_SPEC_FILE")"
cp "$COMMIT0_ORACLE_DIR/$COMMIT0_SPEC_SOURCE" "$COMMIT0_SPEC_FILE"
echo "Wrote spec: $COMMIT0_SPEC_FILE"

echo "Generating Gherkin from oracle tests + spec..."
mkdir -p "$COMMIT0_GHERKIN_DIR"
"$SCRIPT_DIR/generate-gherkin.sh" "$REPO_ID"

echo "Syncing scenario implementations for Reqnroll..."
"$SCRIPT_DIR/sync-scenarios.sh" "$REPO_ID"

echo "Syncing test support projects for Reqnroll..."
"$SCRIPT_DIR/sync-test-support.sh" "$REPO_ID"

python3 "$SCRIPT_DIR/write-harness-config.py" "$REPO_ID"

if [[ "$FORCE_SKELETON" == true ]] || [[ ! -d "$COMMIT0_WORKSPACE" ]]; then
  echo "Creating agent workspace at $COMMIT0_WORKSPACE (library only, no xUnit tests)..."
  mkdir -p "$(dirname "$COMMIT0_WORKSPACE")"
  rm -rf "$COMMIT0_WORKSPACE"
  cp -a "$COMMIT0_ORACLE_DIR" "$COMMIT0_WORKSPACE"
  rm -rf "$COMMIT0_WORKSPACE/.git"
  rm -rf "$COMMIT0_WORKSPACE/test"

  echo "Stubbing $COMMIT0_SOURCE_DIR..."
  dotnet "$SKELETON_GEN" "$COMMIT0_SOURCE_DIR"

  if [[ -n "${COMMIT0_SKELETON_NO_WARN:-}" ]]; then
    python3 "$SCRIPT_DIR/patch-skeleton-csproj.py" \
      "$COMMIT0_WORKSPACE/$COMMIT0_LIBRARY_PROJECT" \
      "$COMMIT0_SKELETON_NO_WARN"
  fi

  if [[ -n "${COMMIT0_SDK_VERSION_OVERRIDE:-}" ]] && [[ -f "$COMMIT0_WORKSPACE/global.json" ]]; then
    python3 "$SCRIPT_DIR/patch-workspace-global-json.py" \
      "$COMMIT0_WORKSPACE" \
      "$COMMIT0_SDK_VERSION_OVERRIDE"
  fi

  if [[ -n "${COMMIT0_ADD_SPECS_IVT:-}" ]] && [[ -n "${COMMIT0_SPECS_ROOT_NAMESPACE:-}" ]]; then
    python3 "$SCRIPT_DIR/patch-internals-visible-to.py" \
      "$COMMIT0_WORKSPACE/$COMMIT0_LIBRARY_PROJECT" \
      "$COMMIT0_SPECS_ROOT_NAMESPACE"
  fi
else
  echo "$COMMIT0_WORKSPACE already exists (use --force-skeleton to regenerate)."
fi

echo ""
echo "Setup complete."
echo "  Oracle (hidden tests): $COMMIT0_ORACLE_DIR"
echo "  Agent workspace:       $COMMIT0_WORKSPACE"
echo "  Human spec:            $COMMIT0_SPEC_FILE"
echo "  Gherkin (visible):     $COMMIT0_GHERKIN_DIR"
echo "  Reqnroll project:      $COMMIT0_SPECS_DIR"
echo ""
echo "Agent reads:  $(realpath --relative-to="$COMMIT0_ROOT" "$COMMIT0_SPEC_FILE") + $(realpath --relative-to="$COMMIT0_ROOT" "$COMMIT0_FEATURES_DIR")/"
echo "Agent runs:   $COMMIT0_ROOT/scripts/test-specs.sh $REPO_ID"
echo "Hidden grade: $COMMIT0_ROOT/scripts/test.sh repos $REPO_ID"
