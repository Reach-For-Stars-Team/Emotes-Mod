using System;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using UnityEngine;

namespace EmotesMod.Modules.ScriptableObjects
{
    public class Emote(IntPtr ptr) : ScriptableObject(ptr)
    {
        // ReSharper disable InconsistentNaming

        // Emote Settings
        public Il2CppReferenceField<AnimationClip> animation;
        public Il2CppReferenceField<Sprite> emoteIcon;
        public Il2CppReferenceField<AudioClip> soundEffect;
        public Il2CppValueField<bool> loopAudio;

        public Il2CppValueField<bool> playLooped;
        public Il2CppValueField<bool> canMove;

        // Emote Accessibility
        public Il2CppValueField<bool> isLegacy;
        public Il2CppValueField<bool> isAchievementLocked;
        public Il2CppValueField<int> achievementId;

        // Effects
        public Il2CppValueField<bool> rainbowTrail;

        // Pointers
        public Il2CppValueField<bool> pointerUsesPlayerColor;
        public Il2CppReferenceField<Sprite> pointerSprite;
    }
}