using System;
using System.Collections;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using EmotesMod.Utilities;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using UnityEngine;
using UnityEngine.UI;

namespace EmotesMod.Modules.Components
{
    public class EmoteWheel : MonoBehaviour
    {
        public Il2CppReferenceField<EmoteWheelPopulator> populator;

        public float duration = 1f;
        public float swipeDistanceFraction = 0.35f;
        public float commitThreshold = 0.4f;
        public float flickSpeed = 1500f;
        public float deadZone = 40f;

        public Vector3 _restPos;
        private bool _restCaptured;
        private bool _animating;
        public Il2CppValueField<bool> doSwiping;
        private bool _pointerDown;
        private bool _swiping;
        private Vector2 _pressPos;
        private Vector2 _lastPos;
        private float _lastTime;
        private float _velocity;
        private int _dir;
        private float _progress;

        private float EdgeOffset => Screen.width / 2f;

        public EmoteWheel(IntPtr ptr) : base(ptr)
        {
        }

        private void Start()
        {
            gameObject.FixTextFont();
        }

        public void Close()
        {
            gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            StartCoroutine(ScaleIn(.4f).WrapToIl2Cpp());
            populator.Value.index = 0;
            populator.Value.Populate();
        }

        private IEnumerator ScaleIn(float duration)
        {
            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                float size = Mathf.Clamp((float)MathUtilities.EaseInOutBack(t / duration), -2, 2);
                populator.Value.transform.localScale = new Vector3(size, size, size);
                yield return null;
            }
            populator.Value.transform.localScale = Vector3.one;
        }

        public void SwipeLeft() => TrySwipe(-1);
        public void SwipeRight() => TrySwipe(1);

        private void TrySwipe(int dir)
        {
            if (_animating) return;
            CaptureRest();
            StartCoroutine(CompleteAnimation(dir, 0f).WrapToIl2Cpp());
        }

        private void SwapPage(float dir)
        {
            if (dir > 0) populator.Value.PopulatePrevious();
            else populator.Value.PopulateNext();
        }

        private void Update()
        {
            if (_animating) return;
            if (!doSwiping.Value) return;
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                switch (touch.phase)
                {
                    case TouchPhase.Began: PointerDown(touch.position); break;
                    case TouchPhase.Moved:
                    case TouchPhase.Stationary: PointerMove(touch.position); break;
                    case TouchPhase.Ended: PointerUp(false); break;
                    case TouchPhase.Canceled: PointerUp(true); break;
                }
            }
            else if (!Input.touchSupported)
            {
                if (Input.GetMouseButtonDown(0)) PointerDown(Input.mousePosition);
                else if (Input.GetMouseButton(0)) PointerMove(Input.mousePosition);
                else if (Input.GetMouseButtonUp(0)) PointerUp(false);
            }
        }

        private void PointerDown(Vector2 pos)
        {
            CaptureRest();
            _pointerDown = true;
            _swiping = false;
            _pressPos = _lastPos = pos;
            _lastTime = Time.unscaledTime;
            _velocity = 0f;
            _progress = 0f;
        }

        private void PointerMove(Vector2 pos)
        {
            if (!_pointerDown) return;

            float dt = Time.unscaledTime - _lastTime;
            if (dt > 0f) _velocity = Mathf.Lerp(_velocity, (pos.x - _lastPos.x) / dt, 0.5f);
            _lastPos = pos;
            _lastTime = Time.unscaledTime;

            float dx = pos.x - _pressPos.x;
            if (!_swiping)
            {
                if (Mathf.Abs(dx) < deadZone) return;
                if (Mathf.Abs(pos.y - _pressPos.y) > Mathf.Abs(dx))
                {
                    _pointerDown = false;
                    return;
                }
                _swiping = true;
            }

            _dir = dx < 0f ? -1 : 1;
            _progress = Mathf.Clamp01((Mathf.Abs(dx) - deadZone) / (Screen.width * swipeDistanceFraction));
            ApplyOut(_dir, _progress);
        }

        private void PointerUp(bool cancelled)
        {
            if (!_pointerDown) return;
            _pointerDown = false;
            if (!_swiping) return;
            _swiping = false;

            bool flick = Mathf.Abs(_velocity) > flickSpeed && Mathf.Approximately(Mathf.Sign(_velocity), _dir);
            if (!cancelled && (_progress >= commitThreshold || flick))
                StartCoroutine(CompleteAnimation(_dir, _progress).WrapToIl2Cpp());
            else
                StartCoroutine(CancelAnimation(_dir, _progress).WrapToIl2Cpp());
        }

        private IEnumerator CompleteAnimation(int dir, float from)
        {
            _animating = true;
            float half = duration / 2f;

            float outDur = half * (1f - from);
            for (float t = 0; t < outDur; t += Time.deltaTime)
            {
                float k = t / outDur;
                float val = from <= 0f
                    ? (float)MathUtilities.EaseInOutBack(k)
                    : Mathf.Lerp(from, 1f, MathUtilities.EaseOutCubic(k));
                ApplyOut(dir, val);
                yield return null;
            }
            ApplyOut(dir, 1f);

            SwapPage(dir);

            for (float t = 0; t < half; t += Time.deltaTime)
            {
                ApplyIn(dir, (float)MathUtilities.EaseInOutBack(t / half));
                yield return null;
            }
            ApplyIn(dir, 1f);

            _animating = false;
        }

        private IEnumerator CancelAnimation(int dir, float from)
        {
            _animating = true;
            float dur = duration / 2f * from;
            for (float t = 0; t < dur; t += Time.deltaTime)
            {
                ApplyOut(dir, Mathf.Lerp(from, 0f, MathUtilities.EaseOutCubic(t / dur)));
                yield return null;
            }
            ApplyOut(dir, 0f);
            _animating = false;
        }

        private void ApplyOut(int dir, float val)
        {
            Transform t = populator.Value.transform;
            Vector3 edge = _restPos + new Vector3(dir * EdgeOffset, 0f, 0f);
            t.localPosition = Vector3.Lerp(_restPos, edge, val);
            float s = 1f - val;
            t.localScale = new Vector3(s, s, s);
        }

        private void ApplyIn(int dir, float val)
        {
            Transform t = populator.Value.transform;
            Vector3 edge = _restPos - new Vector3(dir * EdgeOffset, 0f, 0f);
            t.localPosition = Vector3.Lerp(edge, _restPos, val);
            t.localScale = new Vector3(val, val, val);
        }

        private void CaptureRest()
        {
            if (_restCaptured) return;
            _restPos = populator.Value.transform.localPosition;
            _restCaptured = true;
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            _animating = _pointerDown = _swiping = false;
            if (!_restCaptured) return;
            populator.Value.transform.localPosition = _restPos;
            populator.Value.transform.localScale = Vector3.one;
        }
    }
}
