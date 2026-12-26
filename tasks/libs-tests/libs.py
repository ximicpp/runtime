"""libs.py REPO RESULTS PROJECT...: builds the Release runtime and libraries as the official CI does, then runs these library tests and names every failure"""
import pathlib, re, subprocess, sys, time
import xml.etree.ElementTree as ET
repo, results = pathlib.Path(sys.argv[1]), pathlib.Path(sys.argv[2])
out = results / "after"
out.mkdir(parents=True, exist_ok=True)
code = subprocess.run(["cmd", "/d", "/c", "build.cmd", "-ci", "-arch", "x64", "-os", "windows", "-s", "clr+libs+clr.hosts", "-c", "Release"], cwd=repo).returncode
if code:
    (results / "after.txt").write_text(f"RESULT: the build failed, {code}")
    sys.exit(1)
lines, total, failed = [], 0, set()
for project in sys.argv[3:]:
    path, name = repo / "src/libraries" / project, pathlib.Path(project).stem
    for repeat in range(1, 4):
        started = time.time()
        log = out / f"{name}.{repeat}.log"
        with open(log, "wb") as f:
            try:
                code = subprocess.run(["cmd", "/d", "/c", "dotnet.cmd", "build", str(path), "/t:Test", "-c", "Release", "/p:TargetOS=windows", "/p:TargetArchitecture=x64"], cwd=repo, stdout=f, stderr=subprocess.STDOUT, timeout=2400).returncode
            except subprocess.TimeoutExpired:
                code = "timeout"
        files = sorted((repo / "artifacts/bin" / name).rglob("testResults.xml"), key=lambda x: x.stat().st_mtime)
        if not files or files[-1].stat().st_mtime < started:
            lines.append(f"- {name}, run {repeat}: NO RESULTS, exit code {code}")
            print(lines[-1], log.read_text(errors="replace")[-6000:], sep="\n", flush=True)
            failed.add(f"{name} without results")
            continue
        tests = list(ET.parse(files[-1]).getroot().iter("test"))
        bad = [t for t in tests if t.get("result") == "Fail"]
        total += len(tests)
        lines.append(f"- {name}, run {repeat}: {len(tests)} tests, {len(bad)} fail, {sum(t.get('result') == 'Skip' for t in tests)} skipped, {time.time() - started:.0f} s, exit code {code}")
        print(lines[-1], flush=True)
        for t in bad:
            message = re.sub(r"\s+", " ", "".join(t.find("failure").itertext()) if t.find("failure") is not None else "")[:400]
            failed.add(t.get("name"))
            lines.append(f"    - FAIL {t.get('name')[:300]}: {message}")
            print(lines[-1], flush=True)
(out / "summary.md").write_text("\n".join(lines) + "\n", encoding="utf-8")
text = f"RESULT: ran {total} tests, {len(failed)} different ones fail"
print(text)
(results / "after.txt").write_text(text)
