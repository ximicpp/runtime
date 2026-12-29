"""Does the machine code of the vector operations read an operand in memory more than once? Disassembles coreclr.dll of the build and of the version before the
change in old/, and looks in every function of an InterpVectorOp for two reads of the same bytes while the register with the address has the same value"""
import argparse, collections, gzip, os, pathlib, re, shutil, subprocess, sys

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
            if store or op == "lea" or op.startswith("prefetch") or k[1] not in SIZES or re.search(r"\b(rsp|rbp|gs|rip)\b|\?", k[2]):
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


def look(name):
    folder = pathlib.Path("C:/d") / name
    folder.mkdir(parents=True)
    for f in ("coreclr.dll", "coreclr.pdb"):
        shutil.copy2(made / f, folder / f)
    functions, current = collections.defaultdict(list), ""
    q = subprocess.Popen([str(dumpbin), "/nologo", "/disasm:nobytes", "coreclr.dll"], cwd=folder, stdout=subprocess.PIPE, text=True, errors="replace")
    for l in q.stdout:
        if l[:1] not in (" ", "\n", "") and l.rstrip().endswith(":"):
            current = l.strip()[:-1]
        elif "InterpVectorOp@@" in current:
            functions[current].append(l.rstrip())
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
