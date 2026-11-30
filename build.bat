@echo off
setlocal
echo ========================================================
echo               COMPILANDO SWEEPER (RELEASE)
echo ========================================================

set "CSC=C:\Program Files (x86)\Microsoft Visual Studio\2019\BuildTools\MSBuild\Current\Bin\Roslyn\csc.exe"
if not exist "%CSC%" (
    set "CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
)

set "FRAMEWORK=C:\Windows\Microsoft.NET\Framework64\v4.0.30319"
set "OUT=%~dp0Sweeper.exe"
set "MANIFEST=%~dp0src\app.manifest"
set "ICON=%~dp0assets\icons\Sweeper.ico"

echo Usando compilador: %CSC%
echo Salida: %OUT%

powershell -NoProfile -ExecutionPolicy Bypass -Command "$src = (Get-ChildItem -Path '%~dp0src' -Filter '*.cs' -Recurse | Select-Object -ExpandProperty FullName); & '%CSC%' /target:winexe /platform:anycpu /optimize+ /deterministic /debug:pdbonly /win32manifest:'%MANIFEST%' /win32icon:'%ICON%' /out:'%OUT%' '/reference:%FRAMEWORK%\mscorlib.dll' '/reference:%FRAMEWORK%\System.dll' '/reference:%FRAMEWORK%\System.Core.dll' '/reference:%FRAMEWORK%\System.Drawing.dll' '/reference:%FRAMEWORK%\System.Windows.Forms.dll' '/reference:%FRAMEWORK%\Microsoft.CSharp.dll' $src"
del /q "%~dp0Sweeper.pdb" >nul 2>&1

if %ERRORLEVEL% EQU 0 (
    echo.
    echo ========================================================
    echo         EXITO: Sweeper.exe compilado correctamente!
    echo ========================================================
    copy /y "%OUT%" "%~dp0AgressiveOptimizer.exe" >nul
) else (
    echo.
    echo [ERROR] Hubo un problema durante la compilacion.
)

if "%1" neq "/nopause" pause
