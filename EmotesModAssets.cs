using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using EmotesMod.Modules.ScriptableObjects;
using Il2CppInterop.Runtime;
using UnityEngine;
using UnityEngine.Networking;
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

    const string BaseUrl =
        "https://raw.githubusercontent.com/Reach-For-Stars-Team/Emotes-Mod-Bundles/refs/heads/main/";
    const string VersionUrl = BaseUrl + "manifest.json";

    public static string BundleUrl => BaseUrl + GetFileName();

    public static Manifest manifest { get; private set; } = new();

    public static string DirectoryPath => Path.Combine(
        OperatingSystem.IsAndroid() || OperatingSystem.IsIOS()
            ? Environment.GetEnvironmentVariable("STAR_DATA_PATH")
            : BepInEx.Paths.PluginsPath,
        "EmotesMod");

    public static string GetFileName()
    {
        var plat = "win";
        if (OperatingSystem.IsAndroid()) plat = "android";
        if (OperatingSystem.IsIOS()) plat = "ios";
        return $"emotes-{plat}.bundle";
    }

    public static string GetFilePath() => Path.Combine(DirectoryPath, GetFileName());

    public static IEnumerator CheckIfDownloadNeeded(Action<DownloadState, string> callback)
    {
        if (!Directory.Exists(DirectoryPath))
        {
            // Directory not initialized yet
            Directory.CreateDirectory(DirectoryPath);
        }

        //Check for updates
        var request = UnityWebRequest.Get(VersionUrl);
        yield return request.SendWebRequest();

        var success = request.result == UnityWebRequest.Result.Success;
        var text = success ? request.downloadHandler.text : null;
        request.Dispose();

        //Error
        if (!success)
        {
            callback(DownloadState.NotNeeded, "Something went wrong while looking for updates");
            yield break;
        }
        manifest = JsonSerializer.Deserialize<Manifest>(text) ?? manifest;
        var missing = !File.Exists(GetFilePath());
        //Mod version doesn't match
        if (missing || manifest.BundleVersion > EmotesPlugin.BundleVersion.Value)
        {
            if (manifest.TargetModVersion != EmotesPlugin.Version)
            {
                callback(DownloadState.NotNeeded, "New emotes are available for download, but your mod version is outdated!\nPlease update!");
                yield break;
            }

            //File not present
            if (missing) callback(DownloadState.Required, "Emotes need to be downloaded separately, download now?");
            else callback(DownloadState.Optional, "New emotes are available! download now?");
            yield break;
        }
        callback(DownloadState.NotNeeded, string.Empty);
    }

    public static IEnumerator DownloadBundle(Action<bool> callback)
    {
        var request = UnityWebRequest.Get(BundleUrl);
        request.timeout = 60;
        yield return request.SendWebRequest();

        var success = request.result == UnityWebRequest.Result.Success;
        var data = success ? request.downloadHandler.data : null;
        request.Dispose();

        //Error
        if (!success)
        {
            callback(false);
            yield break;
        }

        try
        {
            File.WriteAllBytes(GetFilePath(), data);
            EmotesPlugin.BundleVersion.Value = manifest.BundleVersion;
        }
        catch (Exception e)
        {
            Debug.LogError($"Could not save emote bundle: {e}");
            success = false;
        }
        callback(success);
    }

    public static void Reload()
    {
        if (Bundle != null)
        {
            Bundle.Unload(true);
            Bundle = null;
            AllEmotes.Clear();
        }
        Initialize();
    }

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
                if (emote != null && emote.isLegacy && !EmotesPlugin.Instance.LegacyEmotes.Value) continue;
                group.Add(emote);
            }

            emoteGroups.Add(group);
        }

        return emoteGroups;
    }

    public static void Initialize()
    {
        if (Bundle != null || !File.Exists(GetFilePath())) return;

        Bundle = AssetBundle.LoadFromMemory(File.ReadAllBytes(GetFilePath()));
        if (Bundle == null)
        {
            Debug.LogWarning("Emote bundle is broken, deleting it");
            File.Delete(GetFilePath());
            return;
        }

        EmoteCanvas = Bundle.LoadAsset<GameObject>("EmoteCanvas.prefab")?.DontUnload();
        EmoteCanvasInventory = Bundle.LoadAsset<GameObject>("EmoteCanvas_Inventory.prefab")?.DontUnload();
        EmoteTabIcon = Bundle.LoadSprite("TabIcon")?.DontUnload();
        EmoteButton = Bundle.LoadSprite("EmoteButton")?.DontUnload();
        Circle = Bundle.LoadSprite("Circle")?.DontUnload();
        EmoteButtonHover = Bundle.LoadSprite("EmoteButtonHover")?.DontUnload();

        foreach (var obj in Bundle.LoadAllAssets(Il2CppType.Of<Emote>()))
        {
            var e = obj.TryCast<Emote>();
            if (e != null) AllEmotes.Add(e.DontUnload());
        }

        foreach (var obj in Bundle.LoadAllAssets(Il2CppType.Of<Texture2D>()))
        {
            var tex = obj.TryCast<Texture2D>();
            if (tex != null) tex.filterMode = FilterMode.Point;
        }

        var defaultConfig = string.Empty;
        var c = 0;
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

        EmotesPlugin.Instance.EmotesPageConfig =
            EmotesPlugin.Instance.Config.Bind("Data", "Emote wheel configuration", defaultConfig);
    }

    private static T LoadAsset<T>(this AssetBundle assetBundle, string assetName) where T : Object
    {
        return assetBundle.LoadAsset(assetName).TryCast<T>();
    }

    private static Sprite LoadSprite(this AssetBundle assetBundle, string assetName)
    {
        var tex = assetBundle.LoadAsset<Texture2D>(assetName);
        return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.one * 0.5f);
    }

    private static T DontUnload<T>(this T obj) where T : Object
    {
        obj.hideFlags = HideFlags.DontUnloadUnusedAsset;
        return obj;
    }
}

public enum DownloadState
{
    NotNeeded,
    Optional,
    Required
}

public class Manifest
{
    public string TargetModVersion { get; set; }
    public int BundleVersion { get; set; }
}
