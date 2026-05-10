using BepInEx;
using BepInEx.Logging;
using System.Security.Permissions;

#pragma warning disable CS0618
[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]
#pragma warning restore CS0618

namespace Quicksave;

[BepInPlugin(ModId, ModName, ModVersion)]
sealed class Plugin : BaseUnityPlugin
{
    public const string ModId = "rostok.quicksave";
    public const string ModName = "Quicksave";
    public const string ModVersion = "0.1.0";

    public new static ManualLogSource Logger;
    private static bool IsInit;

    public void OnEnable()
    {
        Logger = base.Logger;
        On.RainWorld.OnModsInit += OnModsInit;
    }

    private void OnModsInit(On.RainWorld.orig_OnModsInit orig, RainWorld self)
    {
        orig(self);
        if (IsInit) return;
        IsInit = true;
        MainMenuHooks.Apply();
        Logger.LogInfo($"{ModName} {ModVersion} init.");
    }
}
