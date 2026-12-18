using System;
using BepInEx.Unity.IL2CPP;
using EmotesMod.Modules;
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
    public static bool EmoteWheelExists => _emoteCanvas != null;
    public static PassiveButton EmoteButton;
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
        return PlayerControl.LocalPlayer && !PlayerControl.LocalPlayer.Data.IsDead;
    }

    [HarmonyPatch(typeof(HudManager), nameof(HudManager.Update))]
    [HarmonyPostfix]
    public static void HudManager_Update_Postfix(HudManager __instance)
    {
        if (!CanOpenEmoteWheel()) return;
        var player = ReInput.players.GetPlayer(0);
        if (player.GetButtonDown(InputPatches.OpenEmoteWheelBind.id))
        {
            ToggleWheel();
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
    
    private static void ToggleWheel()
    {
        bool firstTime = _emoteCanvas.IsDestroyedOrNull();
        var wheel = EmoteCanvas.transform.GetChild(0).gameObject;
        if (firstTime) { wheel.SetActive(false); wheel.SetActive(true); return; }
        wheel.SetActive(!wheel.activeSelf);
    }

    [HarmonyPatch(typeof(HudManager), nameof(HudManager.Start))]
    [HarmonyPostfix]
    public static void HudManager_Start_Postfix(HudManager __instance)
    {
        if (EmoteButton != null) return;
        CreateButtonAndroid();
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
            if (!CanOpenEmoteWheel()) return;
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
        EmoteButton = button;
    }
}