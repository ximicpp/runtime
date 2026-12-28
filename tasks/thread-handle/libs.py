"""libs.py REPO RESULTS PROJECT TEST: one library test project three times with the runtime before the change and three times after it. The tests are
the ones with the change in both cases, only the runtime library differs"""
import hashlib, os, pathlib, platform, re, shutil, subprocess, sys, time
import xml.etree.ElementTree as ET

repo, results, project, new = pathlib.Path(sys.argv[1]).resolve(), pathlib.Path(sys.argv[2]).resolve(), sys.argv[3], sys.argv[4]
MAC = sys.platform == "darwin"
system, arch = "osx" if MAC else "linux", "arm64" if platform.machine() in ("arm64", "aarch64") else "x64"
library = "libcoreclr.dylib" if MAC else "libcoreclr.so"
out = results / "after"
out.mkdir(parents=True, exist_ok=True)
lines, states = [], {}


def say(text):
    print(text, flush=True)
    lines.append(text)


def finish(text, code):
    say(text)
    (out / "summary.md").write_text("\n".join(lines) + "\n", encoding="utf-8")
    (results / "after.txt").write_text(text)
    sys.exit(code)


def run(*c):
    print(">", *c, flush=True)
    if (code := subprocess.run([str(x) for x in c], cwd=repo).returncode):
        finish(f"RESULT: failed with exit code {code}: {' '.join(map(str, c))[:200]}", 1)


product = repo / f"artifacts/bin/coreclr/{system}.{arch}.Checked"
name = pathlib.Path(project).stem
run("git", "checkout", "HEAD~1", "--", "src/coreclr")
run("./build.sh", "-s", "clr+libs+clr.hosts", "-c", "Release", "-rc", "Checked", "-lc", "Release", "-arch", arch)
testhost = next((repo / "artifacts/bin/testhost").glob(f"net*-{system}-Release-{arch}/shared/Microsoft.NETCore.App/*"))
digest = lambda f: hashlib.sha256(f.read_bytes()).hexdigest()[:16]


def test(phase):
    target = testhost / library
    target.unlink()
    shutil.copy2(product / library, target)
    say(f"- {phase}: {library} {digest(target)}")
    states[phase] = []
    for repeat in range(1, 4):
        started, log = time.time(), out / f"{phase}-{repeat}.log"
        with open(log, "wb") as f:
            try:
                code = subprocess.run(["./dotnet.sh", "build", str(repo / "src/libraries" / project), "/t:Test", "-c", "Release", "/p:RuntimeConfiguration=Checked", f"/p:TargetOS={system}", f"/p:TargetArchitecture={arch}"], cwd=repo, stdout=f, stderr=subprocess.STDOUT, timeout=2400).returncode
            except subprocess.TimeoutExpired:
                code = "timeout"
        if digest(target) != digest(product / library):
            finish("RESULT: failed, the test run has replaced the runtime", 1)
        text = log.read_text(errors="replace")
        files = sorted((repo / "artifacts/bin" / name).rglob("testResults.xml"), key=lambda x: x.stat().st_mtime)
        if not files or files[-1].stat().st_mtime < started:
            asserts = re.findall(r"(?:ASSERT FAILED|Assert failure)[^\n]*(?:\n[^\n]*){0,4}", text)[:1]
            states[phase].append("no results")
            say(f"- {phase}, run {repeat}: NO RESULTS, exit code {code}, {time.time() - started:.0f} s, {' '.join(asserts)[:600]}")
            print(text[-6000:], flush=True)
            continue
        tests = list(ET.parse(files[-1]).getroot().iter("test"))
        bad = [t for t in tests if t.get("result") == "Fail"]
        mine = [t.get("result") for t in tests if new in t.get("name")]
        states[phase].append("Fail" if bad else "Pass" if mine == ["Pass"] else f"{new} {mine}")
        say(f"- {phase}, run {repeat}: {len(tests)} tests, {len(bad)} fail, {sum(t.get('result') == 'Skip' for t in tests)} skipped, {new} {mine}, {time.time() - started:.0f} s, exit code {code}")
        for t in bad:
            say(f"    - FAIL {t.get('name')[:300]}: " + re.sub(r"\s+", " ", "".join(t.find("failure").itertext()) if t.find("failure") is not None else "")[:400])


test("before")
run("git", "checkout", "HEAD", "--", "src/coreclr")
run("./build.sh", "-s", "clr.runtime", "-c", "Release", "-rc", "Checked", "-lc", "Release", "-arch", arch)
test("after")
finish(f"RESULT: {'passes with the change' if set(states['after']) == {'Pass'} else 'NOT as expected'}, before {states['before']}, after {states['after']}", set(states["after"]) != {"Pass"})
