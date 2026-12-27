"""released.py REPO RESULTS CHANNEL[:QUALITY] [--runs 1000]: HostAsk.cs as three kinds of apps with a released .NET. How do they end while a
thread asks the host for paths? Stacks of the first crashes and hangs, with Microsoft's public symbols"""
import argparse, collections, itertools, os, pathlib, re, shutil, signal, subprocess, sys, threading, time, urllib.request
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
p.add_argument("repo")
p.add_argument("results", type=pathlib.Path)
p.add_argument("channel")
p.add_argument("--runs", type=int, default=1000)
p.add_argument("--program", default="HostAsk")
p.add_argument("--perturb-only", action="store_true", help="only with overwritten freed memory")
a = p.parse_args()
here = pathlib.Path(__file__).resolve().parent
out = a.results / "after"
out.mkdir(parents=True, exist_ok=True)
work = pathlib.Path("/home/runner/released")
shutil.rmtree(work, ignore_errors=True)
work.mkdir()
cores = pathlib.Path("/home/runner/cores")
cores.mkdir(exist_ok=True)
summary = []
channel, _, quality = a.channel.partition(":")


def say(text):
    print(text, flush=True)
    summary.append(text)


def finish(text, code):
    print(text, flush=True)
    (out / "summary.md").write_text("\n".join(summary) + "\n")
    (a.results / "after.txt").write_text(text)
    sys.exit(code)


def run(command, **keywords):
    print(">", command, flush=True)
    if subprocess.run(["bash", "-c", command], cwd=work, **keywords).returncode:
        finish(f"RESULT: failed: {command[:200]}", 1)


run("sudo apt-get install -y -q gdb > /dev/null; sudo sysctl -w kernel.core_pattern=/home/runner/cores/core.%p; ldd --version | head -1; uname -r; lscpu | grep 'Model name'; nproc")
run(f"curl -fsSL https://dot.net/v1/dotnet-install.sh -o install.sh && bash install.sh --channel {channel} {'--quality ' + quality if quality else ''} --install-dir {work}/dotnet > install.log && tail -2 install.log")
dotnet = work / "dotnet/dotnet"
env = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_", "MALLOC_"))}
env.update(DOTNET_ROOT=str(work / "dotnet"), DOTNET_CLI_TELEMETRY_OPTOUT="1", DOTNET_NOLOGO="1")
sdk = subprocess.run([str(dotnet), "--version"], capture_output=True, text=True, env=env).stdout.strip()
runtime = sorted((work / "dotnet/shared/Microsoft.NETCore.App").iterdir())[-1]
commit = (runtime / ".version").read_text().split()[0]
say(f"- SDK {sdk}, runtime {runtime.name}, commit {commit}")
project = work / "HostAsk"
project.mkdir()
shutil.copy2(here / f"{a.program}.cs", project / "Program.cs")
(project / "HostAsk.csproj").write_text(f"""<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net{runtime.name.split('.')[0]}.0</TargetFramework>
    <Optimize>true</Optimize>
  </PropertyGroup>
</Project>
""")
major = runtime.name.split(".")[0]
if quality:
    (project / "nuget.config").write_text(f"""<configuration><packageSources><clear /><add key="nuget" value="https://api.nuget.org/v3/index.json" />
<add key="daily" value="https://pkgs.dev.azure.com/dnceng/public/_packaging/dotnet{major}/nuget/v3/index.json" /></packageSources></configuration>""")
APPS = {"self-contained single file": "--self-contained -p:PublishSingleFile=true", "framework-dependent single file": "--self-contained false -p:PublishSingleFile=true", "normal app": "--self-contained false"}
programs = {}
for name, options in APPS.items():
    target = work / name.replace(" ", "-")
    done = subprocess.run([str(dotnet), "publish", str(project), "-c", "Release", "-r", "linux-x64", *options.split(), "-o", str(target)], env=env, capture_output=True, text=True)
    print(done.stdout[-1500:], done.stderr[-500:], flush=True)
    if done.returncode:
        if quality:
            say(f"- {name}: can't be built with this version")
            continue
        finish(f"RESULT: failed, {name} can't be built", 1)
    shutil.rmtree(project / "obj", ignore_errors=True)
    shutil.rmtree(project / "bin", ignore_errors=True)
    programs[name] = target / "HostAsk"
    say(f"- {name}: {sorted((f.name, f.stat().st_size) for f in target.iterdir())[:6]}")
