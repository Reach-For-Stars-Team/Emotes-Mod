using System;
using UnityEngine;

namespace EmotesMod.Modules.Components;

public class AfterImageSpawner(IntPtr ptr) : MonoBehaviour(ptr)
{
    public SpriteRenderer spriteRenderer;
    public float interval = 0.125f;

    private float colorLerp;
    private float timer;

    private void Start()
    {
        if (!spriteRenderer) spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void FixedUpdate()
    {
        if (spriteRenderer == null) return;
        colorLerp += Time.deltaTime;
        timer += Time.deltaTime;
        if (timer < interval) return;
        timer -= interval;

        var newAfterImage = new GameObject("AfterImage");
        newAfterImage.transform.SetParent(spriteRenderer.transform.parent);
        newAfterImage.transform.localScale = spriteRenderer.transform.localScale;
        newAfterImage.transform.localPosition = spriteRenderer.transform.localPosition + new Vector3(0f, 0f, 1f);
        newAfterImage.transform.SetParent(null, true);
        newAfterImage.layer = gameObject.layer;
        var rend = newAfterImage.AddComponent<SpriteRenderer>();
        rend.flipX = spriteRenderer.flipX;
        rend.color = Color.HSVToRGB(Mathf.Repeat(colorLerp, 1), 1f, 1f);
        rend.material = new Material(spriteRenderer.material);
        rend.material.SetColor(PlayerMaterial.BackColor, rend.color);
        rend.material.SetColor(PlayerMaterial.BodyColor, rend.color);
        rend.material.SetColor(PlayerMaterial.VisorColor, rend.color);
        rend.sprite = spriteRenderer.sprite;
        newAfterImage.AddComponent<AfterImage>();
    }
}
