"""Does the machine code of the vector operations read an operand in memory more than once? Disassembles coreclr.dll of the build and of the version before the
change in old/, and looks in every function of an InterpVectorOp for two reads of the same bytes while the register with the address has the same value"""
import argparse, bisect, collections, ctypes, gzip, os, pathlib, re, shutil, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
here, repo = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
lines, bad = [], []


def say(text):
    print(text, flush=True)
    lines.append("- " + text)


SIZES = {"byte": 1, "word": 2, "dword": 4, "qword": 8, "mmword": 8, "xmmword": 16, "ymmword": 32, "oword": 16}
REGISTERS = {r: n for n in ("ax", "bx", "cx", "dx", "si", "di", "bp", "sp") for r in (f"r{n}", f"e{n}", n, n[0] + "l", n + "l")}
REGISTERS.update({f"r{i}{s}": f"r{i}" for i in range(8, 16) for s in ("", "d", "w", "b")})
WRITES = ("mov", "movups", "movaps", "movdqu", "movdqa", "movss", "movsd", "movq", "movd", "movhps", "movlps", "movhpd", "movlpd", "movupd", "movapd", "movntps")


def reads(code):
    """The pairs of instructions that read the same bytes"""
    seen, found = {}, []
    for text in code:
        m = re.match(r"\s+[0-9A-F]+: (?:lock |rep )?(\w+)\s*(.*)", text)
        if not m:
            continue
        op, operands = m[1], m[2]
        if op in ("jmp", "ret", "int", "call"):  # after it another path begins; a called function reads for itself
            seen = {}
            continue
        first = operands.split(",")[0].strip()
        for k in re.finditer(r"(\w+) ptr \[([^\]]+)\]", operands):
            store = first.startswith(k[0]) and op.lstrip("v") in WRITES
            if store or op in ("lea", "nop") or op.startswith("prefetch") or "@" in k[2] or k[1] not in SIZES or re.search(r"\b(rsp|rbp|gs|rip)\b|\?", k[2]):
                continue
            offset, base = 0, k[2]
            if t := re.search(r"([+-])([0-9A-F]+)h?$", base):
                if not re.match(r"[+-]r", t[0]):
                    offset, base = int(t[2], 16) * (-1 if t[1] == "-" else 1), base[:t.start()]
            for other_base, other_offset, size, before in seen.values():
                if other_base == base and other_offset < offset + SIZES[k[1]] and offset < other_offset + size:
                    found.append((before, text.strip()))
            seen[base, offset, SIZES[k[1]]] = base, offset, SIZES[k[1]], text.strip()
        if op not in ("cmp", "test", "comiss", "comisd", "ucomiss", "ucomisd", "push") and first.lower() in REGISTERS or op == "xchg":
            changed = {REGISTERS.get(x.strip()) for x in (operands.split(",") if op == "xchg" else [first])}
            seen = {k: v for k, v in seen.items() if not any(REGISTERS.get(r) in changed for r in re.findall(r"r\w+", v[0]))}
    return found


vswhere = r"C:\Program Files (x86)\Microsoft Visual Studio\Installer\vswhere.exe"
studio = subprocess.run([vswhere, "-latest", "-products", "*", "-property", "installationPath"], capture_output=True, text=True).stdout.strip()
dumpbin = sorted(pathlib.Path(studio).glob("VC/Tools/MSVC/*/bin/Hostx64/x64/dumpbin.exe"))[-1]
objects = repo / "artifacts/obj/coreclr/windows.x64.Release"
made, results = objects / "dlls/mscoree/coreclr", {}


def symbols(folder):
    """(address, size, name) of the functions from the private symbols, dumpbin only knows the public ones"""
    help_, base = ctypes.WinDLL("dbghelp"), 0x180000000
    U64, P = ctypes.c_uint64, ctypes.c_void_p

    class Info(ctypes.Structure):
        _fields_ = [("SizeOfStruct", ctypes.c_uint32), ("TypeIndex", ctypes.c_uint32), ("Reserved", U64 * 2), ("Index", ctypes.c_uint32), ("Size", ctypes.c_uint32), ("ModBase", U64), ("Flags", ctypes.c_uint32), ("Value", U64),
                    ("Address", U64), ("Register", ctypes.c_uint32), ("Scope", ctypes.c_uint32), ("Tag", ctypes.c_uint32), ("NameLen", ctypes.c_uint32), ("MaxNameLen", ctypes.c_uint32), ("Name", ctypes.c_char * 1)]

    found, process = [], P(0x1234)
    Callback = ctypes.WINFUNCTYPE(ctypes.c_int, ctypes.POINTER(Info), ctypes.c_uint32, P)

    def each(info, size, _):
        if info.contents.Tag == 5:  # a function
            found.append((info.contents.Address, info.contents.Size, ctypes.string_at(ctypes.addressof(info.contents) + Info.Name.offset, info.contents.NameLen).decode(errors="replace")))
        return 1

    help_.SymSetOptions(0x2 | 0x10)
    help_.SymInitialize.argtypes = [P, ctypes.c_char_p, ctypes.c_int]
    help_.SymLoadModuleEx.argtypes = [P, P, ctypes.c_char_p, ctypes.c_char_p, U64, ctypes.c_uint32, P, ctypes.c_uint32]
    help_.SymLoadModuleEx.restype = U64
    help_.SymEnumSymbols.argtypes = [P, U64, ctypes.c_char_p, Callback, P]
    if not help_.SymInitialize(process, str(folder).encode(), 0) or not (at := help_.SymLoadModuleEx(process, None, str(folder / "coreclr.dll").encode(), None, base, 0, None, 0)):
        sys.exit("RESULT: failed, no symbols")
    help_.SymEnumSymbols(process, at, b"*", Callback(each), None)
    help_.SymCleanup(process)
    return sorted(set(found))


