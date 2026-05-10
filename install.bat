@echo off
setlocal EnableDelayedExpansion

set "SCRIPT_DIR=%~dp0"
set "DEFAULT_STEAM=C:\Program Files (x86)\Steam\steamapps\common\Rain World"

if defined RainWorldDir (
    set "GAME=%RainWorldDir%"
    echo Using RainWorldDir env var: "!GAME!"
) else if exist "%DEFAULT_STEAM%\RainWorld.exe" (
    set "GAME=%DEFAULT_STEAM%"
    echo Found Rain World at default Steam location: "!GAME!"
) else (
    echo Rain World not found in default Steam location:
    echo   "%DEFAULT_STEAM%"
    set /p "GAME=Enter Rain World folder path: "
)

if "!GAME:~-1!"=="\" set "GAME=!GAME:~0,-1!"
set "GAME=!GAME:"=!"

if not exist "!GAME!\RainWorld.exe" (
    echo ERROR: RainWorld.exe not found at "!GAME!".
    exit /b 1
)

set "MODS=!GAME!\RainWorld_Data\StreamingAssets\mods"
if not exist "!MODS!" (
    echo ERROR: mods folder not found at "!MODS!".
    echo Make sure Rain World is fully installed.
    exit /b 1
)

set "TARGET=!MODS!\quicksave"
set "DLL=%SCRIPT_DIR%obj\Release\Quicksave.dll"
set "MODINFO=%SCRIPT_DIR%resources\modinfo.json"
set "THUMB=%SCRIPT_DIR%resources\thumbnail.png"

if not exist "!DLL!" (
    echo ERROR: build artifact missing: "!DLL!".
    echo Run build.bat first.
    exit /b 1
)
if not exist "!MODINFO!" (
    echo ERROR: missing "!MODINFO!".
    exit /b 1
)
if not exist "!THUMB!" (
    echo ERROR: missing "!THUMB!".
    exit /b 1
)

echo Installing to: "!TARGET!"
if not exist "!TARGET!\plugins" mkdir "!TARGET!\plugins"

copy /Y "!MODINFO!" "!TARGET!\modinfo.json"          >nul || goto :fail
copy /Y "!THUMB!"   "!TARGET!\thumbnail.png"         >nul || goto :fail
copy /Y "!DLL!"     "!TARGET!\plugins\Quicksave.dll" >nul || goto :fail

echo Done.
endlocal
exit /b 0

:fail
echo ERROR: copy failed.
endlocal
exit /b 1
