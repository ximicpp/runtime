#!/bin/bash
# run.sh ROOTS OUT [ROUNDS=6] [JOBS=cores-1]: times the forms of the interpreter on this processor; every round runs all forms one after the other on one core
# ROOTS = the folder that forms.sh made. Run with ONLY17=1 (the 17 benchmarks).
D=$(realpath $1); O=$2; R=${3:-6}; N=$(nproc); J=${4:-$((N>1?N-1:1))}; mkdir -p $O; O=$(realpath $O); cd $D; lscpu > $O/lscpu.txt; F=(L20 L23 func23 V23 V23o)
export DOTNET_InterpMode=1 DOTNET_InterpTieredCompilation=1 DOTNET_TieredPGO=0 LANG=C
one(){ local core=$1 i=$2 n=${#F[@]} f x; for x in $(seq 0 $((n-1))); do f=${F[$(((x+i*2)%n))]}
 taskset -c $core roots/$f/corerun InterpreterBenchmarks.dll ${MS:-60} ${SAMPLES:-7} > $O/$f-b-$i.txt 2>&1 </dev/null
 [ -n "$ONLY17" ] || taskset -c $core roots/$f/corerun workloads.dll time ${TIMES:-5} 2 $ONLY > $O/$f-w-$i.txt 2>&1 </dev/null; done; }
for j in $(seq 1 $J); do ( for i in $(seq 0 $((R-1))); do [ $((i%J+1)) = $j ] && one $(((j+${FIRST:-0})%N)) $i; done ) & done; wait
python3 table.py $O | tee $O/table.txt
