#!/usr/bin/env bash
# Every entry in .trivyignore needs a justification comment right above it and an expiry date (exp:YYYY-MM-DD)
# that is not in the past and at most 90 days ahead. No entries is fine.
set -euo pipefail
file=.trivyignore
[ -f "$file" ] || { echo "No $file - no exceptions."; exit 0; }
today=$(date -u +%F); max=$(date -u -d '+90 days' +%F)
prev=""; fail=0
while IFS= read -r line || [ -n "$line" ]; do
  trimmed="${line#"${line%%[![:space:]]*}"}"
  if [ -z "$trimmed" ] || [[ "$trimmed" == \#* ]]; then
    [[ "$trimmed" == \#* ]] && prev="$trimmed" || prev=""
    continue
  fi
  id=${trimmed%% *}
  exp=$(grep -oE 'exp:[0-9]{4}-[0-9]{2}-[0-9]{2}' <<<"$trimmed" | head -1 | cut -d: -f2 || true)
  if [ -z "$prev" ]; then echo "::error::$id has no justification comment above it."; fail=1; fi
  if [ -z "$exp" ]; then echo "::error::$id has no expiry (exp:YYYY-MM-DD)."; fail=1
  elif [[ "$exp" < "$today" ]]; then echo "::error::$id expired on $exp - fix it or renew with a new justification."; fail=1
  elif [[ "$exp" > "$max" ]]; then echo "::error::$id expires on $exp, more than 90 days ahead."; fail=1; fi
  prev=""
done < "$file"
exit $fail
