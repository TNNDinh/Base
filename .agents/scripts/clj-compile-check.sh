#!/usr/bin/env bash
# Add ColorLockJam .cs files (Unix/forward-slash paths) to Assembly-CSharp.csproj if missing,
# then build and report only project errors. Usage: clj-compile-check.sh [file1.cs ...]
set -u
cd "$(dirname "$0")/../.." || exit 1
CSPROJ="Assembly-CSharp.csproj"

for f in "$@"; do
  # Forward-slash Include path: MSBuild on Windows accepts it, and no backslashes => no awk escape issues.
  if ! grep -qF "Include=\"$f\"" "$CSPROJ"; then
    awk -v inc="$f" '
      !done && /<Compile Include=/ { print; print "    <Compile Include=\"" inc "\" />"; done=1; next }
      { print }
    ' "$CSPROJ" > "$CSPROJ.tmp" && mv "$CSPROJ.tmp" "$CSPROJ"
    echo "added to csproj: $f"
  fi
done

"/c/Program Files/dotnet/dotnet" msbuild "$CSPROJ" -nologo -v:q -p:Configuration=Debug > /tmp/clj_build.log 2>&1
echo "build exit=$?"
echo "=== ColorLockJam / project errors ==="
grep -E ": error " /tmp/clj_build.log | grep -iE "ColorLockJam|Assembly-CSharp.csproj" | sort -u
echo "=== total error lines: $(grep -cE ': error ' /tmp/clj_build.log) ==="
