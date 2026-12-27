"""static.py REPO RESULTS: a runtime without a JIT, before and after the patch. The programs have to print the same as with a normal .NET that
has a JIT, and the time of a delegate call shows whether the fixed code is used"""
import os, pathlib, re, shutil, subprocess, sys, time

here, repo, results = pathlib.Path(__file__).resolve().parent, pathlib.Path(sys.argv[1]).resolve(), pathlib.Path(sys.argv[2]).resolve()
sys.path[:0] = [str(here.parent), str(here.parent / "async-catch-result")]
from evidence import Evidence
from programs import build
MAC = sys.platform == "darwin"
system, arch = "osx" if MAC else "linux", "arm64" if os.uname().machine in ("arm64", "aarch64") else "x64"
library = "libcoreclr.dylib" if MAC else "libcoreclr.so"
out = results / "after"
out.mkdir(parents=True, exist_ok=True)
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
summary, bad = [], []


def say(text):
    print(text, flush=True)
    summary.append(text)


def finish(text, code):
    say(text)
    (out / "summary.md").write_text("\n".join(summary) + "\n")
    (results / "after.txt").write_text(text)
    sys.exit(code)


def run(*command):
    print(">", *command, flush=True)
    if (code := subprocess.run([str(c) for c in command], cwd=repo).returncode):
        finish(f"RESULT: failed with exit code {code}: {' '.join(map(str, command))[:200]}", 1)


def core_root(configuration, name):
    product = repo / f"artifacts/bin/coreclr/{system}.{arch}.{configuration}"
    libraries = next(iter(sorted((repo / "artifacts/bin/testhost").glob(f"net*-{system}-Release-{arch}/shared/Microsoft.NETCore.App/*"))), None)
    if not libraries:
        finish("RESULT: failed, no libraries", 1)
    target = repo / f"artifacts/roots/{name}"
    shutil.copytree(libraries, target)
    for file in product.iterdir():
        if file.is_file() and (file.suffix in (".dll", ".so", ".dylib") or file.name == "corerun"):
            shutil.copy2(file, target / file.name)
    # Without these files, the runtime can only work if it needs no JIT
    jits = [f for f in target.glob("*clrjit*")]
    for f in jits:
        f.unlink()
    symbols = subprocess.run(["nm", str(target / library)], capture_output=True, text=True).stdout
    dbg = product / f"{library}.dbg"
    if dbg.exists():
        symbols += subprocess.run(["nm", str(dbg)], capture_output=True, text=True).stdout
    say(f"- {name}: {len(jits)} JIT libraries removed; the fixed code is in the runtime: {bool(re.search(r' [tT] _?DelegateShuffleThunk$', symbols, re.M))}")
    return target


def make(configuration):
    run("./build.sh", "-s", "clr+libs" if configuration == "Release" else "clr", "-rc", configuration, "-lc", "Release", "-arch", arch, "/p:FeatureInterpreter=true", "/p:FeatureDynamicCodeCompiled=false")
    cache = (repo / f"artifacts/obj/coreclr/{system}.{arch}.{configuration}/CMakeCache.txt").read_text(errors="replace")
    say(f"- settings {configuration}: {[l for l in cache.splitlines() if re.match(r'FEATURE_(INTERPRETER|DYNAMIC_CODE_COMPILED|STATICALLY_LINKED)', l)]}")


PRODUCT = ["src/coreclr/vm"]
roots = {}
make("Release")
roots["after Release"] = core_root("Release", "after")
run("git", "checkout", "HEAD~1", "--", *PRODUCT)
run("ninja", "-C", repo / f"artifacts/obj/coreclr/{system}.{arch}.Release", "install")
roots["before Release"] = core_root("Release", "before")
run("git", "checkout", "HEAD", "--", *PRODUCT)
make("Checked")
roots["after Checked"] = core_root("Checked", "checked")
shutil.copy2(repo / "src/tests/baseservices/delegates/ShuffleThunks/ShuffleThunks.cs", here)
programs = [("deleg.dll", ["deleg.cs"], ()), ("ShuffleThunks.dll", ["ShuffleThunks.cs", "shim.cs"], ())]
for seed in range(1, 11):
    (here / f"random{seed}.cs").write_text(subprocess.run([sys.executable, "-I", str(here / "gen.py"), str(seed), "500"], capture_output=True, text=True, check=True).stdout)
    programs.append((f"random{seed}.dll", [f"random{seed}.cs"], ()))
