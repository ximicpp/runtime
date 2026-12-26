# dotnet/runtime 139877: attack programs

Question: does the change hold in shapes that its own test doesn't cover?
Nothing here has been run yet, only compiled. If a program fails on `new` in every mode, suspect the program first.

## Builds, all from main 923a5eb6078
- `main`: no patch
- `only877`: `pr139877.patch`
- `new`: `pr139877.patch` and `fix6.patch` (number 6; without it an interpreted filter loses its own references, so the interpreter modes can't pass)

Linux x64 first, Release and Checked. Windows x64 and Arm64 are the platforms where the PR has no random programs yet. The changed files are in the runtime (`clr.runtime`); a directory with corerun, the runtime libraries, System.Private.CoreLib.dll and the managed framework is enough.

## Run, in an empty directory
`python3 run.py -j 4 main=<dir> only877=<dir> new=<dir>`
Append `:checked` to the directory of a Checked build; that adds GCStress C, which is slow. If time is short, run GCStress C on `new` only.

## Programs
- `Adv877.dll <group> <rounds>`, source next to it:
  - `kinds`: refs into arrays, span, struct with references, large struct, pinned and stackalloc memory across the filter
  - `tower`: the pattern inside the filter again, 11 levels, below a catch, a finally, after dead handlers, with null references and rethrow
  - `generic`: a generic context that only the filter needs
  - `alive`: collectible assembly and dynamic method that only the running code keeps alive
  - `threads`: the GC comes from another thread while the filter or the handler waits
  - `machines`: async methods and an iterator
  - `finally`: the pattern in a finally that runs normally and in one that runs because of an exception
- `Adv877Ra.dll machines`: the same source compiled with `runtime-async=on` (the run is named `runtime-async`)
- `F21` to `F28`: random methods in which handlers often throw below a filter that collects. All modes and builds must print the same numbers.
- `CollectInFilter`: the test of the PR
- mode `mixed`: every second method is interpreted, the others are compiled

## Expected
`main` fails in many of them, on a Checked build often with `!m_crawl.IsFilterFunclet()`. `only877` passes in all modes without the interpreter. `new` passes everywhere.
Please send back the printed lines and `out/` of every failure on `only877` and `new`. If `main` passes a program in all modes, that program proves nothing; its name is useful too.
