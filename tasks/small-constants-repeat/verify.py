"""One official test failed once, with the change, on Windows Arm64 (Release, TieredCompilation=0): its program passed, but the file with the code from
the JIT, which the script reads afterwards, was not there. Runs this test and others that read such a file many times, with both JITs in turn, three at a time as in the list"""
import argparse, collections, hashlib, os, pathlib, platform, re, shutil, subprocess, sys
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--count", type=int, default=150)
a = p.parse_args()
WINDOWS = os.name == "nt"
repo, root, tests, top = (pathlib.Path(x).resolve() for x in (a.repo, a.core_root, a.tests, a.out))
out, main = top / a.phase, top / "Core_Root_main"
out.mkdir(parents=True, exist_ok=True)
JIT = "clrjit.dll" if WINDOWS else "libclrjit.so"
if a.phase == "before":
    shutil.copytree(root, main)
    print("RESULT: kept")
    sys.exit()
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(DOTNET_DbgEnableMiniDump="0", DOTNET_ROOT=str(repo / ".dotnet"), DOTNET_TieredCompilation="0", PATH=str(repo / ".dotnet") + os.pathsep + os.environ["PATH"])
scripts = sorted(s for s in tests.rglob("*.cmd" if WINDOWS else "*.sh") if root not in s.parents and "obj" not in s.relative_to(tests).parts and s.with_suffix(".dll").exists() and "jit_disasm.out" in s.read_text(errors="replace"))
first = next(s for s in scripts if s.stem == "Runtime_33972")
others = [s for s in scripts if s != first][:8]
print(platform.platform(), platform.machine(), os.cpu_count(), "CPUs", *(f"{t}: {JIT} {hashlib.sha256((c / JIT).read_bytes()).hexdigest()[:16]}" for t, c in (("main", main), ("change", root))), "tests:", first.stem, [s.stem for s in others], sep="\n", flush=True)
if (main / JIT).read_bytes() == (root / JIT).read_bytes():
    sys.exit("RESULT: NOT as expected, both builds have the same JIT")
counts, kinds = collections.Counter(), collections.Counter()


def one(job):
    n, which, source = job
    name = f"{which}-{source.stem}"
    core = main if which == "main" else root
    folder = top / "work" / f"{name}-{n % 3 if source == first else 9}"
    if not folder.exists():
        shutil.copytree(source.parent, folder)
    q = subprocess.run([*(("cmd", "/d", "/c") if WINDOWS else ("bash",)), str(folder / source.name)], cwd=folder, env={**base, "CORE_ROOT": str(core), "CORE_LIBRARIES": str(core)}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    counts[name, "ok" if q.returncode == 0 else "FAIL"] += 1
    if q.returncode:
        kind = "no file" if "Could not open input file" in q.stdout else "other"
        kinds[name, kind] += 1
        listing = sorted(f"{f.name} {f.stat().st_size}" for f in folder.iterdir())
        print(f"{name} {n}: exit code {q.returncode}, {kind}", listing if kind == "no file" else "", q.stdout[-1500:], sep="\n", flush=True)


def lane(k):
    """Three lanes, each with its own folders. Every third run is another test, so that the machine is busy in the same way"""
    for n in range(k, a.count, 3):
        for which in ("main", "change"):
            one((n, which, first))
    for i, s in enumerate(others):
        if i % 3 == k:
            for n in range(20):
                for which in ("main", "change"):
                    one((n, which, s))


with ThreadPoolExecutor(3) as pool:
    list(pool.map(lane, range(3)))
shutil.rmtree(top / "work", ignore_errors=True)
lines = [f"- {k[0]}: {k[1]} {v}" for k, v in sorted(counts.items())]
text = f"RESULT: {first.stem}, TieredCompilation=0: main fails {counts['main-' + first.stem, 'FAIL']} of {a.count}, with the change {counts['change-' + first.stem, 'FAIL']} of {a.count}, kinds {dict(kinds)}"
(out / "summary.md").write_text("\n".join([*lines, "", text]) + "\n", encoding="utf-8")
print(*lines, text, sep="\n")
