using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using Menu;
using UnityEngine;

namespace Quicksave;

internal static class MainMenuHooks
{
    private static readonly ConditionalWeakTable<MainMenu, State> States = new();

    private static readonly FieldInfo MainMenuButtonsField =
        typeof(MainMenu).GetField("mainMenuButtons", BindingFlags.Instance | BindingFlags.NonPublic);

    private static readonly string[] SaveFiles =
    {
        "sav", "sav2", "sav3",
        "expCore", "expCore1", "expCore2", "expCore3",
        "exp", "exp1"
    };

    private const float FadeSeconds = 3f;

    public static void Apply()
    {
        On.Menu.MainMenu.ctor += MainMenu_ctor;
        On.Menu.MainMenu.Update += MainMenu_Update;
    }

    private static void MainMenu_ctor(On.Menu.MainMenu.orig_ctor orig, MainMenu self, ProcessManager manager, bool showRegionSpecificBkg)
    {
        orig(self, manager, showRegionSpecificBkg);
        try
        {
            var state = new State();
            States.Add(self, state);

            var page = self.pages[0];
            float buttonWidth = (self.CurrLang == InGameTranslator.LanguageID.Italian || self.CurrLang == InGameTranslator.LanguageID.Japanese) ? 150f : 110f;
            var size = new Vector2(buttonWidth, 30f);
            var pos = new Vector2(683f - buttonWidth / 2f, 0f);

            var list = (List<SimpleButton>)MainMenuButtonsField.GetValue(self);
            int originalCount = list.Count;
            int insertIndexFromBottom = Math.Max(0, originalCount - 1);

            var quickSave = new SimpleButton(self, page, "QUICK SAVE", "QUICKSAVE", pos, size);
            self.AddMainMenuButton(quickSave, () => DoQuickSave(self, state), insertIndexFromBottom);

            var quickLoad = new SimpleButton(self, page, "QUICK LOAD", "QUICKLOAD", pos, size);
            self.AddMainMenuButton(quickLoad, () => DoQuickLoad(self, state), insertIndexFromBottom);

            RelayoutSingleColumn(list);

            var labelSize = new Vector2(400f, 30f);
            var labelPos = new Vector2(683f - labelSize.x / 2f, 25f);
            state.Label = new MenuLabel(self, page, "", labelPos, labelSize, bigText: false);
            state.Label.label.alpha = 0f;
            page.subObjects.Add(state.Label);
        }
        catch (Exception e)
        {
            Plugin.Logger?.LogError($"Quicksave MainMenu init failed: {e}");
        }
    }

    private static void RelayoutSingleColumn(List<SimpleButton> buttons)
    {
        if (buttons.Count == 0) return;
        float rowH = buttons[0].size.y + 10f;
        float buttonWidth = buttons[0].size.x;
        float totalH = (buttons.Count - 1) * rowH;
        float centerY = 290f + totalH / 2f;
        if (buttons.Count > 5) centerY -= (buttons.Count - 5) * 10f;
        float x = 683f - buttonWidth / 2f;
        for (int i = 0; i < buttons.Count; i++)
        {
            buttons[i].pos.x = x;
            buttons[i].pos.y = centerY - rowH * i;
            buttons[i].nextSelectable[0] = buttons[i];
            buttons[i].nextSelectable[2] = buttons[i];
            buttons[i].nextSelectable[1] = (i == 0) ? buttons[buttons.Count - 1] : buttons[i - 1];
            buttons[i].nextSelectable[3] = (i == buttons.Count - 1) ? buttons[0] : buttons[i + 1];
        }
    }

    private static void MainMenu_Update(On.Menu.MainMenu.orig_Update orig, MainMenu self)
    {
        orig(self);
        if (!States.TryGetValue(self, out var state) || state.Label == null) return;

        if (Input.GetKeyDown(KeyCode.F5)) DoQuickSave(self, state);
        else if (Input.GetKeyDown(KeyCode.F9)) DoQuickLoad(self, state);

        if (state.FadeUntil <= 0f) return;
        float remaining = state.FadeUntil - Time.realtimeSinceStartup;
        if (remaining <= 0f)
        {
            state.Label.label.alpha = 0f;
            state.FadeUntil = 0f;
        }
        else
        {
            float t = remaining / FadeSeconds;
            state.Label.label.alpha = (t > 0.5f) ? 1f : Mathf.Clamp01(t * 2f);
        }
    }

    private static void SetStatus(State state, string text)
    {
        state.Label.text = text;
        state.FadeUntil = Time.realtimeSinceStartup + FadeSeconds;
        state.Label.label.alpha = 1f;
    }

    private static void DoQuickSave(MainMenu self, State state)
    {
        var rw = self.manager.rainWorld;
        var prog = rw.progression;
        if (prog == null || !prog.progressionLoaded)
        {
            SetStatus(state, "Busy.");
            return;
        }
        try
        {
            prog.CreateCopyOfSaves(userCreated: true);
            string stamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            SetStatus(state, "Saved. " + stamp);
            Plugin.Logger?.LogInfo($"Quicksave: created backup at {stamp}.");
        }
        catch (Exception e)
        {
            SetStatus(state, "Save failed.");
            Plugin.Logger?.LogWarning($"Quicksave save failed: {e}");
        }
    }

    private static void DoQuickLoad(MainMenu self, State state)
    {
        var rw = self.manager.rainWorld;
        var prog = rw.progression;
        if (prog == null || !prog.progressionLoaded)
        {
            SetStatus(state, "Busy.");
            return;
        }
        try
        {
            string root = Application.persistentDataPath + Path.DirectorySeparatorChar + "backup";
            if (!Directory.Exists(root))
            {
                SetStatus(state, "No backup found.");
                return;
            }

            string newest = null;
            string newestName = null;
            foreach (var dir in Directory.GetDirectories(root))
            {
                var name = Path.GetFileName(dir);
                if (!name.Contains("_USR")) continue;
                if (name.Split('_').Length < 3) continue;
                if (newestName == null || string.CompareOrdinal(name, newestName) > 0)
                {
                    newest = dir;
                    newestName = name;
                }
            }
            if (newest == null)
            {
                SetStatus(state, "No backup found.");
                return;
            }

            prog.Destroy();
            foreach (var f in SaveFiles)
            {
                var live = Application.persistentDataPath + Path.DirectorySeparatorChar + f;
                var backup = newest + Path.DirectorySeparatorChar + f;
                if (File.Exists(live)) File.Delete(live);
                if (File.Exists(backup)) File.Copy(backup, live);
            }
            rw.progression = new PlayerProgression(rw, tryLoad: true, saveAfterLoad: false);

            string stamp = FormatBackupStamp(newestName);
            SetStatus(state, "Loaded. " + stamp);
            Plugin.Logger?.LogInfo($"Quicksave: restored from {newestName} ({stamp}).");
        }
        catch (Exception e)
        {
            SetStatus(state, "Load failed.");
            Plugin.Logger?.LogWarning($"Quicksave load failed: {e}");
        }
    }

    private static string FormatBackupStamp(string folderName)
    {
        var parts = folderName.Split('_');
        if (parts.Length < 3) return folderName;
        return parts[1] + " " + parts[2].Replace("-", ":");
    }

    private sealed class State
    {
        public MenuLabel Label;
        public float FadeUntil;
    }
}
