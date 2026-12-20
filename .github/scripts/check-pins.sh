#!/usr/bin/env bash
# Fails if any `uses:` in a workflow is not pinned to a full 40-character commit SHA.
set -euo pipefail
bad=$(grep -rnE '^\s*-?\s*uses:\s' .github/workflows \
  | grep -vE 'uses:\s*\./' \
  | grep -vE 'uses:\s*[^@[:space:]]+@[0-9a-f]{40}(\s|$)' || true)
if [ -n "$bad" ]; then
  echo "::error title=Unpinned actions::Pin these to a commit SHA (with the version as comment):"
  echo "$bad"
  exit 1
fi
echo "All actions are pinned to commit SHAs."
