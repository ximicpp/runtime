"""Compiles JIT/Methodical/int64/unsigned/implicit_promotion on its own, and runs it as compiled code and with the interpreter modes
that interpret it. Without the fix, the interpreted runs must fail, and only in the new cases. JIT/interpreter must pass on both builds."""
import argparse, os, pathlib, re, subprocess, sys, tempfile, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests", "sdk", "ilasm"):
    p.add_argument(f"--{name}")
a = p.parse_args()
WINDOWS = os.name == "nt"
repo, core_root, tests, out = pathlib.Path(a.repo), pathlib.Path(a.core_root), pathlib.Path(a.tests), pathlib.Path(a.out).resolve() / a.phase
corerun = core_root / ("corerun.exe" if WINDOWS else "corerun")
sdk = pathlib.Path(a.sdk or repo / ".dotnet")
ilasm = a.ilasm or next((f for f in (repo / "artifacts/bin/coreclr").rglob("ilasm.exe" if WINDOWS else "ilasm") if f.is_file()), None)
if not ilasm:
    sys.exit("RESULT: ilasm is not in the output of the build")
work = out / "work"
work.mkdir(parents=True)
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
NEW_CASES = ["stind_I_i32", "stobj_I_i32", "stloc_in_filter_I_i32"]

# The test with a small replacement for xunit, which reports every wrong value and goes on
(work / "program.cs").write_text('''
using System; using System.Runtime.CompilerServices;
namespace Xunit
{
    public class FactAttribute : Attribute { }
    public static class Assert
    {
        public static int Count, Bad;
        public static void Equal<T>(T expected, T actual, [CallerArgumentExpression("actual")] string text = "")
        {
            Count++;
            if (!expected.Equals(actual)) { Bad++; Console.WriteLine($"WRONG {text}: {actual}, expected {expected}"); }
        }
        public static void Throws<T>(Func<object> code, [CallerArgumentExpression("code")] string text = "") where T : Exception => Throws<T>(() => { code(); }, text);
        public static void Throws<T>(Action code, [CallerArgumentExpression("code")] string text = "") where T : Exception
        {
            Count++;
            try { code(); } catch (T) { return; }
            Bad++;
            Console.WriteLine($"WRONG {text}: no {typeof(T).Name}");
        }
    }
}
static class Program
{
    static int Main()
    {
        JitTest_implicit_promotion.Test.TestUpcastBehavior();
        Console.WriteLine($"cases {Xunit.Assert.Count}, wrong {Xunit.Assert.Bad}");
        return Xunit.Assert.Bad == 0 && Xunit.Assert.Count > 0 ? 100 : 1;
    }
}
''', encoding="utf-8")
source = repo / "src/tests/JIT/Methodical/int64/unsigned"
library = work / "implicit_promotion_il.dll"
subprocess.run([str(ilasm), "-quiet", "-nologo", "-dll", f"-output={library}", str(source / "implicit_promotion_il.il")], check=True)
csc = sorted((sdk / "sdk").glob("*/Roslyn/bincore/csc.dll"))[-1]
names = ["System.Private.CoreLib", "System.Runtime", "System.Console", "mscorlib", "netstandard"]
subprocess.run([str(sdk / ("dotnet.exe" if WINDOWS else "dotnet")), str(csc), "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-langversion:preview", "-nowarn:CS1701,CS1702",
                *(f"-r:{core_root / n}.dll" for n in names), f"-r:{library}", f"-out:{work / 'program.dll'}", str(work / "program.cs"), str(source / "implicit_promotion.cs")], env=clean, check=True)

base = {**clean, "CORE_ROOT": str(core_root), "CORE_LIBRARIES": str(core_root), "DOTNET_DbgEnableMiniDump": "0", "DOTNET_TieredCompilation": "0"}
ALL = {"DOTNET_Interpreter": "TestUpcastBehavior implicit_promotion.Operator:*"}
RUNS = {"compiled": (work / "program.dll", {}, False), **{f"interpreted, InterpMode={m}": (work / "program.dll", {**ALL, "DOTNET_InterpMode": str(m)}, True) for m in (1, 2, 3)}}
interpreter = next((f for f in tests.rglob("Interpreter.dll") if "Core_Root" not in f.parts and f.with_name("InterpreterTester.dll").exists()), None)
if interpreter:
    RUNS.update({"JIT/interpreter, compiled": (interpreter, {}, False),
                 **{f"JIT/interpreter, InterpMode={m}": (interpreter, {"DOTNET_Interpreter": "RunInterpreterTests", "DOTNET_InterpMode": str(m)}, False) for m in range(4)}})


def run(item):
    name, (dll, env, affected) = item
    log = out / (re.sub(r"\W+", "-", name) + ".log")
    start = time.time()
    with open(log, "wb") as f:
        process = subprocess.Popen([str(corerun), str(dll)], cwd=tempfile.mkdtemp(dir=work), env={**base, **env}, stdout=f, stderr=subprocess.STDOUT)
        try:
            code = process.wait(300)
        except subprocess.TimeoutExpired:
            if WINDOWS:
                subprocess.run(["taskkill", "/T", "/F", "/PID", str(process.pid)], capture_output=True)
            process.kill()
            process.wait()
            code = "timeout"
    text = log.read_text(errors="replace")
    asserts = [l.strip() for l in text.splitlines() if re.search(r"Assert failure|ASSERT FAILED|CONTRACT VIOLATION", l)]
    wrong = re.findall(r"^WRONG (.*?):", text, re.M)
    if affected and a.phase == "before":
        ok = code == 1 and wrong and all(any(c in w for c in NEW_CASES) for w in wrong)
    else:
        ok = code == 100
    ok = bool(ok) and not asserts
    note = "; ".join(wrong + asserts[:1])[:300]
    shown = f"0x{code & 0xFFFFFFFF:08X}" if WINDOWS and isinstance(code, int) and code not in (1, 100) else str(code)
    print("ok  " if ok else "FAIL", name, shown, note, flush=True)
    return name, ok, shown, note, round(time.time() - start, 1)


with ThreadPoolExecutor(3) as pool:
    rows = list(pool.map(run, RUNS.items()))
bad = [r[0] for r in rows if not r[1]]
if not interpreter:
    bad.append("JIT/interpreter is not built")
if bad:
    result = "RESULT: NOT as expected: " + "; ".join(bad)
elif a.phase == "before":
    result = f"RESULT: the problem is reproduced, all {len(rows)} checks as expected"
else:
    result = f"RESULT: all {len(rows)} checks pass"
table = "\n".join("| " + " | ".join(map(str, r)) + " |" for r in rows)
(out / "summary.md").write_text(f"| run | as expected | exit code | wrong cases | seconds |\n|---|---|---|---|---|\n{table}\n\n{result}\n", encoding="utf-8")
print(result)
sys.exit(bool(bad))
