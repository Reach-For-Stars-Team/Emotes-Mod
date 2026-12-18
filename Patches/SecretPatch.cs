using System;
using System.Collections.Generic;
using EmotesMod.Modules.Achievements;
using HarmonyLib;
using TMPro;

namespace EmotesMod.Patches;

[HarmonyPatch]
public class SecretPatch
{
    public static RedeemCode LastInstance = null;

    private static readonly List<SecretCode> Codes = new([
        new SecretCode("legacyemotes", () => EmotesPlugin.Instance.LegacyEmotes.Value = true,
            "Legacy Emotes have been unlocked, have fun!"),
        new SecretCode("gaster", () =>
        {
            AchievementsCompat.UnlockAchievement(AchievementNames.ShatteredAcrossTimeAndSpace);
            SceneChanger.ChangeScene("SplashIntro");
        }, string.Empty),
        new SecretCode("nomoretwerking", () => AchievementsCompat.LockAchievement(AchievementNames.OmegaTwerk),
            "It seems you've learned your lesson..."),
        new SecretCode("omegaspin", () => AchievementsCompat.UnlockAchievement(AchievementNames.OmegaSpin),
            "Is the world revolving?"),
        new SecretCode("redointro", () => EmotesPlugin.Instance.HasFinishedIntroduction.Value = false,
            "Redoing Intro on next scene load...")
    ]);

    [HarmonyPatch(typeof(RedeemCode), nameof(RedeemCode.OnEnable))]
    [HarmonyPostfix]
    public static void RedeemCode_OnEnable(RedeemCode __instance)
    {
        __instance.redeemCodeField.OnChange.AddListener(new Action(() =>
        {
            foreach (var code in Codes)
                if (string.Equals(__instance.redeemCodeField.text, code.Code,
                        StringComparison.CurrentCultureIgnoreCase))
                {
                    if (code.IsAchievement && !EmotesPlugin.AchievementsEnabled) return;
                    code.Activate?.Invoke();
                    __instance.redeemCodeField.SetText(string.Empty);
                    var scale = __instance.redeemCodeField.transform.localScale.x;
                    __instance.StartCoroutine(Effects.ScaleIn(__instance.redeemCodeField.transform, scale + 0.2f, scale,
                        0.7f));
                    var text = __instance.redeemCodeField.transform.parent.GetChild(3).GetComponent<TextMeshPro>();
                    var oldText = text.text;
                    text.text = code.Message;
                    __instance.StartCoroutine(Effects.ActionAfterDelay(code.Message.Length / 20f,
                        new Action(() => text.text = oldText)));
                    return;
                }
        }));
    }

    public class SecretCode
    {
        public Action Activate;
        public string Code;
        public bool IsAchievement;
        public string Message;

        public SecretCode(string code, Action activate, string message)
        {
            Code = code;
            Activate = activate;
            Message = message;
        }
    }
}