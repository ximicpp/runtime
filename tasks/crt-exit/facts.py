"""facts.py REPO RESULTS: what does exit() end in the static C runtime, Debug and Release? Facts about exit.cpp of the SDK (which lines a build
contains, which functions they name) and the calls in two small programs that are linked with the static runtimes. Prints no source text"""
import collections, pathlib, re, subprocess, sys

results = pathlib.Path(sys.argv[2])
out = results / "after"
out.mkdir(parents=True, exist_ok=True)
work = pathlib.Path(r"C:\crtexit")
work.mkdir()
text = []


def say(line):
    print(line, flush=True)
    text.append(line)


FORMS = {"static Release": {}, "static Debug": {"_DEBUG"}, "DLL Release": {"CRTDLL", "_CRTDLL", "_DLL"}, "DLL Debug": {"_DEBUG", "CRTDLL", "_CRTDLL", "_DLL"}}
NAMES = ("__scrt_uninitialize_crt", "__acrt_uninitialize", "__acrt_uninitialize_critical", "__vcrt_uninitialize", "_execute_onexit_table", "_initterm", "_crt_exit_full_cleanup", "_crt_exit_quick_cleanup",
         "_crt_exit_no_cleanup", "_crt_exit_terminate_process", "_crt_exit_return_to_caller", "exit_or_terminate_process", "ExitProcess", "TerminateProcess", "is_managed_app", "common_exit")


def active(lines, defined):
    """The numbers of the lines that a build with these macros contains, and the conditions that depend on something else"""
    stack, lines_in, unknown = [], set(), set()
    for number, line in enumerate(lines, 1):
        m = re.match(r"\s*#\s*(ifdef|ifndef|if|elif|else|endif)\b(.*)", line)
        if m:
            kind, rest = m[1], re.sub(r"//.*|/\*.*?\*/", "", m[2]).strip()
            if kind == "ifdef":
                kind, rest = "if", f"defined {rest}"
            elif kind == "ifndef":
                kind, rest = "if", f"!defined {rest}"
            if kind in ("if", "elif"):
                e = re.sub(r"defined\s*\(?\s*(\w+)\s*\)?", lambda x: str(x[1] in defined), rest)
                e = e.replace("&&", " and ").replace("||", " or ")
                e = re.sub(r"!(?!=)", " not ", e)
                e = re.sub(r"\b(?!True\b|False\b|and\b|or\b|not\b)[A-Za-z_]\w*", lambda x: unknown.add(number) or "0", e)
                value = bool(eval(e, {"__builtins__": {}}))
            if kind == "if":
                stack.append([value, value])
            elif kind == "elif":
                stack[-1] = [value and not stack[-1][1], stack[-1][1] or value]
            elif kind == "else":
                stack[-1] = [not stack[-1][1], True]
            else:
                stack.pop()
        elif all(s[0] for s in stack):
            lines_in.add(number)
    return lines_in, unknown


source = sorted(pathlib.Path(r"C:\Program Files (x86)\Windows Kits\10\Source").glob("*/ucrt/startup/exit.cpp"))[-1]
lines = source.read_text(errors="replace").splitlines()
bare = [re.sub(r"//.*", "", l) for l in lines]
say(f"## exit.cpp of SDK {source.parts[-4]}, {len(lines)} lines")
for form, defined in FORMS.items():
    inside, unknown = active(lines, defined)
    say(f"- {form}: does the build contain line 286: {286 in inside}; line 288: {288 in inside}; conditions with other macros in lines {sorted(unknown)}")
    say(f"  - lines of this build that name: " + "; ".join(f"{n} {[i for i in sorted(inside) if re.search(rf'(?<![A-Za-z0-9_]){n}(?![A-Za-z0-9_])', bare[i - 1])]}" for n in NAMES if any(n in bare[i - 1] for i in inside)))
starts = [(i, m[1]) for i, l in enumerate(bare, 1) if (m := re.search(r"\b(exit|_exit|_cexit|_c_exit|quick_exit|_Exit|common_exit|_register_thread_local_exe_atexit_callback|exit_or_terminate_process|try_cor_exit_process|__crtExitProcess)\s*\(", l)) and not l.rstrip().endswith(";")]
say(f"- functions start at: {starts}")

