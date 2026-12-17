using System.Collections.Generic;
using Rewired;
using TMPro;
using UnityEngine;

namespace EmotesMod.Utilities;

public static class TextUtilities
{
    public static void FixTextFont(this GameObject root)
    {
        var exampleText = AmongUsClient.Instance.PlayerPrefab.cosmetics.nameText;
        foreach (var text in root.GetComponentsInChildren<TextMeshProUGUI>())
        {
            text.font = exampleText.font;
            text.fontMaterial = exampleText.fontMaterial;
        }
    }
}