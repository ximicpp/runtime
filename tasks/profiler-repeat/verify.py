"""Two profiler tests, many times: the interpreter's optimizer in the background and ahead of time, at the first call and with the default threshold"""
import argparse, collections, os, pathlib, platform, re, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument("--" + name, required=True)
p.add_argument("--beside", default="", help="the Core_Root of another build, for the same tests")
p.add_argument("--times", type=int, default=20)
a = p.parse_args()
WINDOWS = os.name == "nt"
out, tests = pathlib.Path(a.out) / a.phase, pathlib.Path(a.tests)
out.mkdir(parents=True, exist_ok=True)
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_", "CORE_"))}
INTERPRET = {"DOTNET_InterpMode": "1", "DOTNET_Interpreter": "*", "DOTNET_InterpTieredCompilation": "1"}
FIRST, AHEAD = {"DOTNET_InterpTieringThreshold": "1"}, {"DOTNET_InterpLookahead": "2"}
MODES = {"jit": {}, "background, threshold 1": {**INTERPRET, **FIRST}, "ahead, threshold 1": {**INTERPRET, **FIRST, **AHEAD}, "background, default threshold": INTERPRET, "ahead, default threshold": {**INTERPRET, **AHEAD}}
builds = {"this": pathlib.Path(a.core_root), **({"beside": pathlib.Path(a.beside)} if a.beside else {})}
missing = 0


def between(text):
    """Do the calls of the test use the new code between the request and the revert?"""
    part = re.search(r"Requesting rejit with inliners for method InlineeTarget(.*?)(?:Requesting revert for method InlineeTarget|$)", text, re.S)
    if not part:
        return "no request"
    new, old = len(re.findall(r"rejit method 'InlineeTarget'!", part[1])), len(re.findall(r"Inline\.InlineeTarget \(", part[1]))
    return f"{new} new and {old} old bodies called"


for build, root in builds.items():
    for test in ("profiler/rejit/rejit/rejit", "profiler/assembly/ALCTest/ALCTest"):
        script = tests / (test + (".cmd" if WINDOWS else ".sh"))
        if not script.exists():
            print("MISSING", script)
            missing += 1
            continue
        short = test.split("/")[-1]
        for mode, settings in MODES.items():
            found = collections.Counter()
            for i in range(a.times if mode != "jit" else 3):
                # As the script of the repo: this test only runs without tiered compilation
                env = {**clean, "CORE_ROOT": str(root), "DOTNET_TieredCompilation": "0", **settings}
                try:
                    done = subprocess.run(["cmd", "/d", "/c", str(script)] if WINDOWS else ["bash", str(script)], env=env, cwd=script.parent, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=300)
                    text, code = done.stdout, done.returncode
                except subprocess.TimeoutExpired as e:
                    text, code = str(e.stdout), "timeout"
                state = "pass" if code in (0, 100) and "END EXECUTION - PASSED" in text else f"FAIL {code}"
                if short == "rejit":
                    state += ", " + "; ".join(m.strip() for m in re.findall(r"Shutdown - +((?:runtime async )?rejit count=\d+ expected (?:runtime async )?rejit count=\d+)", text)) + ", " + between(text)
                elif "Unload failed" in text:
                    state += ", unload failed"
                if "SKIPPING EXECUTION" in text:
                    state = "SKIPPED"
                found[state] += 1
                if state.startswith("FAIL") and found[state] <= 3:
                    (out / f"{build}-{short}-{mode.replace(', ', '-').replace(' ', '-')}-{i}.txt").write_text(text, encoding="utf-8")
            for state, count in found.most_common():
                print(f"{build} {short} {mode}: {count} x {state}", flush=True)
print("RESULT:", f"{missing} tests are missing" if missing else "all runs are done")
sys.exit(missing > 0)