def look(name):
    folder = pathlib.Path("C:/d") / name
    folder.mkdir(parents=True)
    for f in ("coreclr.dll", "coreclr.pdb"):
        shutil.copy2(made / f, folder / f)
    functions, every = collections.defaultdict(list), symbols(folder)
    vector = [(at, size, n) for at, size, n in every if re.search(r"Execute(AnySize|Large|Wide)<|VectorOperation<|InterpVectorOp", n)]
    say(f"{name}: {len(every)} functions with symbols, {len(vector)} of vector operations at {len({v[0] for v in vector})} addresses, for example {[v[2][:90] for v in vector[:3]]}")
    starts = [v[0] for v in vector]
    q = subprocess.Popen([str(dumpbin), "/nologo", "/disasm:nobytes", "coreclr.dll"], cwd=folder, stdout=subprocess.PIPE, text=True, errors="replace")
    for l in q.stdout:
        if m := re.match(r"  ([0-9A-F]{16}): ", l):
            address = int(m[1], 16)
            at = bisect.bisect_right(starts, address) - 1
            if at >= 0 and address < vector[at][0] + vector[at][1]:
                functions[vector[at][2]].append(l.rstrip())
    q.wait()
    twice = {f: r for f, code in functions.items() if (r := reads(code))}
    results[name] = twice
    with gzip.open(out / f"{name}.asm.gz", "wt", encoding="utf-8") as z:
        for f, code in functions.items():
            z.write(f + ":\n" + "\n".join(code) + "\n")
    (out / f"{name}-twice.txt").write_text("\n".join(f"{f}\n" + "\n".join(f"    {x}   |   {y}" for x, y in r) for f, r in twice.items()), encoding="utf-8")
    say(f"{name}: {len(functions)} functions with vector operations, {sum(map(len, functions.values()))} instructions; {len(twice)} functions read the same bytes twice")
    for f, r in list(twice.items())[:25]:
        print(f"  {f[:230]}")
        for x, y in r[:3]:
            print(f"      {x}   |   {y}")
    return len(functions)


root = pathlib.Path(a.core_root).resolve()
if not (root / "clrjit_universal_interp_x64.dll").exists():
    shutil.copy2(repo / "artifacts/bin/coreclr/windows.x64.Release/clrjit_universal_interp_x64.dll", root)
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
clean.update(CORE_ROOT=str(root), DOTNET_DbgEnableMiniDump="0")
csc = next((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
(out / "refs.rsp").write_text("\n".join(f'-r:"{f}"' for f in root.glob("System*.dll") if ".Native" not in f.name))
subprocess.run([str(repo / ".dotnet/dotnet.exe"), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-unsafe+", "-warn:0", "-langversion:preview", f"-out:{out / 'ul.dll'}", f"@{out / 'refs.rsp'}", str(here.parent / "r47-quick/ul.cs")], check=True, env=clean)
for at_once in (1, 4):
    running = [subprocess.Popen([str(root / "corerun.exe"), str(out / "ul.dll"), "20"], env={**clean, "DOTNET_InterpMode": "1", "DOTNET_InterpTieredCompilation": "1", "DOTNET_InterpTieringThreshold": "1", "DOTNET_JitStdOutFile": str(out / f"ul{at_once}{k}.txt"), "DOTNET_JitDisasmSummary": "1"},
                                stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True) for k in range(at_once)]
    for q in running:
        text = q.communicate(timeout=1800)[0]
        say(f"ul.dll 20 in the background with threshold 1, {at_once} at once: exit code {q.returncode}, {' | '.join(text.splitlines()[-2:])[:300]}")
        if "never released 0" not in text:
            bad.append("an assembly is never released")

count = look("new")
patch, script = next((here / "old").glob("*.patch")), repo / "artifacts/runtime.cmd"
script.write_text(f'@call "{repo}\\eng\\native\\init-vs-env.cmd" x64\nninja -C "{objects}" dlls/mscoree/coreclr/coreclr.dll\n')
subprocess.run(["git", "apply", str(patch)], cwd=repo, check=True)
r = subprocess.run(["cmd", "/d", "/c", str(script)], cwd=repo, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
print(r.stdout[-1500:], flush=True)
if r.returncode:
    bad.append("the old version was not built")
else:
    look("before")
    if not results["before"]:
        bad.append("nothing found in the old version, so this says nothing")
if count < 100:
    bad.append(f"only {count} functions")
if results["new"]:
    bad.append(f"{len(results['new'])} functions read twice")
result = f"RESULT: {'all right' if not bad else f'NOT all right: {bad}'}"
(out / "summary.md").write_text("\n".join([*lines, "", result]) + "\n", encoding="utf-8")
print(result)
sys.exit(bool(bad))
