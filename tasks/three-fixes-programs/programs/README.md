# Extra test programs for three interpreter / exception handling fixes

They check dotnet/runtime#139854, dotnet/runtime#139877 and the fix of dotnet/runtime#137662. Sources only; `run.py` compiles them with the C# compiler of the repo's SDK. They are not part of a pull request.

| file | what |
|---|---|
| `HandlerForms.cs` | 24 forms of a handler that throws while a later handler of the same try contains a try (#139854) |
| `HandlerSiblings.cs` | two catch clauses of the same try, the first one throws (#139854) |
| `HandlerThrows.cs` | a handler throws and a filter of the same method runs a GC (#139877) |
| `FilterAttacks.cs`, `FilterGC.cs`, `FilterThis.cs`, `FilterReview.cs` | interpreted filters that hold references while a GC moves everything (#137662) |
| `random_filters.py` | generator, seeds 1 to 120 |
| `random_handlers.py` | generator, seeds 401 to 460 |
| `random_exceptions.py` | generator, seeds 1 to 40 and, with `SF=0`, 1 to 20 (#139854, #137662) |
| `random_gc_filters.py` | generator, seeds 21 to 28 (#139877) |
| `GcCount.cs` | startup hook that prints the number of collections, the proof that GC stress was active |

## Run
Two Checked builds with the interpreter: `main`, and `all` = main with the three fixes. Python 3.8 or newer, nothing else.
```
python run.py -j 4 -b 30 -o out --repo <dotnet/runtime clone> main=<Core_Root> all=<Core_Root>
```
`--repo` is only used for its `.dotnet` SDK; `--dotnet <dotnet> --csc <csc.dll>` works too. `-b` is the time limit in minutes, the most telling settings run first. Without x64 or Arm64 interpreter (x86) use `-g fixed` and look only at the `jit` rows.

## Expected
- `wrong with the fixes` is 0 in every row, exit code 0, last line "no failure with the fixes".
- `wrong on main` is high in the `i1` and `i3` rows. If it is 0 there, the interpreter wasn't active and the run proves nothing.
- `fewest collections` is far higher in the `-s3`, `-s4` and `-sC` rows than in the plain ones.
- Settings: `jit` = compiled and optimized, `i1`, `i3` = `DOTNET_InterpMode` 1 and 3, `-hv` = HeapVerify, `-s3`, `-s4`, `-sC` = GCStress. GC stress 4, and C with InterpMode 3, stop only in machine code and say nothing about interpreted code, so they aren't used there.
- A failure: keep `out/<program>.<build>.<setting>.txt`.
