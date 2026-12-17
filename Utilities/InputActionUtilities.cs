using System.Collections.Generic;
using Rewired;

namespace EmotesMod.Utilities;

public static class InputActionUtilities
{
    public static string GetKeyText(this InputAction action)
    {
        var player = ReInput.players.GetPlayer(0);
        if (action == null) return "?";

        // (controllerType, actionId, skipDisabledMaps)
        var aem = player.controllers.maps.GetFirstElementMapWithAction(
            ControllerType.Keyboard, action.id, true);
        if (aem == null) return "Unbound";

        var parts = new List<string>();
        if (aem.modifierKey1 != ModifierKey.None) parts.Add(aem.modifierKey1.ToString());
        if (aem.modifierKey2 != ModifierKey.None) parts.Add(aem.modifierKey2.ToString());
        if (aem.modifierKey3 != ModifierKey.None) parts.Add(aem.modifierKey3.ToString());
        parts.Add(aem.elementIdentifierName);
        return string.Join(" + ", parts);
    }
}