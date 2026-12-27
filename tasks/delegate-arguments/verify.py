"""Arguments of delegates to static methods. Without the fix the new test and the random programs fail on Unix x64 only, with it everything passes.
The random programs call every signature directly and through four kinds of delegates and compare the results."""
import argparse, json, os, pathlib, re, subprocess, sys
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
WINDOWS = os.name == "nt"
here, tests, core_root = pathlib.Path(__file__).resolve().parent / "random", pathlib.Path(a.tests), pathlib.Path(a.core_root)
AFFECTED = not WINDOWS and ".x64." in tests.name
out = pathlib.Path(a.out) / a.phase
work = out / "work"
work.mkdir(parents=True)
corerun = core_root / ("corerun.exe" if WINDOWS else "corerun")
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), DOTNET_DbgEnableMiniDump="0")
NEW = "test134217"


def run(dll, more):
    try:
        done = subprocess.run([str(corerun), str(dll)], cwd=dll.parent, env={**base, **more}, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, encoding="utf-8", errors="replace", timeout=900)
        return done.returncode, done.stdout
    except subprocess.TimeoutExpired:
        return "timeout", ""


dotnet = pathlib.Path(a.repo) / ".dotnet" / ("dotnet.exe" if WINDOWS else "dotnet")
csc = next((pathlib.Path(a.repo) / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
references = work / "references.rsp"
references.write_text("\n".join(f'-r:"{f}"' for pattern in ("System.*.dll", "Microsoft.*.dll") for f in core_root.glob(pattern) if ".Native" not in f.name))


def program(job):
    name, generator, seed, number, without = job
    environment = {**os.environ, "NOREF": "1"} if without else {k: v for k, v in os.environ.items() if k != "NOREF"}
    made = subprocess.run([sys.executable, generator, str(seed), str(number), *(["x"] if generator == "gendel.py" else [])], cwd=here, env=environment, capture_output=True, text=True)
    source, dll = work / f"{name}.cs", work / f"{name}.dll"
    source.write_text(made.stdout, encoding="utf-8")
    built = subprocess.run([str(dotnet), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-o+", "-unsafe", "-langversion:preview", "-nowarn:CS0649", "-t:exe", f"-out:{dll}", f"@{references}", str(source)], capture_output=True, text=True, errors="replace")
    if made.returncode or not dll.exists():
        return name, "not compiled", made.stderr[-1000:] + built.stdout[-2000:]
    code, text = run(dll, {})
    last = re.findall(r"\d+ of \d+ wrong", text)
    return name, code, last[-1] if last else "no result: " + text.strip()[:200].replace("\n", " / ")


count, codes, new, wrong, broken = 0, {}, {}, [], []
settings = {"default": {}, "without tiers": {"DOTNET_TieredCompilation": "0"}}
found = sorted(d for d in tests.rglob("*.dll") if "Core_Root" not in d.parts and d.parent.name == d.stem and d.with_suffix(".cmd" if WINDOWS else ".sh").exists())
with ThreadPoolExecutor(os.cpu_count()) as pool:
    jobs = [(d, s) for d in found for s in settings]
    for (d, s), (code, text) in zip(jobs, pool.map(lambda j: run(j[0], settings[j[1]]), jobs)):
        name = f"{d.relative_to(tests).parent.as_posix()}, {s}"
        (new if d.stem == NEW else codes)[name] = code
        if code != 100:
            print(f"--- {name}: exit code {code}", text[-1500:], sep="\n", flush=True)
    programs = [(f"mixed-{s}", "gendel.py", s, 200, False) for s in range(101, 111)] + [(f"cycles-{s}", "gencyc.py", s, 150, False) for s in range(201, 206)]
    programs += [(f"mixed-noref-{s}", "gendel.py", s, 200, True) for s in range(301, 304)] + [(f"cycles-noref-{s}", "gencyc.py", s, 150, True) for s in (401, 402)]
    lines = [f"{tests.name}", ""]
    for name, code, text in pool.map(program, programs):
        lines.append(f"- {name}: exit code {code}, {text}")
        print(lines[-1], flush=True)
        if code == "not compiled":
            broken.append(name)
        elif code != 100:
            wrong.append(name)

(out / "codes.json").write_text(json.dumps(codes, indent=1))
old = [n for n, c in codes.items() if c != 100]
lines += ["", *(f"- new test, {n.split(', ')[1]}: exit code {c}" for n, c in new.items()), "", f"{len(codes)} runs of {len(codes) // 2} official tests, {len(old)} fail", *(f"- {n}: {codes[n]}" for n in old)]
problems = [f"{n} was not compiled" for n in broken]
if len(new) != 2 or len(codes) < 4:
    problems.append(f"only {len(new)} runs of the new test and {len(codes)} of the others")
if a.phase == "before" and AFFECTED:
    problems += [f"new test passes: {n}" for n, c in new.items() if c == 100]
    problems += [f"{j[0]} passes" for j in programs if j[0] not in wrong + broken]
    good = "RESULT: the bug is reproduced"
else:
    problems += [f"new test: {c}" for c in new.values() if c != 100] + [f"{n} is wrong" for n in wrong]
    good = "RESULT: all checks pass"
if a.phase == "after":
    before = json.loads((pathlib.Path(a.out) / "before/codes.json").read_text())
    problems += [f"{n}: {before.get(n)} before, {codes[n]} now" for n in old if before.get(n) != codes[n]]
result = good if not problems else "RESULT: not as expected: " + "; ".join(problems)[:1500]
(out / "summary.md").write_text("\n".join([*lines, "", result]) + "\n", encoding="utf-8")
print("\n".join(lines[-len(old) - 6:]), result, sep="\n")
