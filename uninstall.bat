@echo off
setlocal EnableDelayedExpansion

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
set "TARGET=!MODS!\quicksave"

if not exist "!TARGET!" (
    echo Nothing to uninstall: "!TARGET!" does not exist.
    exit /b 0
)

echo Removing files from: "!TARGET!"

if exist "!TARGET!\plugins\Quicksave.dll" ( del /F /Q "!TARGET!\plugins\Quicksave.dll" || goto :fail )
if exist "!TARGET!\thumbnail.png"          ( del /F /Q "!TARGET!\thumbnail.png"          || goto :fail )
if exist "!TARGET!\modinfo.json"           ( del /F /Q "!TARGET!\modinfo.json"           || goto :fail )

rmdir "!TARGET!\plugins" 2>nul
rmdir "!TARGET!"         2>nul

if exist "!TARGET!" (
    echo Done. Note: "!TARGET!" still contains other files; folder not removed.
) else (
    echo Done.
)

endlocal
exit /b 0

:fail
echo ERROR: delete failed.
endlocal
exit /b 1
