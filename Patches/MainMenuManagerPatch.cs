using System;
using System.Collections;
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
        if (message != string.Empty || state != DownloadState.NotNeeded) 
        {
            menu = Object.Instantiate(DisconnectPopup.Instance, null, true);
            menu.ShowCustom(message != string.Empty ? message : "Emotes need to be downloaded, download now?");
            //make the button start the update if clicked, and also if it isn't needed,we create a new button for cancelling
            if (state != DownloadState.NotNeeded) SetupButtons(instance, menu, state);
        }
        while (menu && menu.gameObject.activeSelf) yield return null;
        if (EmotesPlugin.Instance.HasFinishedIntroduction.Value) yield break;
        var gameObject = new GameObject("Introduction");
        Object.DontDestroyOnLoad(gameObject);
        gameObject.AddComponent<IntroductionScreen>().mainMenu = instance;
    }

    private static void SetupButtons(MainMenuManager instance, DisconnectPopup menu, DownloadState state)
    {
        var download = menu.GetComponentInChildren<PassiveButton>(true);
        PassiveButton cancel = null;

        if (state == DownloadState.Optional)
        {
            cancel = Object.Instantiate(download, download.transform.parent);
            SetButton(cancel, "Cancel", () => Object.Destroy(menu.gameObject));
            cancel.transform.localPosition += Vector3.right * 1.2f;
            download.transform.localPosition += Vector3.left * 1.2f;
        }

        SetButton(download, "Download", () =>
        {
            download.gameObject.SetActive(false);
            if (cancel != null) cancel.gameObject.SetActive(false);
            menu.ShowCustom("Downloading emotes...");

            instance.StartCoroutine(EmotesModAssets.DownloadBundle(success =>
            {
                if (success) EmotesModAssets.Reload();

                menu.ShowCustom(success
                    ? "Download complete!"
                    : "Download failed, please try again later.");

                var position = download.transform.localPosition;
                if (cancel != null) position.x = (position.x + cancel.transform.localPosition.x) / 2f;
                download.transform.localPosition = position;

                download.gameObject.SetActive(true);
                SetButton(download, "OK", () => Object.Destroy(menu.gameObject));
            }).WrapToIl2Cpp());
        });
    }

    private static void SetButton(PassiveButton button, string label, Action onClick)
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

        button.OnClick = new Button.ButtonClickedEvent();
        button.OnClick.AddListener(onClick);
    }
}
