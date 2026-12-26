using System;
using UnityEngine;

namespace EmotesMod.Modules.Components;

public class AfterImageSpawner(IntPtr ptr) : MonoBehaviour(ptr)
{
    public SpriteRenderer spriteRenderer;
    public float interval = 0.125f; // 8 afterimages per second

    private float hue;
    private float timer;
    private MaterialPropertyBlock block;

    private void Start()
    {
        if (!spriteRenderer) spriteRenderer = GetComponent<SpriteRenderer>();
        block = new MaterialPropertyBlock();
    }

    private void FixedUpdate()
    {
        if (!spriteRenderer) return;

        hue = Mathf.Repeat(hue + Time.deltaTime, 1f);
        timer += Time.deltaTime;
        if (timer < interval) return;
        timer -= interval;

        Spawn();
    }

    private void Spawn()
    {
        var src = spriteRenderer.transform;
        var parent = src.parent;
        var pos = parent
            ? parent.TransformPoint(src.localPosition + Vector3.forward)
            : src.position + Vector3.forward;

        var image = AfterImage.Get();
        image.transform.SetPositionAndRotation(pos, src.rotation);
        image.transform.localScale = src.lossyScale;
        image.gameObject.layer = gameObject.layer;

        var color = Color.HSVToRGB(hue, 1f, 1f);
        var rend = image.spriteRenderer;
        rend.sprite = spriteRenderer.sprite;
        rend.flipX = spriteRenderer.flipX;
        rend.sharedMaterial = spriteRenderer.sharedMaterial;
        rend.color = color;

        block.SetColor(PlayerMaterial.BackColor, color);
        block.SetColor(PlayerMaterial.BodyColor, color);
        block.SetColor(PlayerMaterial.VisorColor, color);
        rend.SetPropertyBlock(block);
    }
}
