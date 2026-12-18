using EmotesMod.Modules;
using EmotesMod.Modules.Achievements;
using EmotesMod.Modules.Components;
using HarmonyLib;
using Hazel;
using UnityEngine;

namespace EmotesMod.Patches;

[HarmonyPatch]
public class PlayerControlPatches
{
    [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.Awake))]
    [HarmonyPostfix]
    public static void PlayerControl_Awake_Postfix(PlayerControl __instance)
    {
        var emoteBehaviour = __instance.gameObject.AddComponent<EmoteBehaviour>();
        emoteBehaviour.pc = __instance;
        __instance.MyPhysics.Animations.glowAnimator.gameObject.SetActive(false);

        var pointerFollower = new GameObject("PointerFollower");
        pointerFollower.transform.SetParent(__instance.gameObject.transform);
        pointerFollower.transform.localPosition = Vector3.zero;
        
        var rendObject = new GameObject("Renderer");
        rendObject.transform.SetParent(pointerFollower.transform);
        rendObject.transform.localPosition = new (1, 0, 0);
        
        var pointerFollowerBehaviour = pointerFollower.AddComponent<PointerFollowerBehaviour>();
        pointerFollowerBehaviour.pc = __instance;
        pointerFollowerBehaviour.spriteRenderer = rendObject.AddComponent<SpriteRenderer>();
        
        emoteBehaviour.pointerFollowerBehaviour = pointerFollowerBehaviour;
    }

    [HarmonyPatch(typeof(PlayerPhysics), nameof(PlayerPhysics.HandleAnimation))]
    [HarmonyPrefix]
    public static bool PlayerPhysics_Awake_Prefix(PlayerPhysics __instance)
    {
        var emoteBehaviour = __instance.GetComponent<EmoteBehaviour>();
        if (emoteBehaviour == null || emoteBehaviour.currentEmote == null) return true;
        if (emoteBehaviour.currentEmote.canMove.Value)
        {
            __instance.FlipX = __instance.Velocity.x <= 0;
            return false;
        }

        return true;
    }
    
    [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.HandleRpc))]
    [HarmonyPostfix]
    public static void PlayerControl_HandleRPC(NetworkedPlayerInfo __instance, byte callId, MessageReader reader)
    {
        switch (callId)
        {
            case Networking.PlayEmoteRpcCall:
                Networking.HandlePlayEmote(reader);
                break;
            case Networking.StopEmoteRpcCall:
                Networking.HandleStopEmote(reader);
                break;
            case Networking.UpdatePointerRpcCall:
                Networking.HandleUpdatePointer(reader);
                break;
        }
    }
    
    [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.Die))]
    [HarmonyPostfix]
    public static void PlayerControl_Die_Postfix(PlayerControl __instance)
    {
        var emoteBehaviour = __instance.gameObject.GetComponent<EmoteBehaviour>();
        if (__instance.AmOwner && emoteBehaviour.IsEmoting)
        {
            AchievementsCompat.UnlockAchievement(AchievementNames.OneLastDance);
        }
    }
    
    
    [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.OnGameEnd))]
    [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.OnGameStart))]
    [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.ResetForMeeting))]
    [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.Die))]
    public static void EndEmoting_Patches(PlayerControl __instance)
    {
        var emoteBehaviour = __instance.gameObject.GetComponent<EmoteBehaviour>();
        emoteBehaviour.StopEmote();
    }
}