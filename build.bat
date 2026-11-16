@echo off
chcp 65001 >nul
echo ========================================================
echo   Building Twiker - Marquee Color Engine
echo ========================================================
echo.

set "MSBUILD=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe"

if not exist "%MSBUILD%" (
    echo [ERROR] MSBuild was not found at: %MSBUILD%
    pause
    exit /b 1
)

"%MSBUILD%" Twiker.csproj /p:Configuration=Release /v:minimal
if %errorlevel% neq 0 (
    echo.
    echo [ERROR] Build failed.
    pause
    exit /b %errorlevel%
)

copy /y bin\Release\Twiker.exe Twiker.exe >nul
echo.
echo [SUCCESS] Twiker.exe has been built successfully!
echo ========================================================
pause
