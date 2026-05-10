# Quicksave

A small Rain World mod that adds **Quick Save** and **Quick Load** actions to the main menu. Both are thin wrappers over the game's existing backup system (`BackupManager` / `PlayerProgression.CreateCopyOfSaves`), so nothing about your save files is reinvented or risked.

## What it does

- **Quick Save** creates a user backup of all current save files (`sav`, `sav2`, `sav3`, `expCore*`, `exp`, `exp1`).
- **Quick Load** restores the newest user backup (the same files, copied back from the most recent `_USR` snapshot).
- A status line appears below the menu after each action (`Saved. YYYY-MM-DD HH:MM`, `Loaded. YYYY-MM-DD HH:MM`, `No backup found.`, `Save failed.`, `Load failed.`, `Busy.`) and fades out over ~3 seconds. No dialogs, no confirmations.
- Auto-backups produced by the game itself are left alone (Quick Load only considers user backups).

## Hotkeys

While in the main menu:

- **F5** - Quick Save
- **F9** - Quick Load

The two menu buttons (positioned 2nd and 3rd in the main menu, just below `STORY`) do the same thing.

## Requirements

- Rain World with BepInEx installed (the Steam version ships with it).
- For building from source: .NET SDK with the `net48` targeting pack, plus the `RainWorldDir` environment variable pointing to your Rain World install (e.g. `C:\Program Files (x86)\Steam\steamapps\common\Rain World`).

## Build

```
build.bat
```

This runs `dotnet build Quicksave.csproj -c Release`. The output lands at `obj/Release/Quicksave.dll`.

## Install

### Via `install.bat`

```
install.bat
```

The script tries, in order: the `RainWorldDir` environment variable, the default Steam path (`C:\Program Files (x86)\Steam\steamapps\common\Rain World`), then it prompts you for the path. It copies `obj/Release/Quicksave.dll`, `resources/modinfo.json`, and `resources/thumbnail.png` into `<Rain World>/RainWorld_Data/StreamingAssets/mods/quicksave/`.

Run `build.bat` first if you have not already.

### Manual install

Copy the files yourself into `<Rain World>/RainWorld_Data/StreamingAssets/mods/quicksave/`:

```
mods/quicksave/
    modinfo.json          (from resources/modinfo.json)
    thumbnail.png         (from resources/thumbnail.png)
    plugins/
        Quicksave.dll     (from obj/Release/Quicksave.dll)
```

Then enable `Quicksave` in the Remix mod menu inside the game.

## Uninstall

### Via `uninstall.bat`

```
uninstall.bat
```

Deletes `Quicksave.dll`, `thumbnail.png`, and `modinfo.json` from the installed mod folder, then removes the (now empty) `plugins/` and `quicksave/` folders. Any other files you may have placed in the mod folder are left in place.

### Manual uninstall

Delete `<Rain World>/RainWorld_Data/StreamingAssets/mods/quicksave/`.
