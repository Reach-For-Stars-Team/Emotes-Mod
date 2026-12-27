using System;
using System.Collections;
using System.Linq;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using EmotesMod.Modules.Components.Introduction;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace EmotesMod.Patches;

[HarmonyPatch]
public class MainMenuManagerPatch
{
    [HarmonyPatch(typeof(MainMenuManager), nameof(MainMenuManager.Start))]
    [HarmonyPostfix]
    public static void MainMenuManager_Start(MainMenuManager __instance)
    {
        __instance.StartCoroutine(OnMainMenuInit(__instance).WrapToIl2Cpp());
    }

    private static IEnumerator OnMainMenuInit(MainMenuManager instance)
    {
        var message = string.Empty;
        var state = DownloadState.NotNeeded;
        yield return EmotesModAssets.CheckIfDownloadNeeded((s, msg) =>
        {
            message = msg;
            state = s;
        });
        while (!instance.finishStartup) yield return null;

        DisconnectPopup menu = null;
        Action restore = null;
        if (message != string.Empty || state != DownloadState.NotNeeded) 
        {
            menu = DisconnectPopup.Instance;
            var text = message != string.Empty ? message : "Emotes need to be downloaded, download now?";
            menu.ShowCustom(text);
            yield return null;
            menu.ShowCustom(text);
            //make the button start the update if clicked, and also if it isn't needed,we create a new button for cancelling
            if (state != DownloadState.NotNeeded)
            {
                restore = SetupButtons(instance, menu, state);
            }
        }
        while (menu && menu.gameObject.activeSelf) yield return null;
        restore?.Invoke();
        if (EmotesPlugin.Instance.HasFinishedIntroduction.Value) yield break;
        var gameObject = new GameObject("Introduction");
        Object.DontDestroyOnLoad(gameObject);
        gameObject.AddComponent<IntroductionScreen>().mainMenu = instance;
    }

    private static Action SetupButtons(MainMenuManager instance, DisconnectPopup menu, DownloadState state)
    {
        var all = menu.GetComponentsInChildren<PassiveButton>(true);
        var okay = all.First(b => b.name == "OkayButton");
        var close = all.FirstOrDefault(b => b.name == "CloseButton");
        var download = okay.gameObject;

        var closeWasActive = close != null && close.gameObject.activeSelf;
        if (close != null) close.gameObject.SetActive(false);

        var originalClick = okay.OnClick;
        var originalPosition = download.transform.localPosition;
        var label = download.GetComponentInChildren<TextMeshPro>(true);
        var originalText = label != null ? label.text : null;
        GameObject cancel = null;

        if (state == DownloadState.Optional)
        {
            cancel = Object.Instantiate(download, download.transform.parent);
            SetButton(cancel, "Cancel", () => menu.gameObject.SetActive(false));
            cancel.transform.localPosition += Vector3.right * 1.5f;
            download.transform.localPosition += Vector3.left * 1.5f;
        }

        SetButton(download, "Download", () =>
        {
            download.SetActive(false);
            if (cancel != null) cancel.SetActive(false);
            menu.ShowCustom("Downloading emotes...");

            instance.StartCoroutine(EmotesModAssets.DownloadBundle(success =>
            {
                try
                {
                    if (success) EmotesModAssets.Reload();
                }
                catch (Exception e)
                {
                    Debug.LogError($"Emote reload failed: {e}");
                    success = false;
                }

                menu.ShowCustom(success
                    ? "Download complete!"
                    : "Download failed, please try again later.");

                var position = download.transform.localPosition;
                if (cancel != null) position.x = (position.x + cancel.transform.localPosition.x) / 2f;
                download.transform.localPosition = position;

                download.SetActive(true);
                SetButton(download, "OK", () => menu.gameObject.SetActive(false));
            }).WrapToIl2Cpp());
        });

        return () =>
        {
            if (cancel != null) Object.Destroy(cancel);
            if (close != null) close.gameObject.SetActive(closeWasActive);
            if (label != null) label.text = originalText;
            okay.OnClick = originalClick;
            download.transform.localPosition = originalPosition;
            download.SetActive(true);
        };
    }

    private static void SetButton(GameObject button, string label, Action onClick)
    {
        var position = button.GetComponent<AspectPosition>();
        if (position != null) position.enabled = false;

        var text = button.GetComponentInChildren<TextMeshPro>(true);
        if (text != null)
        {
            var translator = text.GetComponent<TextTranslatorTMP>();
            if (translator != null) Object.Destroy(translator);
            text.text = label;
        }

        var clicked = new Button.ButtonClickedEvent();
        clicked.AddListener(onClick);

        var passive = button.GetComponent<PassiveButton>();
        if (passive != null) passive.OnClick = clicked;

        var behaviour = button.GetComponent<ButtonBehavior>();
        if (behaviour != null) behaviour.OnClick = clicked;
    }
}
