"""released.py REPO RESULTS: stepcheck.py with two released x86 versions of .NET and the small debugger in stepdbg/"""
import pathlib, re, subprocess, sys, urllib.request

results = pathlib.Path(sys.argv[2])
out = results / "after"
out.mkdir(parents=True, exist_ok=True)
work = pathlib.Path(r"C:\stepout")
work.mkdir()
here = pathlib.Path(__file__).resolve().parent
print(subprocess.run(["cmd", "/c", "ver"], capture_output=True, text=True).stdout, sys.getwindowsversion())
script = work / "dotnet-install.ps1"
script.write_bytes(urllib.request.urlopen("https://dot.net/v1/dotnet-install.ps1", timeout=120).read())
install = ["powershell", "-NoProfile", "-ExecutionPolicy", "ByPass", "-File", str(script)]
subprocess.run([*install, "-Channel", "10.0", "-InstallDir", str(work / "sdk")], check=True)
VERSIONS = {"11.0.1": work / "x86-11", "10.0.16": work / "x86-10", "9.0.23": work / "x86-9"}
for version, folder in VERSIONS.items():
    subprocess.run([*install, "-Architecture", "x86", "-Runtime", "dotnet", "-Version", version, "-InstallDir", str(folder)], check=True)
lines, found, tested = [], [], 0
for version, folder in VERSIONS.items():
    target = work / f"work-{version}"
    done = subprocess.run([sys.executable, "-u", str(here / "stepcheck.py"), "--framework", str(folder / "shared/Microsoft.NETCore.App" / version), "--stepdbg", str(VERSIONS["11.0.1"]),
                           "--sdk", str(work / "sdk"), "--work", str(target), "--seeds", "", "--steps", "stepOut", "--jobs", "1"], capture_output=True, text=True, errors="replace")
    print(f"== .NET {version} x86, exit code {done.returncode}", done.stdout, done.stderr[-3000:], sep="\n", flush=True)
    counts = {k: len(re.findall(rf"^{k}", done.stdout, re.M)) for k in ("FAULT 89", "right", "OTHER", "NOT TESTED", "BAD")}
    tested += counts["FAULT 89"] + counts["right"] + counts["OTHER"]
    found.append(f"{version} x86: {counts}")
    lines += [f"## .NET {version} x86", "", "```", done.stdout.strip(), done.stderr[-3000:].strip(), "```", "", str(counts), ""]
    # The logs of the stops that aren't as expected
    for f in sorted(target.glob("*/*")):
        if f.suffix in (".log", ".trace") and re.search(rf"^(OTHER|NOT TESTED|BAD) +{re.escape(f.parent.name)}, breakpoint in line {f.stem.split('-')[-1]},", done.stdout, re.M):
            (out / version / f.parent.name).mkdir(parents=True, exist_ok=True)
            (out / version / f.parent.name / f.name).write_bytes(f.read_bytes())
(out / "summary.md").write_text("\n".join(lines), encoding="utf-8")
result = "RESULT: " + "; ".join(found) if tested else "Nothing was tested"
print(result)
(results / "after.txt").write_text(result)
