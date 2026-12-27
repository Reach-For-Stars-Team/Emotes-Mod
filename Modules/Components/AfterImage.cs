using System;
using UnityEngine;

namespace EmotesMod.Modules.Components;

public class AfterImage(IntPtr ptr) : MonoBehaviour(ptr)
{
    public float time;
    public float duration = 0.7f;
    public SpriteRenderer spriteRenderer;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        time += Time.deltaTime;
        spriteRenderer.color = Color.Lerp(SolidColor(spriteRenderer.color), ClearColor(spriteRenderer.color),
            time / duration);
        if (spriteRenderer.color.a <= 0) {
            Destroy(spriteRenderer.material);
            Destroy(gameObject);
        }
    }

    private Color ClearColor(Color color)
    {
        return new Color(color.r, color.g, color.b, 0);
    }

    private Color SolidColor(Color color)
    {
        return new Color(color.r, color.g, color.b, 1);
    }
}
