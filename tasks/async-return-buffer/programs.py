"""Compiles the programs from their sources with the compiler of the repo's SDK, only once"""
import os, pathlib, subprocess, tempfile


def build(folder, repo, core_root, programs):
    """programs: (target, its source files, other targets it refers to). A target in another folder than its source is fine"""
    folder, repo = pathlib.Path(folder), pathlib.Path(repo)
    dotnet = repo / ".dotnet" / ("dotnet.exe" if os.name == "nt" else "dotnet")
    csc = next((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
    references = [f'-r:"{f}"' for f in pathlib.Path(core_root).glob("System*.dll") if ".Native" not in f.name]
    for target, sources, others in programs:
        target = folder / target
        if target.exists():
            continue
        target.parent.mkdir(parents=True, exist_ok=True)
        response = pathlib.Path(tempfile.mkdtemp()) / "arguments.rsp"
        kind = "library" if others is None else "exe"
        response.write_text("\n".join(["-nostdlib", "-o+", "-unsafe", "-langversion:preview", "-features:runtime-async=on", "-warn:0", f"-t:{kind}", f'-out:"{target}"', *references,
                                       *(f'-r:"{folder / o}"' for o in others or ()), *(f'"{folder / s}"' for s in sources)]), encoding="utf-8")
        made = subprocess.run([str(dotnet), "exec", str(csc), "-nologo", "-noconfig", f"@{response}"], capture_output=True, text=True, errors="replace")
        if made.returncode:
            raise SystemExit(f"RESULT: {target.name} was not compiled\n{made.stdout[-3000:]}{made.stderr[-1000:]}")
        print("compiled", target.relative_to(folder), flush=True)
