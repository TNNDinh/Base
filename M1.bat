@echo off
rem =================Get unity path================
for /F "tokens=2 delims=: " %%a in ('findstr "m_EditorVersion" ProjectSettings\ProjectVersion.txt') do set "unityVersion=%%a"

set "unityPath="

rem --- Try HKLM ---
for /F "tokens=3*" %%a in ('reg query "HKLM\SOFTWARE\Unity Technologies\Installer\Unity %unityVersion%" /v "Location x64" 2^>nul') do (
    set "unityPath=%%b\Editor\Unity.exe"
)

rem --- If not found, try HKCU ---
if "%unityPath%"=="" (
    for /F "tokens=3*" %%a in ('reg query "HKCU\SOFTWARE\Unity Technologies\Installer\Unity %unityVersion%" /v "Location x64" 2^>nul') do (
        set "unityPath=%%b\Editor\Unity.exe"
    )
)

if "%unityPath%"=="" (
    echo Unity installation path not found in registry.
    pause
    exit /b
)

rem =================Check if solution already open================
set "solutionName=m1.sln"

set "slnOpen=false"

for /f "tokens=*" %%p in ('wmic process where "name='devenv.exe'" get CommandLine /value 2^>nul') do (
    echo %%p | find /I "%solutionName%" >nul && set "slnOpen=true"
)

if "%slnOpen%"=="true" (
    echo Solution "%solutionName%" already open in Visual Studio, skipping...
) else (
    echo Opening "%solutionName%" in Visual Studio...
    start "" "%solutionName%"
)
rem =================Open Unity================
cd .
start "" "%unityPath%" -projectPath %cd%
exit