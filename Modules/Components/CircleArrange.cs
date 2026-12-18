using System;
using System.Collections.Generic;
using UnityEngine;

namespace EmotesMod.Modules.Components;

public class CircleArrange : MonoBehaviour
{
    public List<RectTransform> children = new();
    public float distancePerc = .65f;

    public CircleArrange(IntPtr ptr) : base(ptr)
    {
    }

    private RectTransform Rect
    {
        get
        {
            if (field == null) field = GetComponent<RectTransform>();
            return field;
        }
    }

    private void Start()
    {
        UpdateChildren();
    }

    private void Update()
    {
        if (transform.childCount != children.Count) UpdateChildren();
    }

    public void UpdateChildren()
    {
        children.Clear();
        for (var i = 0; i < transform.childCount; i++)
        {
            var rt = transform.GetChild(i).GetComponent<RectTransform>();
            if (rt != null) children.Add(rt);
        }

        ArrangeChildren();
    }

    public void ArrangeChildren()
    {
        var count = children.Count;
        if (count == 0) return;

        var rect = Rect.rect;
        var center = rect.center;
        var radius = Mathf.Min(rect.width, rect.height) / 2f;
        radius *= distancePerc;

        var step = 2f * Mathf.PI / count;
        var angle = Mathf.PI / 2f;

        foreach (var child in children)
        {
            var dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            child.localPosition = center + dir * radius;

            if (child.gameObject.name.StartsWith("_"))
                child.localEulerAngles = new Vector3(0f, 0f, angle * Mathf.Rad2Deg - 90f);

            angle += step;
        }
    }
}