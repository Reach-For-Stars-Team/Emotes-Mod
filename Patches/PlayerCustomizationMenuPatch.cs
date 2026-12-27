using System;
using System.Linq;
using EmotesMod.Modules.Components;
using HarmonyLib;
using Rewired;
using TMPro;
using UnityEngine;
using UnityEngine.ProBuilder;
using Object = UnityEngine.Object;

namespace EmotesMod.Patches;

[HarmonyPatch]
public class PlayerCustomizationMenuPatch
{
    private static PlayerCustomizationMenu _lastInstance;

    [HarmonyPatch(typeof(PlayerCustomizationMenu), nameof(PlayerCustomizationMenu.Start))]
    [HarmonyPostfix]
    public static void PlayerCustomizationMenu_Start_Postfix(PlayerCustomizationMenu __instance)
    {
        if (_lastInstance == __instance) return;
        var menu = Object.Instantiate(__instance.Tabs[0].Tab, __instance.Tabs[0].Tab.transform.parent, true);
        var text = menu.transform.GetChild(0).GetComponent<TextMeshPro>();
        var colorTab = __instance.transform.FindChild("Header/Tabs/HatsTab");
        var buttonParent = Object.Instantiate(colorTab, colorTab.transform.parent, true);
        var button = buttonParent.GetChild(0).GetChild(1).GetComponent<PassiveButton>();
        buttonParent.transform.position = __instance.Tabs.Last().Button.transform.position + 
            (__instance.Tabs[1].Button.transform.position - __instance.Tabs[0].Button.transform.position);
        button.OnClick.AddListener(new Action(() => { __instance.OpenTab(menu); }));

        text.text = "EMOTES";
        Object.Destroy(text.GetComponent<TextTranslatorTMP>());
        menu.enabled = false;
        Object.Instantiate(EmotesModAssets.EmoteCanvasInventory, menu.transform);
        var emotesButton = new TabButton
        {
            Button = button.GetComponent<SpriteRenderer>(),
            Tab = menu,
            tabText = text
        };

        var icon = button.transform.parent.GetChild(0).GetComponent<SpriteRenderer>();
        icon.sprite = EmotesModAssets.EmoteTabIcon;
        icon.transform.localScale = Vector3.one * 0.5f;
        __instance.Tabs = __instance.Tabs.Add(emotesButton).ToArray();
        menu.gameObject.AddComponent<EmotesTab>().menu = __instance;
        menu.gameObject.SetActive(false);
        _lastInstance = __instance;
    }

    [HarmonyPatch(typeof(PlayerCustomizationMenu), nameof(PlayerCustomizationMenu.Update))]
    [HarmonyPrefix]
    public static bool PlayerCustomizationMenu_Update_Prefix(PlayerCustomizationMenu __instance)
    {
        if (TutorialManager.InstanceExists)
        {
            if (ControllerManager.Instance.CurrentUiState.MenuName != __instance.name)
                return false;
            var player = ReInput.players.GetPlayer(0);
            if (__instance.selectedTab > 0 && player.GetButtonDown(35))
            {
                --__instance.selectedTab;
                SoundManager.Instance.PlaySound(__instance.swapTabSound, false);
                __instance.OpenTab(__instance.Tabs[__instance.selectedTab].Tab);
            }

            if (__instance.selectedTab < __instance.Tabs.Length - 1 && player.GetButtonDown(34))
            {
                ++__instance.selectedTab;
                SoundManager.Instance.PlaySound(__instance.swapTabSound, false);
                __instance.OpenTab(__instance.Tabs[__instance.selectedTab].Tab);
            }

            var flag = !__instance.Tabs[__instance.selectedTab].Tab.IsSelectedItemEquipped();
            __instance.equipButton.SetActive(flag && !__instance.cubeTabSelected);
            __instance.equippedText.SetActive(!flag && !__instance.cubeTabSelected);
            __instance.AprilFoolText.SetActive(false);
            var currentProdId = __instance.Tabs[__instance.selectedTab].Tab.GetCurrentProdID();
            if (!string.IsNullOrEmpty(currentProdId) &&
                (!DestroyableSingleton<HatManager>.Instance.CheckLongModeValidCosmetic(currentProdId,
                     __instance.PreviewArea.GetIgnoreLongMode()) ||
                 (AprilFoolsMode.ShouldClassicMode() && __instance.selectedTab == 2)))
            {
                __instance.equipButton.SetActive(false);
                __instance.equippedText.SetActive(false);
                __instance.AprilFoolText.SetActive(true);
            }

            if ((flag || __instance.cubeTabSelected) && player.GetButtonDown(11))
                __instance.ClickEquip();
            if (!player.GetButtonDown(29) || !__instance.cubeTabSelected)
                return false;
            __instance.ViewCube();
            return false;
        }

        return true;
    }
}
