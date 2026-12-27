# Forms of the interpreter on another x64 processor

Question: is one function per instruction faster than the loop on this processor too, with clang 23 and with `-momit-leaf-frame-pointer`?
Source: commit b6df6d503e3, Linux x64, Release, FEATURE_INTERPRETER=1.

| Form | interpexec.cpp | Optimizer | Compiler of interpexec.cpp |
|---|---|---|---|
| L20 | loop (the default on x64) | no combined instructions | clang 20 |
| L23 | loop | no combined instructions | clang 23 |
| func23 | `-DINTERP_USE_HANDLER_FUNCTIONS=1` | combined instructions | clang 23 |
| V23 | the same + `patches/clang23-fix.patch` | combined instructions | clang 23 |
| V23o | the same + the patch + `-momit-leaf-frame-pointer` | combined instructions | clang 23 |

All other files are the same and come from clang 20 (20.1.2 of Ubuntu 24.04). clang 23: apt.llvm.org, `llvm-toolchain-noble-23`, package clang-23 (here 23.1.8).

1. `git checkout b6df6d503e3; CXXFLAGS=-DINTERP_USE_HANDLER_FUNCTIONS=1 ./build.sh -subset clr+libs -rc Release -lc Release -clang20 -clrinterpreter -cmakeargs -DFEATURE_INTERPRETER=1`
2. CORE_ROOT: the libraries (testhost's shared folder), corerun, System.Private.CoreLib.dll and the native files of artifacts/bin/coreclr/linux.x64.Release.
3. `./forms.sh REPO artifacts/obj/coreclr/linux.x64.Release CORE_ROOT OUT` compiles only interpexec.cpp five times and links; it prints 0 handler functions for L20 and L23, about 1,323 for the others.
4. `lscpu` (is it an AMD?), then `ONLY17=1 OUT/run.sh OUT RESULTS 6`: 17 benchmarks, 6 rounds, cores - 1 jobs, 6 to 10 minutes on 4 cores.

Result: `RESULTS/table.txt` (minimum over the rounds, geometric mean relative to L20) and the raw times. "different checksums" has to be empty.
