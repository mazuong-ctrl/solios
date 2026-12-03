#!/usr/bin/env bash
# Builds a static copy of the site (for GitHub Pages) into the folder given as $1 (default: _site).
# It runs the ASP.NET app locally, saves the rendered home page, and copies wwwroot next to it.
# Links are made relative so the site works under https://<user>.github.io/<repo>/.
set -euo pipefail

OUT="${1:-_site}"
PORT=5199
ROOT="$(cd "$(dirname "$0")/.." && pwd)"

cd "$ROOT"
dotnet build -c Release -nologo -v q

ASPNETCORE_ENVIRONMENT=Production ASPNETCORE_URLS="http://localhost:$PORT" \
  dotnet run -c Release --no-build --no-launch-profile > /dev/null 2>&1 &
APP_PID=$!
trap 'kill $APP_PID 2>/dev/null || true' EXIT

for _ in $(seq 1 60); do
  curl -sf -o /dev/null "http://localhost:$PORT/" && break
  sleep 1
done

rm -rf "$OUT"
mkdir -p "$OUT"
cp -r wwwroot/. "$OUT/"

curl -sf "http://localhost:$PORT/" \
  | sed -E \
      -e 's#(href|src)="/(css|js|images)/#\1="\2/#g' \
      -e 's#href="/"#href="./"#g' \
      -e 's#href="/\##href="./\##g' \
      -e 's#<input name="__RequestVerificationToken"[^>]*/>##g' \
      -e 's# method="post"##; s#action="/Home/Subscribe"#data-static#' \
  > "$OUT/index.html"

touch "$OUT/.nojekyll"
echo "Static site written to $OUT"
