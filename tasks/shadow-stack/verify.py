"""Exceptions in the interpreter on a Windows machine with hardware shadow stacks: several builds on the same machine.
The tests come from the first build. A machine without shadow stacks can't show the fault, the result says so"""
import argparse, collections, os, pathlib, re, shutil, subprocess, sys
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument("--" + name, required=True)
p.add_argument("--builds", required=True, help="name=folder=modes for each build, folder - is the first one")
p.add_argument("--rounds", type=int, default=1)
a = p.parse_args()
here = pathlib.Path(__file__).resolve().parent
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
first, tests = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
sys.path.insert(0, str(here.parent / "async-catch-result"))
from programs import build
build(here, a.repo, first, [("made/Cet.exe.dll", ["Cet.cs"], ()), ("made/Throws.dll", ["Throws.cs"], ())])

INTERPRET = {"DOTNET_InterpMode": "1", "DOTNET_Interpreter": "*"}
NEW = {**INTERPRET, "DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpTieringThreshold": "1"}
BACKGROUND = {**NEW, "DOTNET_InterpTieredCompilation": "1"}
MODES = {"jit": {}, "old": INTERPRET, "old-all": {**INTERPRET, "DOTNET_InterpMode": "3"}, "new": NEW, "background": BACKGROUND, "lookahead": {**BACKGROUND, "DOTNET_InterpLookahead": "2"}, "all": {**NEW, "DOTNET_InterpMode": "3"}, "project": {}}
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}


def run(root, mode, dll, arguments=()):
    # The settings of the test's own project are in its script
    own = dict(re.findall(r"^set (DOTNET_\w+)=([^\"\r\n%]*)", dll.with_suffix(".cmd").read_text(errors="replace"), re.M)) if mode == "project" and dll.with_suffix(".cmd").exists() else {}
    environment = {**clean, "CORE_ROOT": str(root), "CORE_LIBRARIES": str(root), "DOTNET_DbgEnableMiniDump": "0", **MODES[mode], **own}
    try:
        made = subprocess.run([str(root / "corerun.exe"), str(dll), *arguments], cwd=dll.parent, env=environment, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=600)
        return made.returncode & 0xFFFFFFFF, made.stdout
    except subprocess.TimeoutExpired as e:
        return "timeout", str(e.stdout or "")


subprocess.run(["pwsh", "-NoProfile", "-Command", "Get-CimInstance Win32_Processor | Format-List Name; Get-CimInstance Win32_OperatingSystem | Format-List Caption, BuildNumber; (Get-ProcessMitigation -System).UserShadowStack | Format-List"])
programs = [(f"Throws {c}", here / "made/Throws.dll", (c,)) for c in "Same Callee Rethrow FromCatch Finally Filter Captured Far Null Compiled Reverse Iterator".split()]
for script in sorted([*tests.glob("async/**/*.cmd"), *tests.glob("JIT/interpreter/**/*.cmd")]):
    if script.with_suffix(".dll").exists() and ("async" == script.relative_to(tests).parts[0] or re.search("(?i)exception|throw", script.stem)):
        programs.append((script.stem, script.with_suffix(".dll"), ()))
print(len(programs), "programs")
on, table, kinds = {}, collections.defaultdict(dict), {}
for entry in a.builds.split(","):
    build_name, folder, modes = entry.split("=")
    root = first if folder == "-" else next(pathlib.Path(folder).glob("artifacts/tests/coreclr/*/Tests/Core_Root"))
    # The compiler and the runtime of a build belong together, so nothing is copied between the folders
    code, text = run(root, "jit", here / "made/Cet.exe.dll")
    print(f"{build_name}: {root}\n{text.strip()}", flush=True)
    if "this process uses them: False" in text and "has shadow stacks: True" in text:
        # Only on this rented machine: switch them on for corerun
        print(subprocess.run(["pwsh", "-NoProfile", "-Command", "Set-ProcessMitigation -Name corerun.exe -Enable UserShadowStack"], capture_output=True, text=True).stderr[-500:])
        code, text = run(root, "jit", here / "made/Cet.exe.dll")
        print("after switching them on:", text.strip(), flush=True)
    on[build_name] = "this process uses them: True" in text
    for mode in modes.split("+"):
        with ThreadPoolExecutor(4) as pool:
            # The first result that isn't 100 counts
            results = list(pool.map(lambda x: next((r for r in (run(root, mode, x[1], x[2]) for _ in range(a.rounds)) if r[0] != 100), (100, "")), programs))
        wrong = 0
        for (name, _, _), (code, text) in zip(programs, results):
            table[name][build_name, mode] = code
            if code != 100:
                wrong += 1
                kind = next((l.split("): ", 1)[-1].strip() for l in text.splitlines() if "Assert failure" in l), "") or next((l.strip()[:160] for l in text.splitlines() if "xception" in l or "Fatal" in l), "")
                print(f"  not 100: {build_name} {mode} {name}: {code if code == 'timeout' else hex(code)} {kind}", flush=True)
                (out / f"{build_name}-{mode}-{name.replace(' ', '-')}.log").write_text(text, encoding="utf-8")
                if kind not in kinds:
                    kinds[kind] = 1
                    print("    first of its kind:", *text.strip().splitlines()[-45:], sep="\n    ", flush=True)
        print(f"{build_name} {mode}: {wrong} of {len(programs)} are not 100", flush=True)
print("\nFAILS IN SOME MODES ONLY")
for name, codes in table.items():
    if len(set(codes.values())) > 1:
        print(" ", name, " ".join(f"{b}/{m}:{'ok' if c == 100 else c if c == 'timeout' else hex(c)}" for (b, m), c in codes.items()))
print("RESULT: shadow stacks " + ("on in all builds" if all(on.values()) else f"on: {on}") + ", " + ", ".join(f"{b} {m} {sum(c.get((b, m)) != 100 for c in table.values())}" for b, m in next(iter(table.values()))) + f" of {len(programs)} not 100")
