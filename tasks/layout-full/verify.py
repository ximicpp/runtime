"""Four builds of libcoreclr: A = main with slowed writes, B = the change with the same slowed writes, C = main, D = the change.
run-proof.sh A B: loads fail only in A. run-time.sh C D: what the change costs"""
import argparse, os, pathlib, platform, random, re, shutil, statistics, subprocess, sys, time

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--times", type=int, default=0, help="only the times of main, a copy of it and the change, in random order")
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
for letter, change in (("C", None), *(() if a.times else (("A", "main-amplified"), ("B", "fixed-amplified"))), ("D", "full")):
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
if len({(r / "libcoreclr.so").read_bytes() for r in roots.values()}) != len(roots):
    sys.exit("RESULT: the builds are not different")
environment = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
if a.times:
    subprocess.run(["lscpu"])
    folders = {"main": roots["C"], "copy of main": root.parent / "root-E", "change": roots["D"]}
    shutil.copytree(folders["main"], folders["copy of main"], symlinks=True)
    rnd, lines = random.Random(1), []

    def once(folder, *arguments):
        began = time.perf_counter()
        r = subprocess.run([str(folder / "corerun"), *map(str, arguments)], env={**environment, "CORE_ROOT": str(folder)}, stdin=subprocess.DEVNULL, capture_output=True, text=True)
        wall = (time.perf_counter() - began) * 1e6
        if r.returncode != 100:
            sys.exit(f"RESULT: exit code {r.returncode} {r.stdout[-300:]} {r.stderr[-300:]}")
        return wall, r.stdout

    for kind, rounds, measure in (("start", a.times, lambda f: once(f, here / "Hello.dll")[0]), ("load", 40, lambda f: float(once(f, here / "LoadTime.dll", 5, 200)[1].split()[0]))):
        values = {k: [] for k in folders}
        for i in range(rounds + 5):
            order = list(folders)
            rnd.shuffle(order)
            for k in order:
                values[k].append(measure(folders[k]))
        with open(out / f"{kind}.tsv", "w") as f:
            f.writelines(f"{i}\t{k}\t{v:.2f}\n" for k in folders for i, v in enumerate(values[k]))
        x = {k: v[5:] for k, v in values.items()}
        text = f"{kind}, {rounds} rounds, median us: " + ", ".join(f"{k} {statistics.median(v):.2f}" for k, v in x.items())
        for k in ("copy of main", "change"):
            d = sorted(q - w for q, w in zip(x[k], x["main"]))
            d = d[len(d) // 10: -(len(d) // 10)]
            text += f"; {k} - main: {statistics.mean(d):+.2f} +- {1.96 * statistics.stdev(d) / len(d) ** 0.5:.2f}"
        print(text, flush=True)
        lines.append(text)
    result = "RESULT: measured"
    (out / "summary.md").write_text("\n".join(lines) + "\n\n" + result + "\n")
    print(result)
    sys.exit()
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
