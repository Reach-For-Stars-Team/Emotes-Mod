using System.Collections;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using EmotesMod.Modules.Components.Introduction;
using HarmonyLib;
using UnityEngine;

namespace EmotesMod.Patches;

[HarmonyPatch]
public class MainMenuManagerPatch
{
    [HarmonyPatch(typeof(MainMenuManager), nameof(MainMenuManager.Start))]
    [HarmonyPostfix]
    public static void MainMenuManager_Start(MainMenuManager __instance)
    {
        if (EmotesPlugin.Instance.HasFinishedIntroduction.Value) return;
        __instance.StartCoroutine(OnMainMenuInit(__instance).WrapToIl2Cpp());
    }

    private static IEnumerator OnMainMenuInit(MainMenuManager instance)
    {
        while (!instance.finishStartup)
        {
            yield return null;
        }
        
        var gameObject = new GameObject("Introduction");
        Object.DontDestroyOnLoad(gameObject);
        gameObject.AddComponent<IntroductionScreen>().mainMenu = instance;
    }
}