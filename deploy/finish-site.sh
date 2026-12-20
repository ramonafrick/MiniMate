#!/usr/bin/env bash
# Prepares the published Blazor WASM site for a sub-path (GitHub Pages: /MiniMate/).
#   finish-site.sh <wwwroot> <base-href>        e.g.  deploy/finish-site.sh artifacts/publish/wwwroot /MiniMate/
# Every change to index.html must be followed by the new hash in service-worker-assets.js: the service worker
# fetches index.html with that integrity value, and the installation fails on a mismatch.
set -euo pipefail
root=${1:?wwwroot folder}; base=${2:?base href, e.g. /MiniMate/}
[[ "$base" == /*/ || "$base" == "/" ]] || { echo "::error::base href must start and end with /"; exit 1; }

index="$root/index.html"; sw="$root/service-worker.js"; assets="$root/service-worker-assets.js"
for f in "$index" "$sw" "$assets"; do [ -f "$f" ] || { echo "::error::$f is missing"; exit 1; }; done

perl -0pi -e "s|<base href=\"/\" />|<base href=\"$base\" />|" "$index"
perl -0pi -e "s|const base = \"/\";|const base = \"$base\";|" "$sw"
grep -q "<base href=\"$base\" />" "$index" || { echo "::error::base href was not replaced in index.html"; exit 1; }
grep -q "const base = \"$base\";" "$sw" || { echo "::error::base was not replaced in service-worker.js"; exit 1; }

hash="sha256-$(openssl dgst -sha256 -binary "$index" | openssl base64 -A)"
export HASH="$hash"
perl -0pi -e 's|("hash":\s*")sha256-[^"]+(",\s*"url":\s*"index\.html")|$1$ENV{HASH}$2|' "$assets"
perl -0ne 'exit(/"hash":\s*"\Q$ENV{HASH}\E",\s*"url":\s*"index\.html"/ ? 0 : 1)' "$assets" || { echo "::error::index.html hash was not updated in service-worker-assets.js"; exit 1; }

# GitHub Pages: SPA fallback and no Jekyll processing; pre-compressed files are not served and would be stale.
cp "$index" "$root/404.html"
touch "$root/.nojekyll"
find "$root" -type f \( -name '*.br' -o -name '*.gz' \) -delete
echo "Site finished for base $base (index.html $hash)"
