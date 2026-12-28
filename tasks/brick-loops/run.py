"""run.py REPO RESULTS: compiles brickloops.cpp with the cl of the machine and the flags of a Release build of coreclr, runs it three times"""
import glob, os, pathlib, platform, shutil, subprocess, sys, winreg

results, here = pathlib.Path(sys.argv[2]).resolve(), pathlib.Path(__file__).resolve().parent
out, work = results / "after", pathlib.Path(r"C:\loops")
out.mkdir(parents=True, exist_ok=True)
work.mkdir()
shutil.copy2(here / "brickloops.cpp", work)
arm = platform.machine().lower() == "arm64"
vcvars = next(iter(glob.glob(rf"C:\Program Files*\Microsoft Visual Studio\*\*\VC\Auxiliary\Build\{'vcvarsarm64' if arm else 'vcvars64'}.bat")))
with winreg.OpenKey(winreg.HKEY_LOCAL_MACHINE, r"HARDWARE\DESCRIPTION\System\CentralProcessor\0") as key:
    processor = winreg.QueryValueEx(key, "ProcessorNameString")[0].strip()
(work / "go.cmd").write_text(f'@call "{vcvars}" >nul\n@cd /d {work}\n@cl /Bv 2>&1\ncl /nologo /EHsc /std:c++17 /Ox /Oi /Oy- /sdl /Gy /guard:cf /FAs brickloops.cpp || exit /b 1\n' + "brickloops.exe\n" * 3)
r = subprocess.run(["cmd", "/d", "/c", str(work / "go.cmd")], stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=1200)
text = f"{platform.platform()} {platform.machine()}, {processor}, {os.cpu_count()} CPUs\n{vcvars}\n{r.stdout}"
print(text, flush=True)
(out / "output.txt").write_text(text, encoding="utf-8")
good = r.returncode == 0 and (work / "brickloops.asm").exists() and r.stdout.count("clear bricks of freed regions") == 3
if (work / "brickloops.asm").exists():
    shutil.copy2(work / "brickloops.asm", out)
result = "RESULT: ran three times" if good else f"RESULT: failed with {r.returncode}"
(out / "summary.md").write_text(f"```\n{text[-5000:]}\n```\n{result}\n", encoding="utf-8")
(results / "after.txt").write_text(result)
print(result)
sys.exit(not good)
