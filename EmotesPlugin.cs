using System;
using System.Linq;
using AchievementsAPI;
using AchievementsAPI.API;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using EmotesMod.Modules.Components;
using EmotesMod.Modules.ScriptableObjects;
using EmotesMod.Patches;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace EmotesMod;

[BepInAutoPlugin("EmotesMod", "Emotes Mod", "1.4.1")]
[BepInProcess("Among Us.exe")]
[BepInDependency(AchievementsAPIPlugin.Id, BepInDependency.DependencyFlags.SoftDependency)]
public partial class EmotesPlugin : BasePlugin
{
    public Harmony Harmony { get; } = new(Id);
    public static EmotesPlugin Instance { get; private set; }
    public ConfigEntry<string> EmotesPageConfig;
    public override void Load()
    {
        Instance = this;
        ClassInjector.RegisterTypeInIl2Cpp<Emote>();
        ClassInjector.RegisterTypeInIl2Cpp<DraggableReleaseArea>();
        ClassInjector.RegisterTypeInIl2Cpp<DraggableBehaviour>();
        ClassInjector.RegisterTypeInIl2Cpp<EmoteWheelPopulator>();
        ClassInjector.RegisterTypeInIl2Cpp<EmoteWheelEditPopulator>();
        ClassInjector.RegisterTypeInIl2Cpp<CircleArrange>();
        ClassInjector.RegisterTypeInIl2Cpp<EmoteWheel>();
        ClassInjector.RegisterTypeInIl2Cpp<EmoteButton>();
        ClassInjector.RegisterTypeInIl2Cpp<EmoteBehaviour>();
        ClassInjector.RegisterTypeInIl2Cpp<EmotesTab>();
        ClassInjector.RegisterTypeInIl2Cpp<PointerFollowerBehaviour>();
        ClassInjector.RegisterTypeInIl2Cpp<EmoteCancelBehaviour>();
        EmotesModAssets.Initialize();
        SceneManager.add_activeSceneChanged(new Action<Scene, Scene>((_, _) =>
        {
            foreach (var poolablePlayer in Object.FindObjectsOfType<PoolablePlayer>())
            {
                PoolablePlayerPatch.SetBodyColor(poolablePlayer);
            }
        }));

        if (IL2CPPChainloader.Instance.Plugins.ContainsKey(AchievementsAPIPlugin.Id)) InitializeAchievements();
        Log.LogMessage("Emotes Mod Loaded Successfully! ^_____^");
        Harmony.PatchAll();
    }

    public static bool AchievementsEnabled = false;
    public void InitializeAchievements()
    {
        AchievementsEnabled = true;
        var tab = new SoftAchievementsTab("Secret Emotes", Color.red, EmotesModAssets.EmoteTabIcon,
            null, modName: "Emotes Mod", () => EmotesModAssets.EmoteTabIcon);
        tab.RegisterAchievement(new RuntimeAchievement("Shattered Across Time And Space", "✡︎⚐︎🕆︎ 😐︎☠︎⚐︎🕈︎ 🕈︎☟︎✌︎❄︎ ✡︎⚐︎🕆︎ 👎︎✋︎👎︎ 🖳︎✆︎", icon:EmotesModAssets.EmoteTabIcon, 666, true, tags:[ "WD" ]));
        tab.RegisterAchievement(new RuntimeCountAchievement("Omega Twerk", "You need serious help.", icon:EmotesModAssets.EmoteTabIcon, 99, tags:[ "SNARE" ], requiredValue:100));
        AchievementsManager.RegisterTab(tab);
    }
}