tools = subprocess.run([r"C:\Program Files (x86)\Microsoft Visual Studio\Installer\vswhere.exe", "-latest", "-property", "installationPath"], capture_output=True, text=True).stdout.strip()
(work / "t.cpp").write_text("#include <string>\n#include <cstdio>\nint main(int n, char** v) { std::wstring s(n + 40, L'a'); s.append(v[0][0], L'b'); std::printf(\"%zu\\n\", s.size()); return 0; }\n")
TARGETS = ("__scrt_uninitialize_crt", "__acrt_uninitialize", "__acrt_uninitialize_locks", "__acrt_execute_uninitializers", "__vcrt_uninitialize", "__vcrt_uninitialize_locks", "__vcrt_uninitialize_ptd", "_Mtxdst", "DeleteCriticalSection", "ExitProcess")
for form, option in (("static Release", "/MT /O2"), ("static Debug", "/MTd /Od")):
    name = option.split()[0][1:]
    script = work / f"{name}.cmd"
    script.write_text(f'@call "{tools}\\VC\\Auxiliary\\Build\\vcvars64.bat" >nul\n@cd /d {work}\ncl /nologo /EHsc /Zi {option} t.cpp /Fe{name}.exe /Fd{name}c.pdb /link /DEBUG /INCREMENTAL:NO /OPT:REF /PDB:{name}.pdb\n@{name}.exe\n@dumpbin /nologo /disasm:nobytes /section:.text {name}.exe > {name}.asm\n')
    print(subprocess.run(["cmd", "/d", "/c", str(script)], capture_output=True, text=True).stdout[-600:], flush=True)
    calls, indirect, current = collections.defaultdict(set), collections.Counter(), None
    short = lambda s: re.sub(r"^__imp_", "", (re.search(r"\?\?1?\??([\w]+)", s) or re.search(r"\?(\w+)@", s) or re.search(r"([\w$]+)", s))[1])
    for line in (work / f"{name}.asm").read_text(errors="replace").splitlines():
        m = re.match(r"^(\S.*):$", line)
        if m:
            current = m[1].strip()
        elif current and (m := re.match(r"^\s+[0-9A-F]+:\s+(call|jmp)\s+(.*)$", line)):
            target = m[2].strip()
            if (i := re.search(r"\[(__imp_\w+)\]", target)):
                calls[current].add(i[1][6:])
            elif re.match(r"^[?_A-Za-z@]", target) and not re.match(r"(qword|r[a-z0-9]+$)", target):
                calls[current].add(target)
            elif m[1] == "call":
                indirect[current] += 1
    say(f"## {form} ({option}), small program: {len(calls)} functions with calls")
    find = lambda n: [f for f in calls if f == n]
    reached, work_list = {}, ["exit"]
    while work_list:
        f = work_list.pop()
        for g in calls.get(f, ()):
            if g not in reached:
                reached[g] = f
                work_list.append(g)
    say(f"- exit is in the program: {bool(find('exit'))}; functions that direct calls reach from it: {len(reached)}")
    for t in TARGETS:
        hit = [g for g in reached if re.search(rf"(^|\?){t}($|@)", g)]
        path = []
        g = hit[0] if hit else None
        while g:
            path.append(g)
            g = reached.get(g) if g != "exit" else None
        callers = sorted(f for f, c in calls.items() if any(re.search(rf"(^|\?){t}($|@)", x) for x in c))
        say(f"- {t}: reached from exit by direct calls: {bool(hit)}{'; ' + ' < '.join(path[:9]) if hit else ''}; callers in the program: {callers[:8]}")
    say(f"- functions between with calls through a pointer: {[f for f in ['exit', *reached] if indirect[f]][:14]}")
result = "RESULT: read, line 286 is in " + (", ".join(f for f, d in FORMS.items() if 286 in active(lines, d)[0]) or "no build")
print(result)
(out / "summary.md").write_text("\n".join(text) + "\n", encoding="utf-8")
(results / "after.txt").write_text(result)
