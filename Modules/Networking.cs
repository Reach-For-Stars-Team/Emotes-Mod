using System.Linq;
using EmotesMod.Modules.Achievements;
using EmotesMod.Modules.Components;
using EmotesMod.Modules.ScriptableObjects;
using EmotesMod.Patches;
using Hazel;
using UnityEngine;

namespace EmotesMod.Modules;

public static class Networking
{
    public const byte PlayEmoteRpcCall = 99;
    public const byte StopEmoteRpcCall = 98;
    public const byte UpdatePointerRpcCall = 97;
    public static void RpcPlayEmote(this PlayerControl p, Emote emote)
    {
        if (!HudManagerPatches.CanOpenEmoteWheel()) return;
        if (p.AmOwner)
        {
            if (emote.name == "Twerk")
            {
                if (AchievementsCompat.IncrementAchievement(AchievementNames.OmegaTwerk))
                {
                    HudManager.Instance.ShowPopUp("You have been banned from twerking.");
                    return;
                }
            }

            if (ExileController.Instance &&
                ExileController.Instance.Player.ColorId == PlayerControl.LocalPlayer.cosmetics.ColorId)
            {
                AchievementsCompat.UnlockAchievement(AchievementNames.StillDancing);
            }
            
            if (emote.name.ToLower().Contains("crying"))
            {
                foreach (Collider2D collider2D in Physics2D.OverlapCircleAll(p.GetTruePosition(), p.MaxReportDistance,
                             Constants.PlayersOnlyMask))
                {
                    if (collider2D.tag == "DeadBody")
                    {
                        DeadBody component = collider2D.GetComponent<DeadBody>();
                        if (component)
                        {
                            AchievementsCompat.UnlockAchievement(AchievementNames.SoSadToSeeYouGo);
                        }
                    }
                }
            }

            if (emote.name.ToLower().Contains("flower(y)"))
            {
                AchievementsCompat.UnlockAchievement(AchievementNames.Jarona);
            }
        }
        
        var writer = AmongUsClient.Instance.StartRpcImmediately(p.NetId, PlayEmoteRpcCall,
            SendOption.Reliable);
        writer.Write(p.Data.PlayerId);
        writer.Write(emote.name);
        AmongUsClient.Instance.FinishRpcImmediately(writer);
        p.GetComponent<EmoteBehaviour>().PlayEmote(emote);
    }
    
    public static void HandlePlayEmote(MessageReader reader)
    {
        var playerId = reader.ReadByte();
        var emoteName = reader.ReadString();
        var player = PlayerControl.AllPlayerControls.ToArray().ToList().Find(x => x.PlayerId == playerId);
        var emote = EmotesModAssets.AllEmotes.Find(x => x.name == emoteName);
        if (player == null || emote == null) return;
        player.GetComponent<EmoteBehaviour>().PlayEmote(emote);
    }
    
    public static void RpcStopEmote(this PlayerControl p)
    {
        var writer = AmongUsClient.Instance.StartRpcImmediately(p.NetId, StopEmoteRpcCall,
            SendOption.Reliable);
        writer.Write(p.Data.PlayerId);
        AmongUsClient.Instance.FinishRpcImmediately(writer);
        p.GetComponent<EmoteBehaviour>().StopEmote();
    }
    
    public static void HandleStopEmote(MessageReader reader)
    {
        var playerId = reader.ReadByte();
        var player = PlayerControl.AllPlayerControls.ToArray().ToList().Find(x => x.PlayerId == playerId);
        if (player == null) return;
        player.GetComponent<EmoteBehaviour>().StopEmote();
    }
    
    public static void RpcUpdatePointer(this PlayerControl p, int angle)
    {
        var writer = AmongUsClient.Instance.StartRpcImmediately(p.NetId, UpdatePointerRpcCall,
            SendOption.Reliable);
        writer.Write(p.Data.PlayerId);
        writer.Write(angle);
        AmongUsClient.Instance.FinishRpcImmediately(writer);
        p.GetComponentInChildren<PointerFollowerBehaviour>().transform.localEulerAngles = new Vector3(0, 0, angle);
    }
    
    public static void HandleUpdatePointer(MessageReader reader)
    {
        var playerId = reader.ReadByte();
        var angle = reader.ReadInt32();
        var player = PlayerControl.AllPlayerControls.ToArray().ToList().Find(x => x.PlayerId == playerId);
        if (player == null) return;
        player.GetComponentInChildren<PointerFollowerBehaviour>().lastNetworkedAngle = angle;
    }
}