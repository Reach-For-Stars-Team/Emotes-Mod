using System;
using EmotesMod.Patches;
using EmotesMod.Utilities;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using TMPro;
using UnityEngine;

namespace EmotesMod.Modules.Components
{
    public class EmoteCancelBehaviour(IntPtr ptr) : MonoBehaviour(ptr)
    {
        public Il2CppReferenceField<TextMeshProUGUI> infoText;
        public Il2CppReferenceField<GameObject> content;

        private void Start()
        {
            gameObject.FixTextFont();
        }

        public void OnClick()
        {
            PlayerControl.LocalPlayer.RpcStopEmote();
        }

        private void Update()
        {
            content.Value.SetActive(EmoteBehaviour.Local.IsEmoting);
            
            infoText.Value.text = $"Press <b>{InputPatches.StopEmotingBind.GetKeyText()}</b> to stop emoting.";
        }
    }
}