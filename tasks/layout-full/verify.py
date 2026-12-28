"""Four builds of libcoreclr: A = main with slowed writes, B = the change with the same slowed writes, C = main, D = the change.
run-proof.sh A B: loads fail only in A. run-time.sh C D: what the change costs"""
import argparse, os, pathlib, platform, re, shutil, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
here, repo, root = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve(), pathlib.Path(a.core_root).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
sys.path[:0] = [str(here.parent / "async-catch-result")]
from programs import build
build(here, a.repo, root, [(f"{n}.dll", [f"{n}.cs"], ()) for n in ("ConcurrentLoads", "LoadTime", "Hello")])
name = f"linux.{'arm64' if platform.machine() == 'aarch64' else 'x64'}.Release"
objects, product = repo / "artifacts/obj/coreclr" / name, repo / "artifacts/bin/coreclr" / name


def run(*c):
    print(">", *c, flush=True)
    subprocess.run([str(x) for x in c], cwd=repo, check=True)


roots = {}
for letter, change in (("C", None), ("A", "main-amplified"), ("B", "fixed-amplified"), ("D", "full")):
    run("git", "checkout", "-q", "HEAD", "--", "src/coreclr/vm")
    if change:
        run("git", "apply", "--stat", "--apply", here / f"{change}.diff")
        with open(out / f"build-{letter}.log", "wb") as f:
            if subprocess.run(["ninja", "-C", str(objects), "install"], stdout=f, stderr=subprocess.STDOUT).returncode:
                print((out / f"build-{letter}.log").read_text(errors="replace")[-6000:])
                sys.exit(f"RESULT: build {letter} failed")
    roots[letter] = root.parent / f"root-{letter}"
    shutil.copytree(root, roots[letter], symlinks=True)
    (roots[letter] / "libcoreclr.so").unlink()
    shutil.copy2(product / "libcoreclr.so", roots[letter] / "libcoreclr.so")
if len({(r / "libcoreclr.so").read_bytes() for r in roots.values()}) != 4:
    sys.exit("RESULT: the four builds are not different")
environment = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
texts = {}
for script, arguments in (("run-proof.sh", (roots["A"], roots["B"], 40, 4)), ("run-time.sh", (roots["C"], roots["D"], 60, 10))):
    r = subprocess.run(["bash", str(here / script), *map(str, arguments)], env=environment, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    texts[script] = r.stdout
    (out / f"{script}.txt").write_text(r.stdout)
    print(f"=== {script}, exit code {r.returncode}", r.stdout, "=== END", sep="\n", flush=True)
found = {v: [tuple(map(int, m)) for m in re.findall(rf"part \d+ {v}: .*TOTAL \d+ rounds, (\d+) loads, (\d+) failures", texts["run-proof.sh"])] for v in ("main", "fixed")}
loads, failures = {v: sum(x for x, _ in f) for v, f in found.items()}, {v: sum(x for _, x in f) for v, f in found.items()}
complete = all(len(f) == 4 for f in found.values())
good = complete and failures["main"] and not failures["fixed"]
result = f"RESULT: {'only main fails' if good else 'NOT proved'}, failed loads main {failures['main']} of {loads['main']}, with the change {failures['fixed']} of {loads['fixed']}"
(out / "summary.md").write_text("```\n" + "\n".join(texts.values()) + "\n```\n\n" + result + "\n")
print(result)
sys.exit(not good)
