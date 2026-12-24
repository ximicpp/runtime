# Interpreter bytecode from the JIT, on .NET 11.0.1

Builds v11.0.1 (Release, with the interpreter) with the patches in this directory and compares interpreted code with compiled code. For testing only.

## Where the code comes from

The new JIT target and the first version of the code generator are the work of [am11](https://github.com/am11) in the draft pull request dotnet/runtime 135775 (MIT license, like the rest of dotnet/runtime). `0001` contains that work, moved to 11.0.1, and our changes on top of it. `9001` is only ours.

| Part | Files | Lines added | Lines removed |
|---|---:|---:|---:|
| dotnet/runtime 135775, its three commits as they are on main | 56 | 2149 | 217 |
| `0001`, all together on 11.0.1 | 78 | 7431 | 258 |
| `9001`, test switch | 4 | 59 | 2 |

Files of `0001`:

**From 135775 with the same number of changed lines (42)**

`eng/Subsets.props`, `build-runtime.cmd`, `clrdefinitions.cmake`, `components.cmake`, `gcinfo/CMakeLists.txt`, `gcinfo/gcinfoencoder.cpp`, `inc/cordebuginfo.h`, `inc/gcinfotypes.h`, `inc/switches.h`, `inc/targetosarch.h`, `jit/CMakeLists.txt`, `jit/abi.h`, `jit/codegencommon.cpp`, `jit/codegeninterface.h`, `jit/codegenlinear.cpp`, `jit/compiler.cpp`, `jit/compiler.hpp`, `jit/emit.cpp`, `jit/emitdef.h`, `jit/emitfmts.h`, `jit/emitfmtsinterp.h`, `jit/emitinterp.h`, `jit/emitjmps.h`, `jit/error.h`, `jit/instr.cpp`, `jit/instr.h`, `jit/instrs.h`, `jit/instrsinterp.h`, `jit/interpdump.h`, `jit/lower.cpp`, `jit/lowerinterp.cpp`, `jit/morph.cpp`, `jit/regallocimpl.h`, `jit/regallocinterp.cpp`, `jit/regallocinterp.h`, `jit/register.h`, `jit/registerinterp.h`, `jit/registeropsinterp.cpp`, `jit/registeropsinterp.h`, `jit/target.h`, `jit/targetinterp.h`, `jit/unwindinterp.cpp`

**Started in 135775, changed further by us (14)**

`interpreter/inc/interpmethod.h`, `interpreter/inc/interpretershared.h`, `jit/codegeninterp.cpp`, `jit/codegeninterp.h`, `jit/compiler.h`, `jit/emit.h`, `jit/emitinterp.cpp`, `jit/gentree.cpp`, `jit/interpdump.cpp`, `jit/jit.h`, `jit/jitconfigvalues.h`, `jit/targetinterp.cpp`, `jit/valuenum.cpp`, `runtime.proj`

**Changed only by us (21)**

`interpreter/compiler.cpp`, `interpreter/compiler.h`, `interpreter/eeinterp.cpp`, `interpreter/inc/intops.def`, `interpreter/interpconfigvalues.h`, `jit/fgopt.cpp`, `jit/gentree.h`, `jit/helperexpansion.cpp`, `jit/importer.cpp`, `jit/importercalls.cpp`, `vm/arm64/asmhelpers.S`, `vm/eetwain.cpp`, `vm/exceptmacros.h`, `vm/frames.h`, `vm/interpexec.cpp`, `vm/interpexec.h`, `vm/interpexecjops.inl`, `vm/jitinterface.cpp`, `vm/jitinterface.h`, `vm/prestub.cpp`, `vm/threads.cpp`

**Taken unchanged from the main branch of dotnet/runtime, because 11.0.1 does not have it yet (1)**

`src/native/minipal/intrinsics.h`

Our changes: the optimizer runs as a second compiler of the interpreter and can work in two steps, more bytecode instructions and address modes, fixes, and what 11.0.1 lacks compared to main. `9001` adds `DOTNET_InterpAssemblies`, which limits the interpreter to the listed assemblies.
