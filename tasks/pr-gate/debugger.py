"""Runs some of the new tests while the native debugger cdb is attached (Windows only).

python debugger.py <Core_Root with the changes> <Core_Root of main> <directory with the test programs> <output directory>
attached: cdb is attached during the whole run. repeated: cdb attaches, writes the stacks of all threads and detaches, again and again.
The exit code has to be the same as without a debugger. Exit code 0: nothing is worse with the changes.
"""
import os, pathlib, platform, subprocess, sys, time

arch = "arm64" if platform.machine().lower() in ("arm64", "aarch64") else "x64"
cdb = next((c for c in (pathlib.Path(os.environ.get("ProgramFiles(x86)", "C:/")) / f"Windows Kits/{v}/Debuggers/{arch}/cdb.exe" for v in ("10", "11")) if c.exists()), None)
if os.name != "nt" or not cdb:
    print("RESULT: skipped, no cdb")
    sys.exit(0)
new, main, programs, out = (pathlib.Path(x).resolve() for x in sys.argv[1:5])
out.mkdir(parents=True, exist_ok=True)
MCJ = {"DOTNET_MultiCoreJitMinNumCpus": "1", "DOTNET_TieredPGO": "0"}
OSR = {"DOTNET_OSR_BackgroundCompilation": "1", "DOTNET_TC_OnStackReplacement_InitialCounter": "1", "DOTNET_OSR_HitLimit": "1", "DOTNET_TC_CallCountingDelayMs": "0"}
CASES = [("CollectibleAssemblies", ["Run.dll", "CollectibleAssemblies.dll"], {}), ("SteadyNewMethods", ["Run.dll", "SteadyNewMethods.dll"], {}),
         ("McjCollectibleAssembly", ["McjCollectibleAssembly.dll"], MCJ), ("McjLoadContexts", ["McjLoadContexts.dll"], MCJ), ("McjInMemoryAssembly", ["McjInMemoryAssembly.dll"], MCJ),
         ("CollectInFilter", ["Run.dll", "CollectInFilter.dll"], {}), ("CollectAfterCatch", ["Run.dll", "CollectAfterCatch.dll"], {}),
         ("CollectibleAssemblies-osr", ["Run.dll", "CollectibleAssemblies.dll"], OSR), ("SteadyNewMethods-osr", ["Run.dll", "SteadyNewMethods.dll"], OSR)]
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}


def run(root, name, argv, env, mode):
    log = out / f"{name}.{mode}.{'new' if root == new else 'main'}"
    with open(f"{log}.txt", "wb") as o, open(f"{log}.cdb.txt", "wb") as c:
        q = subprocess.Popen([str(root / "corerun.exe"), str(programs / argv[0]), *[str(programs / x) if x.endswith(".dll") else x for x in argv[1:]]], cwd=programs, stdout=o, stderr=subprocess.STDOUT,
                             env={**clean, "CORE_ROOT": str(root), "DOTNET_DbgEnableMiniDump": "0", **env})
        end = time.time() + 600
        attached = 0
        debugger = None
        while q.poll() is None and time.time() < end:
            if mode == "attached" and debugger is None:
                # -g and -G: don't stop at the first and at the last breakpoint. Access violations are normal in the runtime, so only an unhandled one stops.
                debugger = subprocess.Popen([str(cdb), "-p", str(q.pid), "-g", "-G", "-c", "sxd av"], stdin=subprocess.DEVNULL, stdout=c, stderr=subprocess.STDOUT)
                attached = 1
            elif mode == "repeated":
                r = subprocess.run([str(cdb), "-p", str(q.pid), "-c", "~*k 8; qd"], stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=120)
                c.write(r.stdout)
                attached += b"Child-SP" in r.stdout
            time.sleep(0.05)
        if q.poll() is None:
            q.kill()
            q.wait()
            return "timeout", attached
        if debugger:
            try:
                debugger.wait(30)
            except subprocess.TimeoutExpired:
                debugger.kill()
        return q.returncode, attached


worse = 0
for name, argv, env in CASES:
    for mode in ("none", "attached", "repeated"):
        (a, n), (b, _) = run(new, name, argv, env, mode), run(main, name, argv, env, mode)
        # without the changes some of these tests fail, so compare with the run without a debugger too
        if mode == "none":
            plain = a
        bad = a != plain or a != 100 and b == 100
        worse += bad
        print(f"{'WORSE' if bad else 'ok':6}{name:28}{mode:10} main {b}, with the changes {a}, attached {n} times", flush=True)
print(f"RESULT: {'nothing is worse with a debugger' if not worse else f'{worse} cases are worse with a debugger'}")
sys.exit(1 if worse else 0)
