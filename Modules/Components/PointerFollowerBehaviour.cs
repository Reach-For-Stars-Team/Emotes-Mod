using System;
using EmotesMod.Modules.ScriptableObjects;
using UnityEngine;

namespace EmotesMod.Modules.Components;

public class PointerFollowerBehaviour(IntPtr ptr) : MonoBehaviour(ptr)
{
    public SpriteRenderer spriteRenderer;
    public bool active;
    public int lastNetworkedAngle;
    public PlayerControl pc;
    public int networkedThreshold = 10;

    private void FixedUpdate()
    {
        spriteRenderer.flipY = transform.eulerAngles.z is > 90 and < 270;
        if (!pc.AmOwner)
        {
            transform.eulerAngles = new Vector3(0, 0,
                Mathf.Lerp(transform.eulerAngles.z, lastNetworkedAngle, Time.deltaTime * 2));
            return;
        }

        if (!active) return;

        transform.LookAt2d(Camera.main.ScreenToWorldPoint(Input.mousePosition));
        if (Mathf.Abs(Mathf.DeltaAngle(lastNetworkedAngle, transform.eulerAngles.z)) > networkedThreshold && active &&
            !OperatingSystem.IsAndroid())
        {
            lastNetworkedAngle = (int)transform.eulerAngles.z;
            pc.RpcUpdatePointer(lastNetworkedAngle);
            EmotesPlugin.Instance.Log.LogInfo(
                "Difference between last networked val and actual val exceeded, resending value...");
        }
    }

    public void SetActive(bool b, Emote emote = null)
    {
        active = b;
        spriteRenderer.enabled = b;
        if (emote == null) return;

        if (emote.pointerSprite.Value) spriteRenderer.sprite = emote.pointerSprite.Value;
        spriteRenderer.material = emote.pointerUsesPlayerColor.Value
            ? pc.cosmetics.bodySprites[0].BodySprite.material
            : new Material(Shader.Find("Sprites/Default"));
    }
}