using System;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using UnityEngine;

namespace EmotesMod.Modules.ScriptableObjects
{
    public class Emote(IntPtr ptr) : ScriptableObject(ptr)
    {
        public Il2CppReferenceField<AnimationClip> Animation;
        public Il2CppReferenceField<Sprite> EmoteIcon;
        public Il2CppValueField<bool> PlayLooped;
        public Il2CppValueField<bool> CanMove;
        public Il2CppReferenceField<Sprite> PointerSprite;
        public Il2CppValueField<bool> PointerUsesPlayerColor;
    }
}