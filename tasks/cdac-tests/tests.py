"""The tests of the managed data contract reader, without and with the change: the unit tests, then the tests with dumps of a new Checked runtime.
Same commands as the official pipeline runtime-diagnostics.yml"""
import pathlib, shutil, subprocess, sys, time
import xml.etree.ElementTree as xml

repo, results = map(pathlib.Path, sys.argv[1:3])
change = pathlib.Path(__file__).resolve().parent / "change/0001-filter-slots.patch"
DUMPS = ["/p:SkipDumpVersions=net10.0", "/p:UseCdacDumpCollectProvider=true"]
STEPS = {"unit": ["-s", "tools.cdactests", "-c", "Release", "-test", "/p:TestArchitectures=x64"],
         "dump-build": ["-s", "clr+libs+tools.cdac+tools.cdacdumptests", "-c", "Release", "-rc", "checked", "-lc", "Release", *DUMPS],
         # The build doesn't generate the dumps, see tests/DumpTests/README.md
         "generate": ["msbuild", "src/native/managed/cdac/tests/DumpTests/Microsoft.Diagnostics.DataContractReader.DumpTests.csproj", "/t:GenerateAllDumps", "/p:DumpVersions=local", "/p:Configuration=Release",
                      "/p:TestHostConfiguration=Release", "/p:RuntimeConfiguration=Checked", "/p:LibrariesConfiguration=Release", "/v:minimal"],
         # -test doesn't run them either
         "dump": ["test", "src/native/managed/cdac/tests/DumpTests/Microsoft.Diagnostics.DataContractReader.DumpTests.csproj", "-c", "Release", "-p:TargetArchitecture=x64", "-p:RuntimeConfiguration=Checked",
                  "-p:LibrariesConfiguration=Release", "-p:SkipDumpVersions=net10.0", "-p:UseCdacDumpCollectProvider=true", "--logger", "trx", "--results-directory", "artifacts/TestResults"]}
if "--dumps" in sys.argv:
    del STEPS["unit"]
found, problems = {}, []


def read(phase, step):
    """One line for each project, and the result of each test"""
    tests = {}
    for file in sorted((repo / "artifacts/TestResults").glob("**/*.trx")):
        space = "{http://microsoft.com/schemas/VisualStudio/TeamTest/2010}"
        for test in xml.parse(file).getroot().iter(space + "UnitTestResult"):
            tests[test.get("testName")] = test.get("outcome")
            if test.get("outcome") == "Failed":
                print("  FAILED", test.get("testName"), (test.findtext(f".//{space}Message") or "")[:300].replace("\n", " / "), flush=True)
        kept = results / phase / step
        kept.mkdir(parents=True, exist_ok=True)
        shutil.copy2(file, kept / file.name)
        print(phase, step, {o: list(tests.values()).count(o) for o in set(tests.values())}, flush=True)
    for file in sorted((repo / "artifacts").glob("TestResults/**/*.xml")) + sorted((repo / "artifacts/bin").glob("**/testResults.xml")):
        try:
            assemblies = xml.parse(file).getroot().iter("assembly")
        except xml.ParseError as e:
            print("unreadable:", file.name, e)
            continue
        for assembly in assemblies:
            name = pathlib.Path(assembly.get("name", file.stem)).name
            print(f"{phase} {step} | {name} | total {assembly.get('total')} passed {assembly.get('passed')} failed {assembly.get('failed')} skipped {assembly.get('skipped')} errors {assembly.get('errors')}", flush=True)
            for test in assembly.iter("test"):
                tests[f"{name}: {test.get('name')}"] = test.get("result")
                if test.get("result") == "Fail":
                    print("  FAILED", test.get("name"), ((test.findtext(".//message") or "")[:300]).replace("\n", " / "), flush=True)
        kept = results / phase / step
        kept.mkdir(parents=True, exist_ok=True)
        shutil.copy2(file, kept / f"{len(list(kept.iterdir()))}-{file.name}")
    return tests


for phase in ("before", "after"):
    if phase == "after":
        subprocess.run(["git", "apply", str(change)], cwd=repo, check=True)
        print(subprocess.run(["git", "status", "--short"], cwd=repo, capture_output=True, text=True).stdout)
    for step, command in STEPS.items():
        for old in [repo / "artifacts/TestResults", *((repo / "artifacts/dumps",) if step == "dump-build" else ())]:
            shutil.rmtree(old, ignore_errors=True)
        for old in (repo / "artifacts/bin").glob("**/testResults.xml"):
            old.unlink()
        started = time.time()
        print("==", phase, step, *command, flush=True)
        code = subprocess.run([".dotnet/dotnet", *command] if step in ("generate", "dump") else ["./build.sh", *command, "-arch", "x64"], cwd=repo).returncode
        print(f"{phase} {step}: exit code {code}, {(time.time() - started) / 60:.0f} minutes, {shutil.disk_usage(repo).free / 2**30:.0f} GB free", flush=True)
        if step == "dump-build" and code:
            problems.append(f"{phase}: the dump tests can't be built")
            break
        if step == "generate":
            dumps = list((repo / "artifacts/dumps").rglob("*.dmp"))
            print("dumps:", len(dumps), *sorted(d.stem for d in dumps), flush=True)
            if code:
                problems.append(f"{phase}: not all dumps could be generated, {len(dumps)} are here")
            if not dumps:
                break
        if step in ("dump-build", "generate"):
            continue
        found[phase, step] = read(phase, step)
        if not found[phase, step]:
            problems.append(f"{phase}: no results of the {step} tests")
for step in ("unit", "dump") if "unit" in STEPS else ("dump",):
    old, new = found.get(("before", step), {}), found.get(("after", step), {})
    different = [f"{n}: {old.get(n)} before, {new.get(n)} after" for n in sorted(old.keys() | new.keys()) if old.get(n) != new.get(n)]
    print(f"{step}: {len(old)} tests before, {len(new)} after, {len(different)} different", *different[:100], sep="\n")
    if old and new and different:
        problems.append(f"{step}: {len(different)} tests differ")
text = "RESULT: no difference" if not problems else "RESULT: " + "; ".join(problems)
print(text)
(results / "after.txt").write_text(text)