# The public symbols, by the build id of each file
symbols = work / "symbols"
files = {*programs.values(), *runtime.glob("lib*.so"), *(work / "dotnet/host/fxr").glob("*/libhostfxr.so")}
for file in sorted(files):
    found = re.search(r"Build ID: (\w+)", subprocess.run(["readelf", "-n", str(file)], capture_output=True, text=True).stdout)
    if not found:
        continue
    target = symbols / ".build-id" / found[1][:2] / f"{found[1][2:]}.debug"
    target.parent.mkdir(parents=True, exist_ok=True)
    try:
        with urllib.request.urlopen(f"https://msdl.microsoft.com/download/symbols/_.debug/elf-buildid-sym-{found[1]}/_.debug", timeout=120) as answer:
            target.write_bytes(answer.read())
        print("symbols for", file.name, target.stat().st_size, flush=True)
    except Exception as e:
        print("no symbols for", file.name, found[1], e, flush=True)
lock = threading.Lock()


def more(name):
    # A single-file app has no path of its own assembly, so it asks for one of the framework
    return runtime / "System.Linq.dll" if a.program == "ResolverAtExit" and "single" in name else ""


stacks = collections.Counter()


def gdb(title, *arguments):
    text = subprocess.run(["gdb", "-nx", "-batch", "-iex", f"set debug-file-directory {symbols}:/usr/lib/debug", "-iex", "set debuginfod enabled off", "-ex", "set pagination off", "-ex", "info threads",
                           "-ex", "bt 40", "-ex", "echo \\nALL THREADS\\n", "-ex", "thread apply all bt 45", *map(str, arguments)], capture_output=True, text=True, errors="replace").stdout
    text = "\n".join(l[:260] for l in text.splitlines() if not re.match(r"\[New LWP|warning:|Downloading", l))
    file = out / f"stack-{re.sub('[^a-z0-9]+', '-', title.lower())}.txt"
    file.write_text(text)
    print(f"=== STACK {title}", text[:14000], "=== END", sep="\n", flush=True)


def one(work_item):
    name, perturb, ms, threads, number = work_item
    e = dict(env, DOTNET_DbgEnableMiniDump="0", **({"MALLOC_PERTURB_": "165"} if perturb else {}))
    key = (name, perturb)
    keep = stacks[key] < 3
    command = f"ulimit -c {'unlimited' if keep else 0}; exec {programs[name]} {ms} {threads} {more(name)}"
    q = subprocess.Popen(["bash", "-c", command], env=e, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, start_new_session=True)
    try:
        text = q.communicate(timeout=40)[0].decode(errors="replace")
        code = str(q.returncode)
    except subprocess.TimeoutExpired:
        code, text = "hang", ""
    title = f"{name}{', freed memory overwritten' if perturb else ''}, run {number}, {ms} ms, {threads} threads, {code}"
    if code != "100":
        core = cores / f"core.{q.pid}"
        with lock:
            stacks[key] += 1
            if stacks[key] <= 3:
                print("NOT ENDED WELL", title, "output:", text.strip()[-600:], flush=True)
                if code == "hang":
                    subprocess.run(["sudo", "sysctl", "-q", "-w", "kernel.yama.ptrace_scope=0"])
                    gdb(title, "-p", q.pid)
                elif core.exists():
                    gdb(title, programs[name], core)
                else:
                    print("no core file", flush=True)
            core.unlink(missing_ok=True)
        if code == "hang":
            os.killpg(q.pid, signal.SIGKILL)
            q.wait()
    return name, perturb, f"{ms} ms, {threads} threads", code, bool(re.search(r"end [1-9]\d* (?:lookups|resolvers)", text))


total, bad = 0, 0
for name in programs:
    for perturb in ([True] if name == "normal app" or a.perturb_only else [False, True]):
        settings = list(itertools.islice(itertools.cycle([(ms, t) for ms in (20, 50) for t in (1, 4)]), a.runs))
        began = time.time()
        with ThreadPoolExecutor(3) as pool:
            rows = list(pool.map(one, [(name, perturb, ms, t, i) for i, (ms, t) in enumerate(settings, 1)]))
        codes = collections.Counter(r[3] for r in rows)
        total += len(rows)
        bad += len(rows) - codes["100"]
        say(f"- {name}{', MALLOC_PERTURB_=165' if perturb else ''}: {len(rows)} runs, exit codes {dict(codes)}; lookups before Main ended in {sum(r[4] for r in rows)}; {time.time() - began:.0f} s")
        for setting in sorted({r[2] for r in rows}):
            say(f"  - {setting}: {dict(collections.Counter(r[3] for r in rows if r[2] == setting))}")
finish(f"RESULT: runtime {runtime.name}, {total} runs, {bad} end in another way", 0)
