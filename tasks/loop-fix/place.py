"""place.py REPO RESULTS CLANG: where do the handlers of the interpreter lie in an official-like Release build? Only the runtime is built. The
bytecode stores their distance in 20 bits, so they may be at most 1 MB apart"""
import pathlib, platform, re, subprocess, sys

repo, results, clang = pathlib.Path(sys.argv[1]).resolve(), pathlib.Path(sys.argv[2]).resolve(), sys.argv[3]
here = pathlib.Path(__file__).resolve().parent
arch = "arm64" if platform.machine() == "aarch64" else "x64"
product, objects = (repo / f"artifacts/{d}/coreclr/linux.{arch}.Release" for d in ("bin", "obj"))
(results / "after").mkdir(parents=True, exist_ok=True)
summary = []


def say(text):
    print(text, flush=True)
    summary.append(text)


def finish(text, code):
    say(text)
    (results / "after.txt").write_text(text)
    (results / "after/summary.md").write_text("\n".join(summary) + "\n")
    sys.exit(code)


def run(*c):
    print(">", *c, flush=True)
    made = subprocess.run([str(x) for x in c], cwd=repo, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    print(made.stdout[-6000:] if made.returncode else "\n".join(l for l in made.stdout.splitlines() if re.search(r"profile guided|HAVE_LTO|skipping profile|warning:", l)), flush=True)
    if made.returncode:
        finish(f"RESULT: failed with exit code {made.returncode}", 1)


def tool(name, *c):
    return subprocess.run([f"llvm-{name}-{clang}", *map(str, c)], capture_output=True, text=True).stdout


def look(name):
    library, symbols = product / "libcoreclr.so", product / "libcoreclr.so.dbg"
    say(f"\n## {name}, {library.stat().st_size} bytes")
    say("- compiler in the library: " + " | ".join(sorted(set(re.findall(r"(?:clang|LLD|Linker)[^\n\]]*", tool("readelf", "-p", ".comment", library)))))[:400])
    sections = [(m[1], int(m[2], 16), int(m[3], 16)) for m in re.finditer(r"^\s*\[\s*\d+\]\s+(\.\S+)\s+\S+\s+([0-9a-f]+)\s+[0-9a-f]+\s+([0-9a-f]+)", tool("readelf", "-S", "-W", library), re.M)]
    code = [s for s in sections if s[0].startswith((".text", ".init", ".plt"))]
    say("- sections with code: " + ", ".join(f"{n} 0x{b:x} to 0x{b + s:x} ({s} bytes)" for n, b, s in code))
    found = sorted({(int(m[1], 16), int(m[2], 16), m[3]) for m in re.finditer(r"^([0-9a-f]+) ([0-9a-f]+) [tTwW] (.*\bHandler_\w+.*)$", tool("nm", "-C", "-S", "--defined-only", symbols), re.M)})
    if not found:
        return say("- no symbols Handler_*")
    where = lambda x: next((n for n, b, s in sections if b <= x < b + s), "?")
    cold = [f for f in found if ".cold" in f[2] or "__part" in f[2]]
    main = [f for f in found if f not in cold]
    for title, group in (("handlers", main), ("cold parts of handlers", cold)):
        if group:
            first, last = group[0], group[-1]
            say(f"- {len(group)} {title}: first 0x{first[0]:x} in {where(first[0])} ({first[2][:70]}), last 0x{last[0]:x} in {where(last[0])} ({last[2][:70]}). Distance {last[0] - first[0]} bytes = {(last[0] - first[0]) / 2**20:.3f} of the 1 MB allowed")
            gaps = sorted(((b[0] - a[0] - a[1], a[2][:50], b[2][:50]) for a, b in zip(group, group[1:])), reverse=True)[:3]
            say(f"  - largest gaps between two of them: {gaps}")
    (results / f"after/handlers-{re.sub(r'[^a-z0-9]+', '-', name.lower())}.tsv").write_text("".join(f"{b:x}\t{s}\t{where(b)}\t{n}\n" for b, s, n in found))
    return (main[-1][0] - main[0][0]) / 2**20


run("./build.sh", "-s", "clr.runtime", "-rc", "Release", "-arch", arch, f"-clang{clang}", "/p:FeatureInterpreter=true")
cache = (objects / "CMakeCache.txt").read_text(errors="replace")
say("- settings: " + ", ".join(l for l in cache.splitlines() if re.match(r"FEATURE_INTERPRETER:|HAVE_LTO_AND_PGO|CMAKE_CXX_COMPILER:|CLR_CMAKE_PGO_OPTIMIZE|CLR_CMAKE_OPTDATA_PATH", l)))
ninja = (objects / "build.ninja").read_text(errors="replace")
line = next((l for l in subprocess.run(["ninja", "-C", str(objects), "-t", "commands", "coreclr"], capture_output=True, text=True).stdout.splitlines() if re.search(r"interpexec\.cpp$", l.strip())), "")
link = next((l for l in reversed(subprocess.run(["ninja", "-C", str(objects), "-t", "commands", "coreclr"], capture_output=True, text=True).stdout.splitlines()) if "libcoreclr.so" in l and "-shared" in l), "")
flags = lambda l: sorted(set(re.findall(r"-flto\S*|-fprofile\S*|-O\d|-fuse-ld\S*|-Wl,-z,\S*text\S*|-ffunction-sections", l)))
say(f"- interpexec.cpp is compiled with {flags(line)}")
say(f"- libcoreclr.so is linked with {flags(link)}")
distances = [look("Head of the change")]
run("git", "apply", here / "fix.diff")
run("ninja", "-C", objects, "install")
distances.append(look("With the fix"))
finish(f"RESULT: clang {clang}, distance of the handlers in MB: " + ", ".join("unknown" if d is None else f"{d:.3f}" for d in distances), 0)
