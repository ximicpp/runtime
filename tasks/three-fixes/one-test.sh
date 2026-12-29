#!/usr/bin/env bash
# The merged program returns success also if a test in it failed, so this looks at the line of the test itself
cd "$(dirname "${BASH_SOURCE[0]}")"
bash ./Regression_ro_2.sh "$@" Runtime_137662 > one-test.txt 2>&1
code=$?
cat one-test.txt
grep -q SKIPPING one-test.txt && exit 0
grep -q "Passed test: .*Runtime_137662" one-test.txt || exit 1
exit $code
