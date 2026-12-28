@echo off
rem run.cmd CORE_ROOT : varargs.dll with every mix of compiled and interpreted code. All lines have to end with "exit 100".
set CORE_ROOT=%1
set DOTNET_InterpMode=0
for %%m in ("none" "Sum" "NoArgs" "CallSum CallNoArgs CallNative" "P:*" "*") do call :one %%m
goto :eof
:one
set DOTNET_Interpreter=%~1
echo == interpreted: %~1
%CORE_ROOT%\corerun.exe %~dp0varargs.dll
echo exit %ERRORLEVEL%
goto :eof
