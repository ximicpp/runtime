"""run.py REPO RESULTS head|main: the stress test of the cDAC on Windows x86.
head: the commit as it is, then with patches/repair.patch in the cDAC only. main: another commit with patches/scenario-only.patch"""
import collections, hashlib, os, pathlib, platform, re, shutil, subprocess, sys, time

repo, results, kind = pathlib.Path(sys.argv[1]).resolve(), pathlib.Path(sys.argv[2]).resolve(), sys.argv[3]
here, out = pathlib.Path(__file__).resolve().parent, results / "after"
out.mkdir(parents=True, exist_ok=True)
os.environ["MSBUILDDISABLENODEREUSE"] = "1"
began, texts, stats = time.time(), [], {}


def say(text):
    text = f"{text} ({(time.time() - began) / 60:.0f} min)"
    print(text, flush=True)
    texts.append(text)


def finish(good, text):
    result = f"RESULT: {'complete' if good else 'NOT complete'}, {text}"
    (out / "summary.md").write_text("\n".join("- " + t for t in [*texts, result]) + "\n", encoding="utf-8")
    (results / "after.txt").write_text(result, encoding="utf-8")
    print(result, flush=True)
    sys.exit(not good)


def shown(command, **more):
    print(">", *command, flush=True)
    q = subprocess.Popen([str(c) for c in command], cwd=repo, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", **more)
    for line in q.stdout:
        print(line, end="", flush=True)
    return q.wait()


def build(subset):
    code = shown(["cmd", "/d", "/c", "build.cmd", "-arch", "x86", "-s", subset, "-c", "Release", "-rc", "checked", "-lc", "Release"])
    say(f"build.cmd -arch x86 -s {subset}: ended with {code}")
    if code:
        finish(False, f"the build of {subset} ended with {code}")


digest = lambda f: hashlib.sha256(f.read_bytes()).hexdigest()[:16]
say(f"{platform.platform()}, {os.environ.get('PROCESSOR_IDENTIFIER')}, {os.cpu_count()} CPUs")
shown(["git", "log", "-3", "--format=%H %s"])
if kind == "main" and shown(["git", "apply", here / "patches/scenario-only.patch"]):
    finish(False, "the scenario does not apply")
shown(["git", "status", "--short", "--untracked-files=no"])
build("clr+libs+tools.cdac+tools.cdacstresstests")
root = next((repo / "artifacts/bin/testhost").glob("net*-windows-*-x86/shared/Microsoft.NETCore.App/*/corerun.exe")).parent
reader = root / "mscordaccore_universal.dll"
say(f"CORE_ROOT {root}: " + ", ".join(f"{n} {digest(root / n)}" for n in ("corerun.exe", "coreclr.dll", "clrjit.dll", "mscordaccore_universal.dll") if (root / n).exists()))
machine = (root / "coreclr.dll").read_bytes()
at = int.from_bytes(machine[60:64], "little")
say(f"coreclr.dll is for machine {int.from_bytes(machine[at + 4:at + 6], 'little'):#x} (0x14c is x86)")
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
programs = {f.stem: f for f in sorted((repo / "artifacts/bin/StressTests").rglob("*.dll")) if f.with_suffix(".runtimeconfig.json").exists()}
print("programs:", *programs.values(), sep="\n", flush=True)


def stress(title, name, flags):
    log = out / f"{title}-{name}-{flags}.txt"
    env = {**clean, "CORE_ROOT": str(root), "DOTNET_CdacStress": flags, "DOTNET_CdacStressLogFile": str(log), "DOTNET_CdacStressFailFast": "0", "DOTNET_ContinueOnAssert": "1"}
    try:
        r = subprocess.run([str(root / "corerun.exe"), str(programs[name])], cwd=programs[name].parent, env=env, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=1200)
        code, text = r.returncode, r.stdout.decode(errors="replace")
    except subprocess.TimeoutExpired as e:
        code, text = "timeout", (e.stdout or b"").decode(errors="replace")
    lines = log.read_text(errors="replace").splitlines() if log.exists() else []
    kinds = collections.Counter(m[1] for l in lines if (m := re.match(r"\[(PASS|FAIL|KNOWN_ISSUE|ARG_FAIL|ARG_ERROR|ARG_SKIP|ARG_PASS)\]", l)))
    summary = [l for l in lines if re.match(r"\[(GC|ARG)_STATS\]", l)]
    stats[title, name, flags] = code, kinds, summary
    say(f"{title}, {name}, {flags}: exit code {code}, {dict(kinds)}, {' | '.join(summary) or 'NO STATISTICS'}")
    if code != 100 or kinds["FAIL"] or kinds["ARG_FAIL"] or kinds["ARG_ERROR"] or not summary:
        print(f"=== output of {title} {name} {flags}", text[-3000:], sep="\n")
        differences = [i for i, l in enumerate(lines) if "MISMATCH" in l or "ONLY(" in l or l.startswith(("[ARG_FAIL]", "[ARG_ERROR]"))]
        print("--- differences", *(lines[i][:220] for i in differences[:60]), "=== END", sep="\n", flush=True)
        where = collections.Counter(re.sub(r"0x[0-9A-Fa-f]+|\d+", "N", lines[i].strip())[:160] for i in differences)
        texts.append(f"  kinds of differences: {where.most_common(8)}")


first = "main-scenario" if kind == "main" else "head"
stress(first, "ExceptionHandling", "0x10101")
if kind == "main":
    code, kinds, summary = stats[first, "ExceptionHandling", "0x10101"]
    finish(bool(summary), f"exit code {code}, {dict(kinds)}, {summary}")
others = [n for n in programs if n != "VarArgs"]  # the suite leaves it out for the first check
for name in others:
    stress("head", name, "0x101")
for name in programs:
    stress("head", name, "0x201")
if shown(["git", "apply", here / "patches/repair.patch"]):
    finish(False, "the repair does not apply")
before = digest(reader)
build("tools.cdac")
made = [f for f in (repo / "artifacts/bin").rglob("mscordaccore_universal.dll") if "testhost" not in f.parts and "x86" in str(f)]
print("built:", *(f"{f} {digest(f)} {time.ctime(f.stat().st_mtime)}" for f in made), sep="\n", flush=True)
new = max((f for f in made if f.stat().st_size > 1_000_000 and digest(f) != before), key=lambda f: f.stat().st_mtime, default=None)
if not new:
    finish(False, "no new mscordaccore_universal.dll was built")
shutil.copy2(new, reader)
say(f"mscordaccore_universal.dll was {before}, is now {digest(reader)}, from {new.relative_to(repo)}")
stress("repair", "ExceptionHandling", "0x10101")
for name in others:
    stress("repair", name, "0x101")
for name in programs:
    stress("repair", name, "0x201")
# The suite as it is, with this CORE_ROOT
(out / "suite").mkdir()
code = shown([repo / ".dotnet/dotnet.exe", "test", "src/native/managed/cdac/tests/StressTests", "-c", "Release", "--logger", "console;verbosity=normal"], env={**clean, "CORE_ROOT": str(root), "HELIX_WORKITEM_UPLOAD_ROOT": str(out / "suite")})
say(f"dotnet test of StressTests with the repair: ended with {code}")
wrong = {t: sorted(f"{n}/{f}" for (a, n, f), (c, k, s) in stats.items() if a == t and (c != 100 or not s or k["FAIL"] or k["ARG_FAIL"] or k["ARG_ERROR"])) for t in ("head", "repair")}
finish(True, f"not right on head: {wrong['head']}; with the repair: {wrong['repair']}; suite with the repair ended with {code}")
