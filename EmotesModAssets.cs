using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Cpp2IL.Core.Extensions;
using EmotesMod.Modules.ScriptableObjects;
using Il2CppInterop.Runtime;
using UnityEngine;
using Object = UnityEngine.Object;

namespace EmotesMod;

public static class EmotesModAssets
{
    public const int PagesCount = 3;
    public const int MaxItemsPerPage = 8;
    public static Sprite EmoteTabIcon;
    public static AssetBundle Bundle;
    public static GameObject EmoteCanvas;
    public static GameObject EmoteCanvasInventory;
    public static Sprite EmoteButton;
    public static Sprite EmoteButtonHover;
    public static Sprite Circle;
    public static List<Emote> AllEmotes = new();

    public static List<List<Emote>> GetEmoteGroups()
    {
        var emoteGroups = new List<List<Emote>>();

        var pages = EmotesPlugin.Instance.EmotesPageConfig.Value.Split('\n').Take(PagesCount);
        foreach (var pageLine in pages)
        {
            var names = pageLine.Split(';').ToList();
            
            if (names.Count > 0 && names[^1] == "")
                names.RemoveAt(names.Count - 1);

            var group = new List<Emote>();
            foreach (var name in names.Take(MaxItemsPerPage))
            {
                var emote = AllEmotes.Find(x => x != null && x.name == name);
                if (!EmotesPlugin.Instance.LegacyEmotes.Value && emote.isLegacy) continue;
                group.Add(string.IsNullOrEmpty(name)
                    ? null
                    : emote);
            }
            emoteGroups.Add(group);
        }

        return emoteGroups;
    }

    public static void Initialize()
    {
        string plat = "win";
        if (OperatingSystem.IsAndroid()) plat = "android";
        if (OperatingSystem.IsIOS()) plat = "ios";
        var fs = Assembly.GetAssembly(typeof(EmotesPlugin))?.GetManifestResourceStream($"EmotesMod.Resources.emotes-{plat}.bundle");
        Bundle = AssetBundle.LoadFromMemory(fs.ReadBytes());
        EmoteCanvas = Bundle.LoadAsset<GameObject>("EmoteCanvas.prefab")?.DontUnload();
        EmoteCanvasInventory = Bundle.LoadAsset<GameObject>("EmoteCanvas_Inventory.prefab")?.DontUnload();
        EmoteTabIcon = Bundle.LoadSprite("TabIcon")?.DontUnload();
        EmoteButton = Bundle.LoadSprite("EmoteButton")?.DontUnload();
        Circle = Bundle.LoadSprite("Circle")?.DontUnload();
        EmoteButtonHover = Bundle.LoadSprite("EmoteButtonHover")?.DontUnload();
        
        foreach (var obj in Bundle.LoadAllAssets(Il2CppType.Of<Emote>()))
        {
            var e = obj.TryCast<Emote>();
            if (e != null)
            {
                AllEmotes.Add(e.DontUnload());
            }
        }
        
        foreach (var obj in Bundle.LoadAllAssets(Il2CppType.Of<Texture2D>()))
        {
            var tex = obj.TryCast<Texture2D>();
            if (tex != null)
            {
                tex.filterMode = FilterMode.Point;
            }
        }
        
        string defaultConfig = string.Empty;
        int c = 0;
        var emotePool = new List<Emote>(AllEmotes);
        if (!EmotesPlugin.Instance.LegacyEmotes.Value) emotePool = emotePool.Where(x => !x.isLegacy).ToList();
        emotePool = emotePool.Where(x => !x.isAchievementLocked).ToList();
        foreach (var emote in emotePool.Take(MaxItemsPerPage * PagesCount))
        {
            defaultConfig += emote.name + ";";
            c++;
            if (c >= MaxItemsPerPage)
            {
                defaultConfig += '\n';
                c = 0;
            }
        }
        EmotesPlugin.Instance.EmotesPageConfig = EmotesPlugin.Instance.Config.Bind("Data", "Emote wheel configuration", defaultConfig);
    }

    private static T LoadAsset<T>(this AssetBundle assetBundle, string assetName) where T : Object
    {
        return assetBundle.LoadAsset(assetName).TryCast<T>();
    }
    
    
    private static Sprite LoadSprite(this AssetBundle assetBundle, string assetName)
    {
        var tex = assetBundle.LoadAsset<Texture2D>(assetName);
        var sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.one * 0.5f);
        return sprite;
    }

    private static T DontUnload<T>(this T obj) where T : Object
    {
        obj.hideFlags = HideFlags.DontUnloadUnusedAsset;
        return obj;
    }
}