using System;
using AchievementsAPI.API;
using HarmonyLib;
using UnityEngine.SceneManagement;

namespace EmotesMod.Patches;

[HarmonyPatch]
public class SecretPatch
{
    private static RedeemCode _lastInstance = null;

    [HarmonyPatch(typeof(RedeemCode), nameof(RedeemCode.OnEnable))]
    [HarmonyPostfix]
    public static void RedeemCode_OnEnable(RedeemCode __instance)
    {
        if (!EmotesPlugin.AchievementsEnabled) return;
        __instance.redeemCodeField.OnChange.AddListener(new Action(() =>
        {
            switch (__instance.redeemCodeField.text.ToLower())
            {
                case "gaster":
                    AchievementsManager.FindAchievement("Shattered Across Time And Space")?.Achievement.Unlock();
                    SceneChanger.ChangeScene("SplashIntro");
                    break;
                case "imsosorry":
                    AchievementsManager.FindAchievement("Omega Twerk")?.Achievement.Reset(true);
                    break;
            }
        }));
    }
}