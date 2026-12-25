# Interpreter bytecode from the JIT, on .NET 11.0.1

Builds v11.0.1 (Release, with the interpreter) with the patches in this directory and compares interpreted code with compiled code. For testing only.

## Where the code comes from

The new JIT target and the first version of the code generator are the work of [am11](https://github.com/am11) in the draft pull request dotnet/runtime 135775 (MIT license, like the rest of dotnet/runtime). `0001` contains that work, moved to 11.0.1, and our changes on top of it. `9001` is only ours.

| Part | Files | Lines added | Lines removed |
|---|---:|---:|---:|
| dotnet/runtime 135775, its three commits as they are on main | 56 | 2149 | 217 |
| `0001`, all together on 11.0.1 | 107 | 10885 | 340 |
| `9001`, test switch | 7 | 73 | 2 |

Files of `0001`:

**From 135775 with the same number of changed lines (41)**

`eng/Subsets.props`, `build-runtime.cmd`, `components.cmake`, `gcinfo/CMakeLists.txt`, `gcinfo/gcinfoencoder.cpp`, `inc/cordebuginfo.h`, `inc/gcinfotypes.h`, `inc/switches.h`, `inc/targetosarch.h`, `jit/CMakeLists.txt`, `jit/abi.h`, `jit/codegencommon.cpp`, `jit/codegeninterface.h`, `jit/codegenlinear.cpp`, `jit/compiler.cpp`, `jit/compiler.hpp`, `jit/emit.cpp`, `jit/emitdef.h`, `jit/emitfmts.h`, `jit/emitfmtsinterp.h`, `jit/emitinterp.h`, `jit/emitjmps.h`, `jit/error.h`, `jit/instr.cpp`, `jit/instr.h`, `jit/instrs.h`, `jit/instrsinterp.h`, `jit/interpdump.h`, `jit/jitconfigvalues.h`, `jit/lower.cpp`, `jit/lowerinterp.cpp`, `jit/regallocimpl.h`, `jit/regallocinterp.cpp`, `jit/regallocinterp.h`, `jit/register.h`, `jit/registerinterp.h`, `jit/registeropsinterp.cpp`, `jit/registeropsinterp.h`, `jit/target.h`, `jit/targetinterp.h`, `jit/unwindinterp.cpp`

**Started in 135775, changed further by us (15)**

`clrdefinitions.cmake`, `interpreter/inc/interpmethod.h`, `interpreter/inc/interpretershared.h`, `jit/codegeninterp.cpp`, `jit/codegeninterp.h`, `jit/compiler.h`, `jit/emit.h`, `jit/emitinterp.cpp`, `jit/gentree.cpp`, `jit/interpdump.cpp`, `jit/jit.h`, `jit/morph.cpp`, `jit/targetinterp.cpp`, `jit/valuenum.cpp`, `runtime.proj`

**Changed only by us (48)**

`docs/design/coreclr/jit/interpreter-optimizing-compiler.md`, `clrfeatures.cmake`, `dlls/mscoree/coreclr/CMakeLists.txt`, `inc/clrconfigvalues.h`, `interpreter/compiler.cpp`, `interpreter/compiler.h`, `interpreter/inc/intops.def`, `interpreter/interpconfigvalues.h`, `jit/fgopt.cpp`, `jit/gentree.h`, `jit/helperexpansion.cpp`, `jit/importer.cpp`, `jit/importercalls.cpp`, `jit/static/CMakeLists.txt`, `vm/CMakeLists.txt`, `vm/arm64/asmhelpers.S`, `vm/ceemain.cpp`, `vm/codeman.cpp`, `vm/codeman.h`, `vm/eetwain.cpp`, `vm/excep.cpp`, `vm/exceptmacros.h`, `vm/frames.h`, `vm/interpexec.cpp`, `vm/interpexec.h`, `vm/interpexecjops.inl`, `vm/interptiering.cpp`, `vm/interptiering.h`, `vm/jitinterface.cpp`, `vm/jitinterface.h`, `vm/method.hpp`, `vm/precode_portable.cpp`, `vm/precode_portable.hpp`, `vm/prestub.cpp`, `vm/threads.cpp`, `src/tests/Common/testenvironment.proj`, `src/tests/JIT/Directed/tailcall/tailcall.il`, `src/tests/JIT/interpreter/ExceptionsFromCalls/ExceptionsFromCalls.il`, `src/tests/JIT/interpreter/ExceptionsFromCalls/ExceptionsFromCalls.ilproj`, `src/tests/JIT/interpreter/Optimizer/ExceptionsFromCalls_Optimizer.ilproj`, `src/tests/JIT/interpreter/Optimizer/InterpreterOptimizer.cs`, `src/tests/JIT/interpreter/Optimizer/InterpreterOptimizerLib.cs`, `src/tests/JIT/interpreter/Optimizer/InterpreterOptimizerLib.csproj`, `src/tests/JIT/interpreter/Optimizer/InterpreterOptimizer_Background.csproj`, `src/tests/JIT/interpreter/Optimizer/InterpreterOptimizer_Synchronous.csproj`, `src/tests/JIT/interpreter/Optimizer/StoreInt32ToNativeInt_Optimizer.ilproj`, `src/tests/JIT/interpreter/StoreInt32ToNativeInt/StoreInt32ToNativeInt.il`, `src/tests/JIT/interpreter/StoreInt32ToNativeInt/StoreInt32ToNativeInt.ilproj`

**Taken unchanged from the main branch of dotnet/runtime, because 11.0.1 does not have it yet (3)**

`src/native/minipal/intrinsics.h`, `src/tests/Regressions/coreclr/GitHub_135463/test135463.cs`, `src/tests/Regressions/coreclr/GitHub_135463/test135463.csproj`

Our changes: the interpreter compiles a method with its own compiler first and lets the JIT make better bytecode when the method runs often, more bytecode instructions and address modes, fixes, tests, a design document (`docs/design/coreclr/jit/interpreter-optimizing-compiler.md`), and what 11.0.1 lacks compared to main. `interpreter/compiler.cpp` and `vm/interpexec.cpp` also contain dotnet/runtime 135939 by [pcshrosbree](https://github.com/pcshrosbree), which main has already, and `vm/interpexec.cpp` and `src/tests/JIT/Directed/tailcall/tailcall.il` the reset of the tail call flag and its test from dotnet/runtime 139572 by [pavelsavara](https://github.com/pavelsavara). `9001` adds two switches for tests: `DOTNET_InterpAssemblies` limits the interpreter to the listed assemblies, and `DOTNET_InterpJitTrace=1` lists the methods that the JIT compiled or skipped.

## Switches

| Variables | Bytecode from the JIT |
|---|---|
| `DOTNET_InterpTieredCompilation=1` | for methods that run often, made in the background |
| `DOTNET_InterpTieredCompilation=2` and `DOTNET_InterpTieringThreshold=1` | for every method at its first call, for tests |
