using System;
using System.Collections;
using System.Collections.Generic;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using TMPro;
using UnityEngine;

namespace EmotesMod.Modules.Components.Introduction;

public class DialogueText(IntPtr ptr) : MonoBehaviour(ptr)
{
    public TextMeshPro text;

    public List<string> dialogue =
    [
        "Welcome to Emotes Mod 2.0!",
        "Let's have a tour shall we?",
        string.Empty,
        "Press the Emote Wheel Button to open the Emote Wheel!",
        "Swipe Left and Right to switch pages",
        "A wardrobe has appeared, use it to edit your Emote Wheel",
        "You can drag and drop emotes onto the wheel, ordering them as you please",
        "That should be all",
        string.Empty,
        "If you're an OG, you can redeem\nthe <b>`legacyemotes`</b> code by going to\nMy Account => Redeem Reward\nTo unlock old & removed emotes.",
        "One last thing, there may or may not\nbe secret emotes you can access by\ndownloading <color=yellow>Achievements API</color>..."
    ];

    public int index = -1;
    public bool paused;
    public float skipCooldown;

    private void Start()
    {
        text = GetComponent<TextMeshPro>();
        NextDialogue();
    }

    private void Update()
    {
        skipCooldown -= Time.deltaTime;

        if (skipCooldown > 0) return;
        if (paused) return;
        bool proceed;
        if (Input.touchSupported && Input.touchCount > 0)
        {
            proceed = Input.GetTouch(0).phase == TouchPhase.Began;
        }
        else
        {
            proceed = Input.GetMouseButton(0);
        }
        if (proceed) NextDialogue();
    }

    public void NextDialogue()
    {
        index++;
        if (index >= dialogue.Count)
        {
            index = 0;
            return;
        }

        text.text = dialogue[index];
        skipCooldown = Mathf.Clamp(text.text.Length / 25f, 0, 2);
        StartCoroutine(CoFadeText(0.7f).WrapToIl2Cpp());
    }

    public IEnumerator CoFadeText(float dur)
    {
        var transparent = new Color(1, 1, 1, 0);
        text.color = transparent;
        for (float i = 0; i < dur; i += Time.deltaTime)
        {
            text.color = Color.Lerp(transparent, Color.white, i / dur);
            yield return null;
        }

        text.color = Color.white;
    }
}