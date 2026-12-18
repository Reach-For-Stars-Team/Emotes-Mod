using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EmotesMod.Modules.Components;

public class DraggableReleaseArea(IntPtr ptr) : MonoBehaviour(ptr)
{
    public static List<DraggableReleaseArea> AllReleaseAreas = new();
    public bool hovered;
    public Image image;
    public bool onlyAllowOneAtATime = true;
    public Action<GameObject> onRelease;

    private void Awake()
    {
        var trigger = gameObject.AddComponent<EventTrigger>();

        var enter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
        enter.callback.AddListener((Action<BaseEventData>)(e => OnPointerEnter(e.Cast<PointerEventData>())));
        trigger.triggers.Add(enter);

        var exit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
        exit.callback.AddListener((Action<BaseEventData>)(e => OnPointerExit(e.Cast<PointerEventData>())));
        trigger.triggers.Add(exit);
    }

    private void Start()
    {
        //image = GetComponent<Image>();
    }

    private void Update()
    {
        if (image) image.color = hovered ? Color.green : Color.red;
    }

    private void OnEnable()
    {
        AllReleaseAreas.Add(this);
    }

    private void OnDisable()
    {
        AllReleaseAreas.Remove(this);
        hovered = false;
    }

    public void OnPointerEnter(PointerEventData e)
    {
        if (onlyAllowOneAtATime && transform.childCount >= 1)
        {
            hovered = false;
            return;
        }

        hovered = true;
    }

    public void OnPointerExit(PointerEventData e)
    {
        hovered = false;
    }
}