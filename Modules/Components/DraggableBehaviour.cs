using System;
using System.Collections;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using EmotesMod.Utilities;
using Il2CppInterop.Runtime.Attributes;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EmotesMod.Modules.Components;

public class DraggableBehaviour(IntPtr ptr) : MonoBehaviour(ptr)
{
    private CanvasGroup canvasGroup;
    private Vector3 originalPosition;
    private Vector3 grabOffset;
    private Transform originalParent;
    private bool isDragging;
    private bool isAnimating;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (!canvasGroup) canvasGroup = gameObject.AddComponent<CanvasGroup>();
        
        var trigger = gameObject.AddComponent<EventTrigger>();

        Action<PointerEventData> handler = OnBeginDrag;
        var entry = new EventTrigger.Entry { eventID = EventTriggerType.BeginDrag };
        entry.callback.AddListener((Action<BaseEventData>)(e => handler(e.Cast<PointerEventData>())));
        trigger.triggers.Add(entry);

        Action<PointerEventData> handler1 = OnDrag;
        var entry1 = new EventTrigger.Entry { eventID = EventTriggerType.Drag };
        entry1.callback.AddListener((Action<BaseEventData>)(e => handler1(e.Cast<PointerEventData>())));
        trigger.triggers.Add(entry1);

        Action<PointerEventData> handler2 = OnEndDrag;
        var entry2 = new EventTrigger.Entry { eventID = EventTriggerType.EndDrag };
        entry2.callback.AddListener((Action<BaseEventData>)(e => handler2(e.Cast<PointerEventData>())));
        trigger.triggers.Add(entry2);
    }

    public void OnBeginDrag(PointerEventData e)
    {
        if (isAnimating) return;
        var canvas = GetComponentInParent<Canvas>();
        if (!canvas) return;
        isDragging = true;

        originalPosition = transform.position;
        originalParent = transform.parent;

        transform.SetParent(canvas.rootCanvas.transform, true);
        transform.SetAsLastSibling();
        grabOffset = transform.position - PointerPosition(e, e.pressPosition);

        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.7f;
    }

    public void OnDrag(PointerEventData e)
    {
        if (!isDragging) return;
        transform.position = PointerPosition(e, e.position) + grabOffset;
    }

    public void OnEndDrag(PointerEventData e)
    {
        if (!isDragging) return;
        isDragging = false;
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;

        var hits = new Il2CppSystem.Collections.Generic.List<RaycastResult>();
        EventSystem.current.RaycastAll(e, hits);

        for (int i = 0; i < hits.Count; i++)
        {
            var area = hits[i].gameObject.GetComponentInParent<DraggableReleaseArea>();
            if (!area || area.transform.IsChildOf(transform) || !area.hovered) continue;

            var target = area.transform;
            transform.SetParent(target, true);
            area.onRelease?.Invoke(gameObject);
            if (!target.GetComponent<LayoutGroup>()) StartCoroutine(AnimateMove(target.position, target).WrapToIl2Cpp());
            return;
        }
        ReturnToOrigin();
    }

    private Vector3 PointerPosition(PointerEventData e, Vector2 screen)
    {
        // The parent is the root canvas while dragging
        RectTransformUtility.ScreenPointToWorldPointInRectangle(
            transform.parent.GetComponent<RectTransform>(), screen, e.pressEventCamera, out var point);
        return point;
    }

    public void ReturnToOrigin()
    {
        StartCoroutine(AnimateMove(originalPosition, originalParent).WrapToIl2Cpp());
    }

    [HideFromIl2Cpp]
    private IEnumerator AnimateMove(Vector3 targetPos, Transform newParent)
    {
        isAnimating = true;
        Vector3 startPos = transform.position;
        float duration = Vector2.Distance(transform.position, originalPosition) / 500f;
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            transform.position = Vector3.Lerp(startPos, targetPos, MathUtilities.EaseOutCubic(t / duration));
            yield return null;
        }
        transform.SetParent(newParent, true);
        transform.position = targetPos;
        isAnimating = false;
    }
}