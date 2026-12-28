#!/bin/bash
# run-time.sh ROOT_MAIN ROOT_PATCH [starts, 60] [load runs, 10]: Release core roots WITHOUT the amplification, only libcoreclr.so differs. Nothing else may run on the machine.
A=$1; B=$2; N=${3:-60}; L=${4:-10}; H=$(cd "$(dirname "$0")" && pwd); unset ${!DOTNET_@}; sha256sum $A/libcoreclr.so $B/libcoreclr.so
med(){ sort -n | awk '{a[NR]=$1} END{printf "median %.2f, lowest quarter %.2f, minimum %.2f, n %d\n", a[int((NR+1)/2)], a[int((NR+3)/4)], a[1], NR}'; }
t=$(mktemp -d)
for i in $(seq $N); do for v in main patch; do [ $v = main ] && r=$A || r=$B
  s=$(date +%s%N); CORE_ROOT=$r $r/corerun $H/Hello.dll > /dev/null; e=$(date +%s%N); echo "$(( (e-s)/1000 ))" >> $t/start.$v; done; done
for i in $(seq $L); do for v in main patch; do [ $v = main ] && r=$A || r=$B
  CORE_ROOT=$r $r/corerun $H/LoadTime.dll 5 200 | awk '{print $1}' >> $t/load.$v; done; done
for k in start load; do for v in main patch; do echo "$k $v (us): $(med < $t/$k.$v)"; done; done; echo "raw values:"; for f in $t/*; do echo "$(basename $f): $(tr '\n' ' ' < $f)"; done
