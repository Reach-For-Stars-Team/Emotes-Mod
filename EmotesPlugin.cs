using System;
using AchievementsAPI;
using AchievementsAPI.API;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using EmotesMod.Modules;
using EmotesMod.Modules.Achievements;
using EmotesMod.Modules.Components;
using EmotesMod.Modules.Components.Introduction;
using EmotesMod.Modules.ScriptableObjects;
using EmotesMod.Patches;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace EmotesMod;

[BepInAutoPlugin("EmotesMod", "Emotes Mod", "2.0.0")]
[BepInProcess("Among Us.exe")]
[BepInDependency(AchievementsAPIPlugin.Id, BepInDependency.DependencyFlags.SoftDependency)]
public partial class EmotesPlugin : BasePlugin
{
    public Harmony Harmony { get; } = new(Id);
    public static EmotesPlugin Instance { get; private set; }
    public ConfigEntry<string> EmotesPageConfig;
    public ConfigEntry<bool> LegacyEmotes;
    public ConfigEntry<bool> HasFinishedIntroduction;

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
        ClassInjector.RegisterTypeInIl2Cpp<IntroductionScreen>();
        ClassInjector.RegisterTypeInIl2Cpp<DialogueText>();
        ClassInjector.RegisterTypeInIl2Cpp<AfterImageSpawner>();
        ClassInjector.RegisterTypeInIl2Cpp<AfterImage>();
        
        LegacyEmotes = Config.Bind("Emote Unlocking", "Unlock Legacy Emotes", false);
        HasFinishedIntroduction = Config.Bind("Walkthrough", "Has finished introduction", false);
        
        EmotesModAssets.Initialize();
        SceneManager.add_activeSceneChanged(new Action<Scene, Scene>((_, _) =>
        {
            foreach (var poolablePlayer in Object.FindObjectsOfType<PoolablePlayer>())
            {
                PoolablePlayerPatch.SetBodyColor(poolablePlayer);
            }
        }));

        AchievementsEnabled = IL2CPPChainloader.Instance.Plugins.ContainsKey(AchievementsAPIPlugin.Id);
        if (AchievementsEnabled) AchievementsCompat.Initialize();
        Log.LogMessage("Emotes Mod Loaded Successfully! ^_____^");
        Harmony.PatchAll();
    }

    public static bool AchievementsEnabled = false;
}
