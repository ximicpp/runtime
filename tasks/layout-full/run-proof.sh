#!/bin/bash
# run-proof.sh ROOT_MAIN_AMPLIFIED ROOT_FIXED_AMPLIFIED [seconds per part, 40] [rounds, 4]: Release core roots that differ only in libcoreclr.so
# QA_LAYOUT_FLAGS=3: writes to a new layout miss the cache, the other threads wait for its address without the lock. Expected: failures only in "main".
A=$1; B=$2; S=${3:-40}; N=${4:-4}; H=$(cd "$(dirname "$0")" && pwd); W=$(( $(nproc) < 4 ? 3 : 4 ))
unset ${!DOTNET_@}; uname -m; nproc; lscpu | grep "Model name"; sha256sum $A/libcoreclr.so $B/libcoreclr.so
for i in $(seq $N); do for v in main fixed; do [ $v = main ] && r=$A || r=$B
  echo "part $i $v: $(CORE_ROOT=$r QA_LAYOUT_FLAGS=3 timeout $((S+60)) $r/corerun $H/ConcurrentLoads.dll $S $W 2>&1 | tail -n 4 | tr '\n' ' ')"
done; done
