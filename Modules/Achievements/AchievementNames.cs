using System.Collections.Generic;

namespace EmotesMod.Modules.Achievements;

public static class AchievementNames
{
    public const string ShatteredAcrossTimeAndSpace = "Shattered Across Time And Space";
    public const string OmegaTwerk = "Omega Twerk";
    public const string OneLastDance = "One Last Dance";
    public const string StillDancing = "I'm Still Dancing!";
    public const string Jarona = "Jarona!";
    public const string SoSadToSeeYouGo = "So Sad To See You Go";
    public const string OmegaSpin = "The World Keeps Revolving...";

    public static List<string> EmoteSpecificAchievementNames = new([
        ShatteredAcrossTimeAndSpace,
        OmegaSpin
    ]);
}