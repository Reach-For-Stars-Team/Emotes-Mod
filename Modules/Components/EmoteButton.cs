using System;
using AchievementsAPI.API;
using AmongUs.Data;
using EmotesMod.Modules.ScriptableObjects;
using EmotesMod.Utilities;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace EmotesMod.Modules.Components
{
    public class EmoteButton : MonoBehaviour
    {
        public Il2CppReferenceField<TextMeshProUGUI> nameText;
        public Il2CppReferenceField<Button> button;
        public Il2CppReferenceField<GameObject> numberIndicatorObject;
        public Il2CppReferenceField<TextMeshProUGUI> numberText;
        public Emote Emote { get; private set; }
        public EmoteButton(IntPtr ptr) : base(ptr)
        {
        }

        public void OnClick()
        {
            PlayerControl.LocalPlayer?.RpcPlayEmote(Emote);
            transform.parent.parent.gameObject.SetActive(false);
        }

        public void Initialize(Emote emote, int index = -1)
        {
            if (emote == null)
            {
                Destroy(gameObject);
                return;
            }
            Emote = emote;
            nameText.Value?.text = emote.name;
            button.Value?.colors = colorBlock;
            button.Value?.transition = Selectable.Transition.ColorTint;
            if (index != -1) nameText.Value?.text += $" ({index})";
            var image = GetComponentInChildren<Image>();
            image.sprite = emote.emoteIcon.Value;
            image.preserveAspect = true;
            if (!emote.pointerSprite.Value) image.material = new Material(HatManager.Instance.PlayerMaterial);
            else
            {
                if (emote.pointerUsesPlayerColor) image.material = HatManager.Instance.PlayerMaterial;
            }
            PlayerMaterial.SetColors(DataManager.Player.Customization.colorID, image.material);
            image.sprite = emote.emoteIcon.Value;
            button.Value?.image.sprite = emote.emoteIcon.Value;
            gameObject.FixTextFont();
        }

        private static readonly ColorBlock colorBlock = new()
        {
            normalColor = new Color(1f, 1f, 1f, .5f),
            highlightedColor = Color.white,
            pressedColor = Color.white,
            selectedColor = Color.white,
            disabledColor = new Color(0.3f, 0.3f, 0.5f, 1),
            colorMultiplier = 1,
            fadeDuration = 0
        };
    }
}