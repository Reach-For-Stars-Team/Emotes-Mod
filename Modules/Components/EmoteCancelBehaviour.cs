using System;
using EmotesMod.Patches;
using EmotesMod.Utilities;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using TMPro;
using UnityEngine;

namespace EmotesMod.Modules.Components;

public class EmoteCancelBehaviour(IntPtr ptr) : MonoBehaviour(ptr)
{
    public Il2CppReferenceField<GameObject> content;
    public Il2CppReferenceField<TextMeshProUGUI> infoText;

    private void Start()
    {
        gameObject.FixTextFont();
    }

    private void Update()
    {
        content.Value.SetActive(EmoteBehaviour.Local.IsEmoting);

        infoText.Value.text = $"Press <b>{InputPatches.StopEmotingBind.GetKeyText()}</b> to stop emoting.";
    }

    public void OnClick()
    {
        PlayerControl.LocalPlayer.RpcStopEmote();
    }
}