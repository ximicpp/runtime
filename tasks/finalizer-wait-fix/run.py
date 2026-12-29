"""run.py REPO RESULTS built|released: a program that first calls GC.WaitForPendingFinalizers, started again and again beside 12 endless loops.
A start that needs more than 10 seconds is looked at again for 60 seconds: then it is slow or it stops for good. The first that stop: native stacks of all threads.
built: the commit as it is, Release, without any change and without the interpreter. released: .NET as it was shipped"""
import collections, hashlib, json, os, pathlib, platform, re, subprocess, sys, time, urllib.request
from concurrent.futures import ThreadPoolExecutor

repo, results, kind = pathlib.Path(sys.argv[1]).resolve(), pathlib.Path(sys.argv[2]).resolve(), sys.argv[3]
sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent.parent))
from evidence import Evidence, without_secrets

out, work = results / "after", pathlib.Path(r"C:\w")
out.mkdir(parents=True, exist_ok=True)
work.mkdir()
texts, began = [], time.time()
MINUTES, LOOPS = 15, 12


def say(text):
    print(text, flush=True)
    texts.append("- " + text)


def shown(*command):
    print(">", *command, flush=True)
    q = subprocess.Popen([str(c) for c in command], cwd=repo, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    for line in q.stdout:
        print(line, end="", flush=True)
    return q.wait()


def finish(good, text):
    result = f"RESULT: {'complete' if good else 'NOT complete'}, {text}"
    (out / "summary.md").write_text("\n".join([*texts, result]) + "\n", encoding="utf-8")
    (results / "after.txt").write_text(result, encoding="utf-8")
    print(result, flush=True)
    sys.exit(not good)


say(f"{platform.platform()}, {platform.processor()}, {os.cpu_count()} CPUs, commit {subprocess.run(['git', 'rev-parse', 'HEAD'], cwd=repo, capture_output=True, text=True).stdout.strip()}")
(work / "p.cs").write_text("""using System;
static class P
{
    static int Main(string[] a)
    {
        if (a[0] == "wait") GC.WaitForPendingFinalizers();
        if (a[0] == "collect") { GC.Collect(); GC.WaitForPendingFinalizers(); }
        Console.WriteLine("done"); return 100;
    }
}""")
clean = without_secrets({k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))})
clean["DOTNET_DbgEnableMiniDump"] = "0"
if kind == "built":
    code = shown("cmd", "/d", "/c", "build.cmd", "-s", "clr+libs", "-c", "Release", "-a", "x64")
    say(f"build.cmd -s clr+libs -c Release -a x64: ended with {code}")
    if code:
        finish(False, "the build")
    product = repo / "artifacts/bin/coreclr/windows.x64.Release"
    libraries = next(f.parent for f in (repo / "artifacts/bin").glob("microsoft.netcore.app.runtime.*/Release/runtimes/*/lib/*/System.Runtime.dll"))
    dotnet, references = repo / ".dotnet/dotnet.exe", [*libraries.glob("System*.dll"), product / "IL/System.Private.CoreLib.dll"]
    csc = next((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
    command, more, symbols, program = [product / "corerun.exe", work / "p.dll"], {"CORE_ROOT": str(product), "CORE_LIBRARIES": str(libraries), "DOTNET_InterpMode": "0"}, [product / "PDB", product], "corerun"
    say(f"coreclr.dll sha256 {hashlib.sha256((product / 'coreclr.dll').read_bytes()).hexdigest()[:16]}")
else:
    (work / "install.ps1").write_bytes(urllib.request.urlopen("https://dot.net/v1/dotnet-install.ps1", timeout=180).read())
    for more in (["-Runtime", "dotnet", "-Version", "11.0.1"], ["-Version", "10.0.100"]):  # the second one has the compiler
        shown("powershell", "-NoProfile", "-ExecutionPolicy", "ByPass", "-File", work / "install.ps1", *more, "-InstallDir", work / "dotnet")
    dotnet, shared = work / "dotnet/dotnet.exe", work / "dotnet/shared/Microsoft.NETCore.App/11.0.1"
    csc = next((work / "dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
    references = sorted((work / "dotnet/packs/Microsoft.NETCore.App.Ref").glob("*/ref/net*"))[-1].glob("*.dll")
    (work / "p.runtimeconfig.json").write_text(json.dumps({"runtimeOptions": {"tfm": "net11.0", "framework": {"name": "Microsoft.NETCore.App", "version": "11.0.1"}}}))
    command, more, symbols, program = [dotnet, work / "p.dll"], {"DOTNET_ROOT": str(work / "dotnet"), "DOTNET_ROLL_FORWARD": "Disable"}, [shared], "dotnet"
    say(f".NET 11.0.1 as shipped, coreclr.dll sha256 {hashlib.sha256((shared / 'coreclr.dll').read_bytes()).hexdigest()[:16]}")
subprocess.run([str(dotnet), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-optimize+", f"-out:{work / 'p.dll'}", *(f"-r:{f}" for f in references), str(work / "p.cs")], check=True, env=clean)
evidence = Evidence(out, symbols, program=program, dumps=1, reports=4)
evidence.prepare()


def run(job):
    how, i, end = job
    if time.time() > end:
        return how, None, 0
    start, log = time.time(), out / f"{how}-{i:05}.log"
    with open(log, "wb") as f:
        q = subprocess.Popen([*map(str, command), how], cwd=work, env={**clean, **more}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT)
        try:
            state = str(q.wait(10))
        except subprocess.TimeoutExpired:
            try:
                state = f"slow, {q.wait(60)}"
            except subprocess.TimeoutExpired:
                state = "STOPS"
                evidence.hang(q.pid, f"{how} {i}", log)
                q.kill()
                q.wait()
    if state.endswith("100"):
        log.unlink()
    else:
        print(f"{how} {i}: {state}", log.read_text(errors="replace")[-800:], flush=True)
    return how, state, time.time() - start


total = {}
for how, minutes, loops in (("none", 1, LOOPS), ("wait", MINUTES, LOOPS), ("collect", 5, LOOPS), ("wait", 2, 0)):
    others = [subprocess.Popen([sys.executable, "-c", "while True: pass"]) for _ in range(loops)]
    end, states, seconds = time.time() + minutes * 60, collections.Counter(), []
    with ThreadPoolExecutor(8) as pool:
        for _, state, s in pool.map(run, [(how, i, end) for i in range(20000)]):
            if state is not None:
                states[state] += 1
                seconds.append(s)
    for q in others:
        q.kill()
    total[how, loops] = states
    say(f"first call '{how}', beside {loops} loops: {sum(states.values())} starts, {dict(states)}, seconds {min(seconds):.2f} to {max(seconds):.2f}")
finish(True, "; ".join(f"{h} beside {l} loops: {s['STOPS']} of {sum(s.values())} stop" for (h, l), s in total.items()))
