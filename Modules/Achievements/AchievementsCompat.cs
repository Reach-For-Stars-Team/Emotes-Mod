using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AchievementsAPI.API;
using EmotesMod.Modules.ScriptableObjects;
using UnityEngine;

namespace EmotesMod.Modules.Achievements;

internal static class AchievementsCompat
{
    private static readonly Dictionary<string, string> Ids = new();

    private static string NameToId(string key)
    {
        if (Ids.TryGetValue(key, out var id)) return id;
        EmotesPlugin.Instance.Log.LogWarning($"[Ach] No stored ID for key '{key}', falling back to the key itself");
        return key;
    }

    private static void Add(SoftAchievementsTab tab, string key, RuntimeAchievement achievement)
    {
        Ids[key] = achievement.Id;
        tab.RegisterAchievement(achievement);
        EmotesPlugin.Instance.Log.LogInfo($"[Ach] Registered '{key}' -> '{achievement.Id}'");
    }
    
    private static void Add(SoftAchievementsTab tab, string key, RuntimeCountAchievement achievement)
    {
        Ids[key] = achievement.Id;
        tab.RegisterAchievement(achievement);
        EmotesPlugin.Instance.Log.LogInfo($"[Ach] Registered '{key}' -> '{achievement.Id}'");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void Initialize()
    {
        var asm = typeof(AchievementsCompat).Assembly;
        var tab = new SoftAchievementsTab("Additional Emotes", Color.red, EmotesModAssets.EmoteTabIcon,
            null, modName: "Emotes Mod", () => EmotesModAssets.EmoteTabIcon);

        Add(tab, AchievementNames.ShatteredAcrossTimeAndSpace,
            new RuntimeAchievement(AchievementNames.ShatteredAcrossTimeAndSpace, "✡︎⚐︎🕆︎ 😐︎☠︎⚐︎🕈︎ 🕈︎☟︎✌︎❄︎ ✡︎⚐︎🕆︎ 👎︎✋︎👎︎ 🖳︎✆︎",
                icon: EmotesModAssets.EmoteTabIcon, 666, true, tags: ["WD"], assembly: asm));

        Add(tab, AchievementNames.OmegaTwerk,
            new RuntimeCountAchievement(AchievementNames.OmegaTwerk, "You need serious help.",
                icon: EmotesModAssets.EmoteTabIcon, 0, tags: ["SNARE"], requiredValue: 100, assembly: asm));

        Add(tab, AchievementNames.OneLastDance,
            new RuntimeAchievement(AchievementNames.OneLastDance, "Get Killed While Emoting.",
                icon: EmotesModAssets.EmoteTabIcon, assembly: asm));

        Add(tab, AchievementNames.StillDancing,
            new RuntimeAchievement(AchievementNames.StillDancing, "Emote While Being Ejected.",
                icon: EmotesModAssets.EmoteTabIcon, assembly: asm));

        Add(tab, AchievementNames.SoSadToSeeYouGo,
            new RuntimeAchievement(AchievementNames.SoSadToSeeYouGo, "Cry on a dead body.",
                icon: EmotesModAssets.EmoteTabIcon, assembly: asm));
        
        Add(tab, AchievementNames.Jarona,
            new RuntimeAchievement(AchievementNames.Jarona, "Use the Golden Flower emote",
                icon: EmotesModAssets.EmoteTabIcon, assembly: asm));
        
        Add(tab, AchievementNames.OmegaSpin,
            new RuntimeAchievement(AchievementNames.OmegaSpin, "Unlock the Omega Spin emote.",
                icon: EmotesModAssets.EmoteTabIcon, assembly: asm));

        AchievementsManager.RegisterTab(tab);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool IsLocked(Emote emote)
    {
        if (!emote.isAchievementLocked) return false;
        return EmotesPlugin.AchievementsEnabled ? IsLockedInternal(emote) : true;
    }
    
    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static bool IsLockedInternal(Emote emote)
    {
        var ach = AchievementsManager.FindAchievement(NameToId(AchievementNames.EmoteSpecificAchievementNames[emote.achievementId.Value]))?.Achievement;
        return ach is not { Unlocked: true };
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool IsUnlocked(Emote emote)
    {
        if (!emote.isAchievementLocked) return true; 
        return !IsLocked(emote);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void UnlockAchievement(string key)
    {
        if (EmotesPlugin.AchievementsEnabled) UnlockAchievementInternal(key);
    }
    
    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static void UnlockAchievementInternal(string key)
    {
        var x = AchievementsManager.FindAchievement(NameToId(key));
        if (x == null)
        {
            EmotesPlugin.Instance.Log.LogWarning($"[Ach] Unlock failed, '{key}' not found");
            return;
        }
        x.Value.Achievement.Unlock();
        EmotesPlugin.Instance.Log.LogWarning($"[Ach] Unlocked achievement '{key}'");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool IncrementAchievement(string key)
    {
        return EmotesPlugin.AchievementsEnabled ? IncrementAchievementInternal(key) : false;
    }
    
    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static bool IncrementAchievementInternal(string key)
    {
        var found = AchievementsManager.FindAchievement(NameToId(key));
        var ach = found?.Achievement as RuntimeCountAchievement;
        if (ach == null)
            EmotesPlugin.Instance.Log.LogWarning($"[Ach] Increment failed, '{key}' not found or not a count achievement");
        ach?.Increment(1, false);
        return ach is { Unlocked: true };
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void LockAchievement(string name)
    {
        if (EmotesPlugin.AchievementsEnabled) LockAchievementInternal(name);
    }
    
    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static void LockAchievementInternal(string key)
    {
        var x = AchievementsManager.FindAchievement(NameToId(key));
        if (x == null)
        {
            EmotesPlugin.Instance.Log.LogWarning($"[Ach] Unlock failed, '{key}' not found");
            return;
        }

        x.Value.Achievement.Unlocked = false;
        EmotesPlugin.Instance.Log.LogWarning($"[Ach] Locked achievement '{key}'");
    }
}