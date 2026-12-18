using HarmonyLib;
using Rewired;
using Rewired.Data;

namespace EmotesMod.Patches;

[HarmonyPatch]
public class InputPatches
{
    public static InputAction OpenEmoteWheelBind;
    public static InputAction StopEmotingBind;
    public static InputAction PlayPrimaryEmote;

    [HarmonyPatch(typeof(InputManager_Base), nameof(InputManager_Base.Awake))]
    [HarmonyPrefix]
    public static void OnInit(InputManager_Base __instance)
    {
        OpenEmoteWheelBind = RegisterModBind(__instance.userData, "OpenEmoteWheel", "Open Emote Wheel", "Emotes Mod",
            KeyboardKeyCode.E);
        StopEmotingBind = RegisterModBind(__instance.userData, "CancelEmote", "Stop Emoting", "Emotes Mod",
            KeyboardKeyCode.X);
        PlayPrimaryEmote = RegisterModBind(__instance.userData, "PlayPrimaryEmote", "Play Primary Emoting",
            "Emotes Mod", KeyboardKeyCode.X);
    }

    public static InputAction RegisterModBind(UserData userData, string id, string name, string group,
        KeyboardKeyCode key, int category = 0, int elementIdentifierId = -1,
        InputActionType type = InputActionType.Button, ModifierKey[] modifiers = null)
    {
        userData.AddAction(category);
        var action = userData.GetAction(userData.actions.Count - 1)!;

        action.name = id;
        action.descriptiveName = group != null
            ? $"<b><size=70%>{Palette.CrewmateRoleHeaderDarkBlue.ToTextColor()}{group.ReplaceLineEndings(" ")}</color></size></b>\n{name}"
            : name;
        action.categoryId = category;
        action.type = type;
        action.userAssignable = true;

        var map = new ActionElementMap
        {
            _elementIdentifierId = elementIdentifierId,
            _actionId = action.id,
            _elementType = ControllerElementType.Button,
            _axisContribution = Pole.Positive,
            _keyboardKeyCode = key
        };

        if (modifiers != null)
        {
            if (modifiers.Length > 0) map._modifierKey1 = modifiers[0];
            if (modifiers.Length > 1) map._modifierKey2 = modifiers[1];
            if (modifiers.Length > 2) map._modifierKey3 = modifiers[2];
        }

        userData.keyboardMaps[0].actionElementMaps.Add(map);
        return action;
    }
}