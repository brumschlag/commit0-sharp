#!/usr/bin/env bash
# Restore repos/mediatr to the Slice 2 checkpoint (~74/173 hidden tests).
# Maintainer tool — copies from oracle; agents must implement manually.
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
# shellcheck source=_lib.sh
source "$SCRIPT_DIR/_lib.sh"

load_repo_env mediatr

ORACLE_SRC="$COMMIT0_ORACLE_DIR/src/MediatR"
DEST="$COMMIT0_WORKSPACE/src/MediatR"

echo "Resetting agent workspace to skeleton..."
"$SCRIPT_DIR/setup.sh" mediatr --force-skeleton

echo "Applying Slice 1 (Mediator + Send wrappers)..."
cp "$ORACLE_SRC/Mediator.cs" "$DEST/Mediator.cs"
cp "$ORACLE_SRC/Wrappers/RequestHandlerWrapper.cs" "$DEST/Wrappers/RequestHandlerWrapper.cs"
cp "$ORACLE_SRC/NotificationPublishers/ForeachAwaitPublisher.cs" "$DEST/NotificationPublishers/ForeachAwaitPublisher.cs"

echo "Applying Slice 2 (AddMediatR + ServiceRegistrar)..."
cp "$ORACLE_SRC/MicrosoftExtensionsDI/MediatRServiceCollectionExtensions.cs" "$DEST/MicrosoftExtensionsDI/"
cp "$ORACLE_SRC/MicrosoftExtensionsDI/MediatrServiceConfiguration.cs" "$DEST/MicrosoftExtensionsDI/"
cp "$ORACLE_SRC/Registration/ServiceRegistrar.cs" "$DEST/Registration/"

dotnet build "$COMMIT0_LIBRARY_PROJECT" -c Release --nologo -v q

echo ""
echo "Slice 2 checkpoint ready."
echo "  ./scripts/test.sh repos mediatr      # expect ~74/173"
echo "  ./scripts/test-specs.sh mediatr     # expect ~73/165"
echo ""
echo "Next: implement Slice 3 (Licensing/, Pipeline/, notification + stream wrappers)."
