using System;
using System.Collections.Generic;
using UnityEngine;

namespace EmotesMod.Modules.Components;

public class AfterImage(IntPtr ptr) : MonoBehaviour(ptr)
{
    private static readonly Stack<AfterImage> Pool = new();

    public float time;
    public float duration = 0.7f;
    public SpriteRenderer spriteRenderer;

    public static AfterImage Get()
    {
        while (Pool.Count > 0)
        {
            var old = Pool.Pop();
            if (!old) continue;

            old.time = 0f;
            old.gameObject.SetActive(true);
            return old;
        }

        var go = new GameObject("AfterImage");
        var image = go.AddComponent<AfterImage>();
        image.spriteRenderer = go.AddComponent<SpriteRenderer>();
        return image;
    }

    private void Update()
    {
        time += Time.deltaTime;

        var color = spriteRenderer.color;
        color.a = Mathf.Clamp01(1f - time / duration);
        spriteRenderer.color = color;

        if (time < duration) return;

        gameObject.SetActive(false);
        Pool.Push(this);
    }
}
