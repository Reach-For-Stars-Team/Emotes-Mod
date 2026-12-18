using System;
using UnityEngine;

namespace EmotesMod.Modules.Components;

public class EmotesTab(IntPtr ptr) : MonoBehaviour(ptr)
{
    public PlayerCustomizationMenu menu;
    private bool equipButtonState;
    private bool equippedTextState;

    public void OnEnable()
    {
        if (menu == null) return;
        StartCoroutine(Effects.ActionAfterDelay(0.05f, new Action(() =>
        {
            equipButtonState = menu.equipButton.active;
            equippedTextState = menu.equippedText.active;
            menu.PreviewArea.gameObject.SetActive(false);
            menu.equipButton.SetActive(false);
            menu.equippedText.gameObject.SetActive(false);
            menu.equipButton.SetActive(false);
        })));
    }

    public void OnDisable()
    {
        if (menu == null) return;
        menu.StartCoroutine(Effects.ActionAfterDelay(0.05f, new Action(() =>
        {
            menu.PreviewArea.gameObject.SetActive(true);
            menu.equipButton.SetActive(equipButtonState);
            menu.equippedText.gameObject.SetActive(equippedTextState);
            menu.equipButton.SetActive(true);
        })));
    }
}