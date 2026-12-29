# Why are direct calls of machine code slow on Windows x64?

Command, from a Visual Studio x64 command prompt as administrator, about 5 minutes:

    python why\why.py C:\r

`C:\r` is the tree with the kept build of 5bd6e3b5b (+ two MSVC lines): `.dotnet`, `artifacts\bin\coreclr\windows.x64.Release` (coreclr.dll, PDB, crossgen2), Core_Root.
No source tree, no build of the runtime, only sources in this folder. The two `interpcallshapes` files are unchanged copies from 5bd6e3b5b.

| Part | Question it answers |
|---|---|
| 1 | Which function of the runtime makes each call (native stack, with names from coreclr.pdb): the new functions, the call stub or the executor itself |
| 2 | Time per call with Control Flow Guard and the hardware shadow stack on and off (`Set-ProcessMitigation` for the name corerun.exe, removed at the end) |
| 3 | MSVC's machine code of the new functions and of the places in the executor that call them |
| 4 | The same calls in a small C++ program with the same compiler options, and three variants of a repair |

Send back: everything it prints and the folder `why\out`.
Checked on Linux: the script and all programs run there, the Windows functions replaced by empty ones; micro.cpp compiles with MinGW. Never run on Windows.
