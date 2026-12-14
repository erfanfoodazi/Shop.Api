@echo off
setlocal enabledelayedexpansion

echo ========================================
echo  Building ShopApi Solution Projects
echo ========================================
echo.

REM Check if dotnet CLI is installed
where dotnet >nul 2>&1
if %errorlevel% neq 0 (
    echo ERROR: dotnet CLI is not installed or not in PATH.
    echo Please install .NET SDK from https://dotnet.microsoft.com/download
    pause
    exit /b 1
)

set PROJECTS=Domain\Domain.csproj ^
             Application\Application.csproj ^
             Infrastructure\Infrastructure.csproj ^
             Shop.Api\Shop.Api.csproj

set BUILD_FAILED=0

for %%p in (%PROJECTS%) do (
    echo ----------------------------------------
    echo Building: %%p
    echo ----------------------------------------
    dotnet build "%%p" --configuration Release
    if %errorlevel% neq 0 (
        echo.
        echo ERROR: Build failed for %%p
        set BUILD_FAILED=1
    )
    echo.
)

echo ========================================
if %BUILD_FAILED% equ 0 (
    echo  All projects built successfully!
) else (
    echo  One or more projects FAILED to build.
)
echo ========================================

pause
exit /b %BUILD_FAILED%
