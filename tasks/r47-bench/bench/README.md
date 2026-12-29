# dotnet/performance on Windows x64 (also works on Linux x64)

    python bench.py C:\r "main=C:\main" "new=C:\new;InterpTieredCompilation=1" "nocfg=C:\new;InterpTieredCompilation=1;CFG=off" --set calls-int,calls-float

Two files: `bench.py`, `cases.tsv`. Sources only, nothing of a game, no names. Needs git, Python 3.8 or newer, the .NET SDK in `C:\r\.dotnet` and the internet (github.com, dnceng's NuGet feeds).

- A folder needs `coreclr.dll`, `clrjit*.dll`, `clrinterpreter.dll`, `corerun.exe` and the precompiled `System.Private.CoreLib.dll` (about 15 MB) of ONE build:
  `artifacts\bin\coreclr\windows.x64.Release` or Core_Root. The rest of the framework is the official nightly package 12.0.0-alpha.1.26626.113, the same as in our Linux and Mac numbers.
- For numbers against main: main 3c7de488e, built the same way, with the interpreter (`clrinterpreter.dll` must be there).
- `CFG=off`, `CET=off` need an administrator. Each run has its own copy of corerun, so all states are timed side by side. The script prints the real state inside each process and takes the change back at the end.
- `InterpTieredCompilation=1` is needed for the optimizer, the script says at the end in how many measurements it compiled something.
- Sets (`cases.tsv`): calls-int, calls-int-stack, calls-float, calls-vector, calls-struct (34 benchmarks together, the default), quick (the 240 of `../quick/`).
- Time: about 1 minute to get and build dotnet/performance, 1 minute to generate the program, then benchmarks x runs x rounds x 2.2 s / 2 cores: 34 x 4 x 3 = 7.5 minutes.
- Send back the folder `bench-out` (table.txt, table.csv, result.jsonl, the logs).

**The old bench.py did not build** (NETSDK1005 and "file is being used by another process"): the same two errors came on Linux with the same command. `dotnet build -f net12.0` built two of the projects twice at the same time. One project after the other and without `-f` works.

Checked on Linux x64, 12-29 08:29Z: 34 benchmarks x 3 runs x 2 rounds, 204 measurements, no failure, table in `linux-check.txt`. The Windows parts (starting on one core, CFG and CET, stopping BenchmarkDotNet) have never run on Windows.
