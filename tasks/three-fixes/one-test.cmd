@echo off
rem The merged program returns success also if a test in it failed, so this looks at the line of the test itself
call "%~dp0Regression_ro_2.cmd" %* Runtime_137662 > one-test.txt 2>&1
set one_code=%errorlevel%
type one-test.txt
findstr /c:"SKIPPING" one-test.txt >nul && exit /b 0
findstr /r /c:"Passed test: .*Runtime_137662" one-test.txt >nul || exit /b 1
exit /b %one_code%
