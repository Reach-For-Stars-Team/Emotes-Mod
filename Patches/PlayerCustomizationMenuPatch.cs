using System;
using System.Linq;
using EmotesMod.Modules.Components;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.ProBuilder;
using Object = UnityEngine.Object;

namespace EmotesMod.Patches;

[HarmonyPatch]
public class PlayerCustomizationMenuPatch
{
    [HarmonyPatch(typeof(PlayerCustomizationMenu), nameof(PlayerCustomizationMenu.Start))]
    [HarmonyPostfix]
    public static void PlayerCustomizationMenu_Start_Postfix(PlayerCustomizationMenu __instance)
    {
        var menu = Object.Instantiate(__instance.Tabs[0].Tab, __instance.Tabs[0].Tab.transform.parent, true);
        var text = menu.transform.GetChild(0).GetComponent<TextMeshPro>();
        var colorTab = __instance.transform.FindChild("Header/Tabs/HatsTab");
        var buttonParent = Object.Instantiate(colorTab, colorTab.transform.parent, true);
        var button = buttonParent.GetChild(0).GetChild(1).GetComponent<PassiveButton>();
        buttonParent.transform.localPosition = new Vector3(4, 0f, -5f);
        button.OnClick.AddListener(new Action(() =>
        {
            
            __instance.OpenTab(menu);
        }));
        
        text.text = "EMOTES";
        Object.Destroy(text.GetComponent<TextTranslatorTMP>());
        menu.enabled = false;
        Object.Instantiate(EmotesModAssets.EmoteCanvasInventory, menu.transform);
        var emotesButton = new TabButton()
        {
            Button = button.GetComponent<SpriteRenderer>(),
            Tab = menu,
            tabText = text
        };
        
        var icon = button.transform.parent.GetChild(0).GetComponent<SpriteRenderer>();
        icon.sprite = EmotesModAssets.EmoteTabIcon;
        icon.transform.localScale = Vector3.one * 0.5f;
        __instance.Tabs =  __instance.Tabs.Add(emotesButton).ToArray();
        menu.gameObject.AddComponent<EmotesTab>().menu = __instance;
        menu.gameObject.SetActive(false);
    }
}