build(here, repo, roots["after Release"], programs)
dotnet = repo / ".dotnet/dotnet"
version = sorted((repo / ".dotnet/shared/Microsoft.NETCore.App").iterdir())[-1].name
say(f"- compared with the JIT of .NET {version}")
# An interpreted caller calls an interpreted target itself. Only precompiled callers and the framework go through the code between them,
# so the same programs also run precompiled, as on systems that ship without a JIT
crossgen = next((f for f in sorted(repo.glob("artifacts/bin/coreclr/*/crossgen2*/crossgen2*")) if f.name in ("crossgen2", "crossgen2.dll") and f.is_file()), None)
if not crossgen:
    finish(f"RESULT: failed, no crossgen2 in {[str(f) for f in repo.glob('artifacts/bin/coreclr/*/crossgen*')]}", 1)
(here / "r2r").mkdir(exist_ok=True)
for target, _, _ in programs:
    command = [*([repo / ".dotnet/dotnet"] if crossgen.suffix else []), crossgen, here / target, "-o", here / "r2r" / target, "-r", f"{roots['after Release']}/*.dll", "--targetos", "osx" if MAC else "linux", "--targetarch", arch, "-O"]
    made = subprocess.run([str(c) for c in command], capture_output=True, text=True, env={**clean, "DOTNET_ROOT": str(repo / ".dotnet"), "DOTNET_ROLL_FORWARD": "LatestMajor", "DOTNET_ROLL_FORWARD_TO_PRERELEASE": "1"})
    if made.returncode:
        finish(f"RESULT: failed, {target} was not precompiled: {(made.stdout + made.stderr)[-800:]}", 1)
say(f"- precompiled with {crossgen.relative_to(repo)}: " + ", ".join(f"{t} {(here / t).stat().st_size} -> {(here / 'r2r' / t).stat().st_size}" for t, _, _ in programs[:3]))
evidence = Evidence(out, [*roots.values()])


def start(command, name, settings=None, limit=900):
    log, began = out / (re.sub(r"[^\w.]+", "-", name) + ".log"), time.time()
    with open(log, "wb") as f:
        q = subprocess.Popen([str(c) for c in command], cwd=here, env={**clean, "DOTNET_DbgEnableMiniDump": "0", **(settings or {})}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, start_new_session=True)
        try:
            code = q.wait(limit)
        except subprocess.TimeoutExpired:
            evidence.hang(q.pid, name, log)
            q.kill()
            q.wait()
            code = "timeout"
    if code not in (0, 100):
        evidence.crash(name, began, log, wait=15 if MAC else 0)
    return code, log.read_text(errors="replace")


expected = {}
for target, _, _ in programs:
    name = target[:-4]
    (here / f"{name}.runtimeconfig.json").write_text('{"runtimeOptions": {"tfm": "net%s.0", "framework": {"name": "Microsoft.NETCore.App", "version": "%s"}}}' % (version.split(".")[0], version))
    expected[name] = start([dotnet, "exec", target], f"{name} with a JIT")
    if expected[name][0] not in (0, 100):
        bad.append(f"{name} with a JIT")
modes = [("after Release", {}, ""), ("before Release", {}, ""), ("after Checked", {}, ""), ("after Checked", {"DOTNET_GCStress": "3"}, " GCStress 3")]
for which, settings, label in modes:
    good = []
    for name, folder in [(n, f) for f in ("r2r/", "") for n in expected]:
        if label and name.startswith("random") and name != "random1":
            continue
        code, text = start([roots[which] / "corerun", f"{folder}{name}.dll"], f"{folder}{name} {which}{label}", settings, 2400)
        same = (code, text) == expected[name]
        good.append(same)
        if not same:
            a, b = expected[name][1].splitlines(), text.splitlines()
            say(f"  - DIFFERENT {folder}{name}, {which}{label}: exit code {code} instead of {expected[name][0]}, lines {len(b)} instead of {len(a)}, first differences {[(x, y) for x, y in zip(a, b) if x != y][:4]} {b[-2:] if len(b) != len(a) else ''}")
            if which != "before Release":
                bad.append(f"{folder}{name} {which}{label}")
    say(f"- {which}{label}: {sum(good)} of {len(good)} programs print the same as with the JIT")
times = {}
for turn in range(3):
    for which in ("before Release", "after Release"):
        for folder in ("r2r/", ""):
            code, text = start([roots[which] / "corerun", f"{folder}deleg.dll", "time", 200], f"{folder}time {which} {turn}")
            found = dict(l.split("\t") for l in text.splitlines() if "\t" in l)
            times.setdefault((which, folder), []).append(float(found.get("static", 0)))
            say(f"- time {turn + 1}, {which}, {'precompiled' if folder else 'interpreted'}, ns: " + "; ".join(f"{k} {v}" for k, v in found.items()))
if min(times["after Release", "r2r/"]) > min(times["before Release", "r2r/"]) * 0.7:
    bad.append("the precompiled calls of a static method are not faster, so the new code didn't run")
finish(f"RESULT: {len(bad)} differences with the patch{': ' + ', '.join(bad) if bad else ''}", bool(bad))
