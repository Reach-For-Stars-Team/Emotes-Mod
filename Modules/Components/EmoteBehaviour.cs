using System;
using System.Collections;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using EmotesMod.Modules.ScriptableObjects;
using EmotesMod.Patches;
using PowerTools;
using UnityEngine;

namespace EmotesMod.Modules.Components
{
    public class EmoteBehaviour(IntPtr ptr) : MonoBehaviour(ptr)
    {
        public Emote currentEmote;
        public PlayerControl pc;
        public PointerFollowerBehaviour pointerFollowerBehaviour;
        public static EmoteBehaviour Local;
        public AudioSource source;
        public bool IsEmoting => currentEmote != null;

        private Coroutine emoteRoutine;
        private AfterImageSpawner _rainbowTrailBehaviour;

        public void PlayEmote(Emote emote)
        {
            StopEmote();
            currentEmote = emote;
            PlayEmote();
        }

        private void PlayEmote()
        {
            if (!currentEmote) return;

            var animation = currentEmote.animation.Value;
            var hasPointer = currentEmote.pointerSprite.Value != null;

            if (animation == null && !hasPointer)
            {
                currentEmote = null!;
                return;
            }

            if (animation == null) emoteRoutine = StartCoroutine(CoHandleCursorOnlyEmote().WrapToIl2Cpp());
            else if (currentEmote.canMove.Value) emoteRoutine = StartCoroutine(CoHandleContinuousEmote().WrapToIl2Cpp());
            else emoteRoutine = StartCoroutine(CoHandleIdleEmote(currentEmote.playLooped.Value).WrapToIl2Cpp());

            if (hasPointer && pointerFollowerBehaviour)
                pointerFollowerBehaviour.SetActive(true, currentEmote);

            if (animation == null) return;

            if (!PoolablePlayerPatch.colorToPlayerMap.TryGetValue(pc.cosmetics.ColorId, out var players)) return;
            foreach (var p in players)
            {
                if (p == null) continue;
                var bodySpriteGameObject = p.cosmetics.currentBodySprite.BodySprite.gameObject;
                if (!bodySpriteGameObject.TryGetComponent(out SpriteAnim anim))
                {
                    anim = bodySpriteGameObject.AddComponent<SpriteAnim>();
                }
                anim.Initialize();
                anim.Play(animation, 1);
                p.cosmetics.gameObject.SetActive(false);
            }
            
            source.clip = currentEmote.soundEffect.Value;
            source.loop = currentEmote.loopAudio.Value;
            if (source.clip) source.Play();
        }

        private void SetEmoteHud(bool active)
        {
            if (!pc || !pc.AmOwner) return;
            var canvas = HudManagerPatches.EmoteCanvas;
            if (!canvas || canvas.transform.childCount <= 1) return;
            canvas.transform.GetChild(1).gameObject.SetActive(active);
        }

        public IEnumerator CoHandleIdleEmote(bool loop)
        {
            var emote = currentEmote;
            var animation = emote.animation.Value;

            SetEmoteHud(true);
            pc.cosmetics.gameObject.SetActive(false);

            if (loop)
            {
                Vector2 originalPos = pc.GetTruePosition();
                while (currentEmote == emote && originalPos == pc.GetTruePosition())
                {
                    pc.MyPhysics.Animations.Animator.Play(animation);
                    yield return new WaitForSeconds(animation.length);
                }
            }
            else
            {
                yield return new WaitForAnimationFinish(pc.MyPhysics.Animations.Animator, animation, true, -1);
            }

            if (currentEmote == emote) StopEmote();
        }

        public IEnumerator CoHandleContinuousEmote()
        {
            var emote = currentEmote;
            var animation = emote.animation.Value;

            SetEmoteHud(true);
            pc.cosmetics.gameObject.SetActive(false);

            while (currentEmote == emote)
            {
                pc.MyPhysics.Animations.Animator.Play(animation);
                yield return new WaitForSeconds(animation.length);
            }

            StopEmote();
        }

        public IEnumerator CoHandleCursorOnlyEmote()
        {
            var emote = currentEmote;
            SetEmoteHud(true);
            while (currentEmote == emote)
            {
                yield return null;
            }
            StopEmote();
        }

        public void StopEmote()
        {
            if (emoteRoutine != null)
            {
                StopCoroutine(emoteRoutine);
                emoteRoutine = null;
            }

            if (pointerFollowerBehaviour) pointerFollowerBehaviour.SetActive(false);
            currentEmote = null!;
            SetEmoteHud(false);

            pc.MyPhysics.Animations.PlayIdleAnimation();
            pc.cosmetics.gameObject.SetActive(true);

            if (!PoolablePlayerPatch.colorToPlayerMap.TryGetValue(pc.cosmetics.ColorId, out var players)) return;
            foreach (var p in players)
            {
                if (p == null) continue;
                var bodySpriteGameObject = p.cosmetics.currentBodySprite.BodySprite.gameObject;
                if (!bodySpriteGameObject.TryGetComponent(out SpriteAnim anim))
                {
                    anim = bodySpriteGameObject.AddComponent<SpriteAnim>();
                }
                anim.Initialize();
                anim.Play(pc.MyPhysics.Animations.group.IdleAnim);
                p.cosmetics.gameObject.SetActive(true);
            }
            
            source.Stop();
        }

        private void Start()
        {
            if (pc.AmOwner) Local = this;
            source = gameObject.AddComponent<AudioSource>();
            source.loop = true;
            _rainbowTrailBehaviour = gameObject.AddComponent<AfterImageSpawner>();
            _rainbowTrailBehaviour.spriteRenderer = pc.cosmetics.currentBodySprite.BodySprite;
            _rainbowTrailBehaviour.enabled = false;
        }

        private void Update()
        {
            _rainbowTrailBehaviour.enabled = IsEmoting && currentEmote ? currentEmote.rainbowTrail.Value : false;
        }

        private void OnDestroy()
        {
            if (Local == this) Local = null;
        }
    }
}