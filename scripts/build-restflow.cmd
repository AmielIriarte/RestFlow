@echo off
setlocal

set "ROOT=%~dp0.."
set "CONFIG=%~1"

if not defined CONFIG set "CONFIG=Debug"

pushd "%ROOT%" >nul
dotnet build "RestFlow.sln" --no-restore -m:1 -c "%CONFIG%"
set "EXITCODE=%ERRORLEVEL%"
popd >nul

exit /b %EXITCODE%
