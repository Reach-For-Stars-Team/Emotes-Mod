using UnityEngine;
using TMPro;

namespace EmotesMod.Patches;

[HarmonyPatch(typeof(ChatController))]
public class ChatControllerPatches
{
    [HarmonyPatch(nameof(ChatController.AddChat))]
    [HarmonyPrefix]
    public static bool ChatController_AddChat_Prefix(ChatController __instance, ref PlayerControl sourcePlayer)
    {
        if (LobbyBehaviour.Instance) return true;
        
        return Vector2.Distance(PlayerControl.LocalPlayer.GetTruePosition(), sourcePlayer.GetTruePosition()) <=
               2.5f;
    }
    public static TextMeshPro Text;

    [HarmonyPatch(nameof(ChatController.Awake))]
    [HarmonyPostfix]
    public static void StartPostfix()
    {
        Text = Object.Instantiate(HudManager.Instance.UseButton.buttonLabelText, instance.chatScreen.transform);
        Text.color = Color.white;
        Text.alignment = TextAlignmentOptions.MidlineLeft;
        Text.fontSizeMax = 4f;
        Text.fontSizeMin = 2f;
        Text.overflowMode = TextOverflowModes.Overflow;
        Text.transform.localPosition = new Vector3(-6.1f, -0.3f, -490f);
        Text.GetComponent<TextTranslatorTMP>().enabled = false;
        Text.text = "Default Chat";
    }

    [HarmonyPatch(nameof(ChatController.Update))]
    [HarmonyPostfix]
    public static void Update()
    {
        if (!Text) return;

        string t = "Contact:";
        int i = 0;
        foreach (var player in PlayerControl.AllPlayerControls)
        {
            if (Vector2.Distance(PlayerControl.LocalPlayer.GetTruePosition(), player.GetTruePosition()) <=
               2.5f)
            {
                t += $" {player.Data.PlayerName},";
                i++;
            }
        }
        if (i == 0) t = "Unable to contact players.";
        else t = t.TrimEnd(",");

        Text.text = t;
    }
}
