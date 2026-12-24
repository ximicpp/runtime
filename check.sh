#!/bin/bash
# check.sh source | build new|base | binaries | time
set -euo pipefail
kit="$(cd "$(dirname "$0")" && pwd)"; repo=~/r; out=~/results; mkdir -p "$out"
bin="$repo/artifacts/bin/coreclr/osx.$ARCH.Release"; libs="coreclr clrjit"
case $1 in
source)
  mkdir "$repo"; cd "$repo"; git init -q; git fetch -q --depth 1 https://github.com/dotnet/runtime.git "$BASE"; git checkout -q FETCH_HEAD; git apply "$kit/native-pgo.patch"; git diff --stat
  eng/common/native/install-dependencies.sh osx ;;
build)
  cd "$repo"; subset=clr; options=(); [ "$2" = base ] && { subset=clr.native; options=(/p:NoPgoOptimize=true); rm -rf "artifacts/obj/coreclr/osx.$ARCH.Release"; }
  ./build.sh "$subset" -c Release -arch "$ARCH" ${options[@]+"${options[@]}"} 2>&1 | tee "$out/build-$2.log" | grep -vE '^\s*\[[0-9]+/[0-9]+\]|Building CXX' | tail -60
  grep -iE "profile guided|warning" "$out/build-$2.log" | sort | uniq -c | sort -rn | head -20 || true
  mkdir -p ~/"$2"; cp -R "$bin/." ~/"$2/"
  df -h / ;;
binaries)
  set +eo pipefail
  { for v in base new; do cd ~/$v; echo "## $v"; ls -l corerun libcoreclr.dylib libclrjit.dylib | awk '{print $5, $9}'; strings libclrjit.dylib | grep "native PGO"
      # Functions of both libraries and the file and line that the debug info gives for them
      for p in "libclrjit.dylib doRegisterAllocation" "libcoreclr.dylib DoPrestub" "libcoreclr.dylib plan_phase"; do set -- $p
        d=$(find . -name "$1.dwarf" -o -path "*$1.dSYM/Contents/Resources/DWARF/*" | head -1); [ -n "$d" ] || { echo "$1: no debug info file"; continue; }
        s=$(nm "$d" | grep -E " [tT] .*$2" | head -1); echo "$(atos -o "$d" -arch "${ARCH/x64/x86_64}" "0x${s%% *}")"; done; done; } 2>&1 | tee "$out/binaries.txt"
  ! grep -A1 "## new" "$out/binaries.txt" | grep -q "without native PGO" ;;
time)
  cd "$repo"; dotnet="$PWD/.dotnet/dotnet"; fw=$(ls -d .dotnet/shared/Microsoft.NETCore.App/* | tail -1); fw="$PWD/$fw"; sdk=$(ls -d "$PWD"/.dotnet/sdk/* | tail -1); roslyn="$sdk/Roslyn/bincore"
  refs=(); for f in "$fw"/System*.dll; do [[ $f == *Native* ]] || refs+=("-r:$f"); done
  mkdir -p ~/corpus; "$dotnet" exec "$roslyn/csc.dll" -nologo -out:"$HOME/corpus/Corpus.dll" "${refs[@]}" "$kit/Corpus.cs"
  one() { env CORE_LIBRARIES="$fw" "${@:2}" ~/$1/corerun ~/corpus/Corpus.dll /dev/null "$roslyn;$sdk;$fw" "$roslyn/Microsoft.CodeAnalysis.CSharp.dll"; }
  for i in 1 2 3 4 5 6 7; do for v in $([ $((i % 2)) = 0 ] && echo "base new" || echo "new base"); do
    echo "tier0 $v $(one $v)"; echo "full $v $(one $v DOTNET_TieredCompilation=0)"; done; done | tee "$out/time.txt"
  python3 - "$out/time.txt" <<'P' | tee "$out/summary.txt"
import re, statistics, sys
values = {}
for line in open(sys.argv[1]):
    mode, version, rest = line.split(" ", 2)
    values.setdefault(mode, {}).setdefault(version, []).append(float(re.search(r"jit (\d+) ms", rest)[1]))
for mode, v in values.items():
    b, n = (statistics.median(v[x]) for x in ("base", "new"))
    print(f"{mode}: without {b:.0f} ms, with {n:.0f} ms, {n / b - 1:+.1%}; all without {v['base']}, with {v['new']}")
P
  cat "$out/summary.txt" "$out/binaries.txt" >> "$GITHUB_STEP_SUMMARY" ;;
esac
