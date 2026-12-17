using System;
using BepInEx.Unity.IL2CPP;
using EmotesMod.Modules.Components;
using HarmonyLib;
using Rewired;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace EmotesMod.Patches;

[HarmonyPatch]
public class HudManagerPatches
{
    private static GameObject _emoteCanvas;

    public static GameObject EmoteCanvas
    {
        get
        {
            if (_emoteCanvas.IsDestroyedOrNull()) LazyInstantiateHud();

            return _emoteCanvas;
        }
    }

    public static bool CanOpenEmoteWheel()
    {
        return !PlayerControl.LocalPlayer.Data.IsDead && IntroCutscene.Instance == null;
    }

    [HarmonyPatch(typeof(HudManager), nameof(HudManager.Update))]
    [HarmonyPostfix]
    public static void HudManager_Update_Postfix(HudManager __instance)
    {
        var player = ReInput.players.GetPlayer(0);
        if (player.GetButtonDown(InputPatches.OpenEmoteWheelBind.id) && CanOpenEmoteWheel())
        {
            var wheel = EmoteCanvas.transform.GetChild(0).gameObject;
            wheel.SetActive(!wheel.activeSelf);
        }
        else if (player.GetButtonDown(InputPatches.StopEmotingBind.id))
            PlayerControl.LocalPlayer.RpcStopEmote();
        else if (player.GetButton(InputPatches.PlayPrimaryEmote.id))
        {
            for (int i = 0; i < EmotesModAssets.MaxItemsPerPage; i++)
            {
                if (!Enum.TryParse($"Alpha{i}", out KeyCode keyCodeAlpha)) continue;
                if (!Enum.TryParse($"Keypad{i}", out KeyCode keyCodeKeypad)) continue;
                if (Input.GetKeyDown(keyCodeAlpha) || Input.GetKeyDown(keyCodeKeypad))
                {
                    var emote = EmotesModAssets.GetEmoteGroups()[0][i];
                    if (emote == null) return;
                    PlayerControl.LocalPlayer.RpcPlayEmote(emote);
                }
            }
        }
    }

    [HarmonyPatch(typeof(HudManager), nameof(HudManager.Start))]
    [HarmonyPostfix]
    public static void HudManager_Start_Postfix(HudManager __instance)
    {
        __instance.StartCoroutine(Effects.ActionAfterDelay(0.1f, new Action(CreateButtonAndroid)));
    }

    private static void LazyInstantiateHud()
    {
        if (!_emoteCanvas.IsDestroyedOrNull()) return;

        _emoteCanvas = Object.Instantiate(EmotesModAssets.EmoteCanvas);
    }

    private static void CreateButtonAndroid()
    {
        var button = Object
            .Instantiate(HudManager.Instance.SettingsButton, HudManager.Instance.SettingsButton.transform.parent)
            .GetComponent<PassiveButton>();
        if (IL2CPPChainloader.Instance.Plugins.ContainsKey("auavengers.tou.mira"))
        {
            button.transform.SetParent(GameObject.Find("ExtraUiTopRight").transform);
        }
        button.gameObject.name = "EmoteButton";
        button.OnClick = new Button.ButtonClickedEvent();
        button.OnClick.AddListener(new Action(() =>
        {
            var wheel = EmoteCanvas.transform.GetChild(0).gameObject;
            wheel.SetActive(!wheel.activeSelf);
        }));
        button.activeSprites.GetComponent<SpriteRenderer>().sprite = EmotesModAssets.EmoteButtonHover;
        button.inactiveSprites.GetComponent<SpriteRenderer>().sprite = EmotesModAssets.EmoteButton;
        var aspectPosition = button.GetComponent<AspectPosition>();
        aspectPosition.DistanceFromEdge = new Vector3(0.45f, 1.35f, -400f);
        if (IL2CPPChainloader.Instance.Plugins.ContainsKey("mira.api"))
        {
            Object.Destroy(aspectPosition.gameObject);
        }
    }
}