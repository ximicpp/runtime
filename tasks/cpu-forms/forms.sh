#!/bin/bash
# forms.sh REPO OBJ CORE_ROOT OUT: builds five forms of interpexec.cpp from a finished Release build and makes a core root for each.
#   REPO      checkout of b6df6d503e3, clean
#   OBJ       CMake build folder of coreclr with Ninja (artifacts/obj/coreclr/linux.x64.Release), built with
#             CXXFLAGS=-DINTERP_USE_HANDLER_FUNCTIONS=1 ./build.sh -subset clr+libs -rc Release -lc Release -clang20 -clrinterpreter -cmakeargs -DFEATURE_INTERPRETER=1
#   CORE_ROOT corerun, System.Private.CoreLib.dll, the libraries and the native files of that build
# Only interpexec.cpp is compiled by the compiler of the form, everything else by clang 20. CLANG20, CLANG23 = paths of the compilers.
set -e
REPO=$(realpath $1); OBJ=$(realpath $2); ROOT=$(realpath $3); HERE=$(cd $(dirname $0); pwd); mkdir -p $4; OUT=$(realpath $4)
CLANG20=${CLANG20:-clang++-20}; CLANG23=${CLANG23:-clang++-23}; export LANG=C
DOTNET=${DOTNET:-$REPO/.dotnet}; export PATH=$DOTNET:$PATH; export __CMakeBinDir=${__CMakeBinDir:-$OBJ/bin}
cd $OBJ; ninja -t commands | grep -q -- "-DINTERP_USE_HANDLER_FUNCTIONS=1" || { echo "The build needs CXXFLAGS=-DINTERP_USE_HANDLER_FUNCTIONS=1"; exit 1; }

# compile SOURCE OBJECT-IN-BUILD PRECOMPILED-HEADER-SOURCE RESULT COMPILER OPTIONS...: the build's own command with another compiler and other options
compile()
{
    local source=$1 object=$2 header=$3 result=$4 compiler=$5; shift 5
    local command=$(ninja -t commands $object | grep -- "-c [^ ]*$source" | tail -1)
    command=$(sed -E "s#^[^ ]*clang[^ ]* #$compiler #; s#-Xclang -include-pch -Xclang [^ ]*##; s#-Xclang -include -Xclang [^ ]*#-include $header#; s# -M[TF] [^ ]*##g; s# -MD##; s#-o [^ ]*#-o $result#; s#-DINTERP_USE_HANDLER_FUNCTIONS=1##g; s# -Werror##g" <<<"$command")
    bash -c "$command -I$(dirname $header) $*" 2>&1 | grep "error:" || true; [ -f $result ]
}
# link TARGET RESULT SED: the build's own command with other objects
link()
{
    local command=$(ninja -t commands $1 | grep -- "-o $1" | tail -1 | sed -E "s# && cd /.*##; $3; s#-o $1#-o $2#"); command=${command#: && }; command=${command%% && *}
    bash -c "$command" 2>&1 | grep "error:" || true; [ -f $2 ]; ${STRIP:-llvm-strip-20} --strip-debug $2
}
VM=$REPO/src/coreclr/vm; JIT=$REPO/src/coreclr/jit; V=vm/wks/CMakeFiles/cee_wks_core.dir/__/interpexec.cpp.o; J=jit/CMakeFiles/clrjit_universal_interp_x64.dir; F=-DINTERP_USE_HANDLER_FUNCTIONS=1; O=$OUT/obj; mkdir -p $O
compile interpexec.cpp $V $VM/common.h $O/L20.o $CLANG20
compile interpexec.cpp $V $VM/common.h $O/L23.o $CLANG23
compile interpexec.cpp $V $VM/common.h $O/func23.o $CLANG23 $F
git -C $REPO apply $HERE/patches/clang23-fix.patch
compile interpexec.cpp $V $VM/common.h $O/V23.o $CLANG23 $F
compile interpexec.cpp $V $VM/common.h $O/V23o.o $CLANG23 $F -momit-leaf-frame-pointer
git -C $REPO apply -R $HERE/patches/clang23-fix.patch
# The optimizer without combined instructions for the loop
for f in codegeninterp interpdump; do rm -f $O/$f.o; [ -n "$(ninja -t query $J/$f.cpp.o 2>/dev/null)" ] && compile $f.cpp $J/$f.cpp.o $JIT/jitpch.h $O/$f.o $CLANG20; done

C=dlls/mscoree/coreclr/libcoreclr.so; M=jit/libclrjit_universal_interp_x64.so
for f in L20 L23 func23 V23 V23o; do
    R=$OUT/roots/$f; mkdir -p $R; cp -a $ROOT/. $R/; rm -f $R/libcoreclr.so $R/$(basename $M)
    cp jit/libclrjit.so interpreter/libclrinterpreter.so $R/
    link $C $R/libcoreclr.so "s#[^ ]*/interpexec.cpp.o#$O/$f.o#"
    if [ $f = L20 ] || [ $f = L23 ]; then link $M $R/$(basename $M) "s#[^ ]*/codegeninterp.cpp.o#$O/codegeninterp.o#; s#[^ ]*/interpdump.cpp.o#$O/interpdump.o#"; else cp $M $R/; fi
    echo "$f: $(${NM:-llvm-nm-20} $O/$f.o | grep -c Handler_INTOP) handler functions (0 for L20 and L23, about 1323 for the others)"
done

# The programs
CSC=$(ls $DOTNET/sdk/*/Roslyn/bincore/csc.dll | tail -1); REFS=$(ls $ROOT/System*.dll $ROOT/mscorlib.dll $ROOT/netstandard.dll | grep -v "Native\|CoreLib" | sed 's/^/-r:/')
[ -f $ROOT/System.Private.CoreLib.dll ] && REFS="$REFS -r:$ROOT/System.Private.CoreLib.dll"
for p in InterpreterBenchmarks; do dotnet $CSC -nologo -o+ -unsafe -warn:0 -nostdlib -noconfig $REFS -out:$OUT/$p.dll $HERE/programs/$p.cs; done
cp $HERE/run.sh $HERE/table.py $OUT/; ls -la $OUT
