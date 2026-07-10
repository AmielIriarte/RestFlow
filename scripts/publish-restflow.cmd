@echo off
setlocal

powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0publish-restflow.ps1" %*
exit /b %ERRORLEVEL%
