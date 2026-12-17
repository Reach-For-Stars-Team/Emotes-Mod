using System.Collections.Generic;
using HarmonyLib;

namespace EmotesMod.Patches;

[HarmonyPatch(typeof(PoolablePlayer), nameof(PoolablePlayer.SetBodyColor))]
public class PoolablePlayerPatch
{
    public static Dictionary<int, List<PoolablePlayer>> colorToPlayerMap = new();

    [HarmonyPostfix]
    public static void SetBodyColor(PoolablePlayer __instance)
    {
        if (!colorToPlayerMap.TryGetValue(__instance.cosmetics.ColorId, out var players))
        {
            players = new List<PoolablePlayer>();
            colorToPlayerMap.TryAdd(__instance.cosmetics.ColorId, players);
        }
        players.Add(__instance);
    }


    [HarmonyPatch(typeof(PoolablePlayer), nameof(PoolablePlayer.SetBodyColor))]
    [HarmonyPrefix]
    public static void SetBodyColorPrefix(PoolablePlayer __instance)
    {
        if (colorToPlayerMap.TryGetValue(__instance.cosmetics.ColorId, out var players))
        {
            players.Remove(__instance);
        }
    }


    [HarmonyPatch(typeof(ChatBubble), nameof(ChatBubble.SetText))]
    [HarmonyPostfix]
    public static void SetTextPrefix(ChatBubble __instance)
    {
        SetBodyColor(__instance.Player);
    }
    
    
    [HarmonyPatch(typeof(PlayerVoteArea), nameof(PlayerVoteArea.Start))]
    [HarmonyPostfix]
    public static void VoteAreaPrefix(PlayerVoteArea __instance)
    {
        SetBodyColor(__instance.PlayerIcon);
    }
}