using System;
using System.Collections;
using System.Linq;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using EmotesMod.Modules.ScriptableObjects;
using EmotesMod.Patches;
using PowerTools;
using TMPro;
using UnityEngine;

namespace EmotesMod.Modules.Components.Introduction;

public class IntroductionScreen(IntPtr ptr) : MonoBehaviour(ptr)
{
    private const TextAlignmentOptions MenuAlignment = TextAlignmentOptions.TopLeft;

    public MainMenuManager mainMenu;
    public SpriteAnim charAnim;
    public Transform charTransform;
    public TextMeshPro text;
    public DialogueText dialogue;

    public void Start()
    {
        // Bail out before creating anything, so a failed lookup doesn't leave a stray character behind
        var original = FindObjectOfType<VersionShower>();
        if (!original) return;

        if (!mainMenu) mainMenu = FindObjectOfType<MainMenuManager>();

        charTransform = new GameObject("IntroCharacter").transform;
        charTransform.gameObject.layer = LayerMask.NameToLayer("UI");
        charTransform.parent = transform;
        charTransform.localScale *= .7f;
        charTransform.gameObject.AddComponent<SpriteRenderer>().material = new Material(HatManager.Instance.PlayerMaterial);
        charAnim = charTransform.gameObject.AddComponent<SpriteAnim>();
        charTransform.gameObject.AddComponent<AfterImageSpawner>();

        var originalText = original.GetComponentInChildren<TextMeshPro>();

        var textObject = new GameObject("DialogueText");
        textObject.transform.SetParent(transform);

        text = textObject.AddComponent<TextMeshPro>();
        text.font = originalText.font;
        text.fontMaterial = originalText.fontMaterial;
        text.UpdateFontAsset();
        text.overflowMode = TextOverflowModes.Overflow;
        text.fontSize = 3;
        text.richText = true;
        text.outlineWidth = 0.1f;
        text.enableWordWrapping = false;
        text.alignment = MenuAlignment;
        dialogue = text.gameObject.AddComponent<DialogueText>();
        text.gameObject.layer = LayerMask.NameToLayer("UI");

        SetMainMenuPositionFromAspect(Screen.width / (float) Screen.height);

        StartCoroutine(CoAnimate().WrapToIl2Cpp());
    }

    private void SetMainMenuPositionFromAspect(float aspectRatio)
    {
        if (text == null) return;
        var pos = new Vector3(-1.2287f * aspectRatio + 10.9f, -0.57f, 4.5f);
        text.transform.position = pos - new Vector3(-1f, 1f, 100);
    }

    public IEnumerator CoAnimate()
    {
        GameObject.Find("LeftPanel").SetActive(false);
        var rightPanel = GameObject.Find("RightPanel");
        var bg = GameObject.Find("BackgroundTexture").GetComponent<SpriteRenderer>();
        bg.transform.localScale *= 1.5f;
        mainMenu.fullScreenSprite.transform.localScale *= 1.5f;
        yield return AnimateFirstSlide();
        var accountHeader = AccountManager.Instance.accountTab.transform.GetChild(1);
        StartCoroutine(Effects.Slide2DWorld(accountHeader, accountHeader.position,
            accountHeader.position + Vector3.up * 2));
        Vector3 targetCamSlidePos = new Vector3(rightPanel.transform.position.x, 0, -10);
        yield return StartCoroutine(Effects.Slide2D(Camera.main.transform, Camera.main.transform.position,
            targetCamSlidePos));
        
        yield return WaitForNextStep();
        charAnim.Play(ThinkClip);
        yield return WaitForNextStep();
        dialogue.paused = true;
        AmongUsClient.Instance.TutorialMapId = (int) MapNames.Skeld;
        yield return StartCoroutine(mainMenu.GetComponentInChildren<FreeplayPopover>(true).hostGameButton.CoStartGame());
        yield return WaitForEnterGame();
        dialogue.NextDialogue();

        //Can now use HudManager, ShipStatus, PlayerControl ect, since the player was sent to freeplay
        PlayerControl.LocalPlayer.transform.position = ShipStatus.Instance.EmergencyButton.transform.position + Vector3.down * 2;
        charTransform.localPosition = ShipStatus.Instance.EmergencyButton.transform.position + Vector3.up * 1.5f;
        ShipStatus.Instance.CloseDoorsOfType(SystemTypes.Cafeteria);
        ShipStatus.Instance.enabled = false; //To stop the AutoOpenDoors from reopening
        charTransform.localScale *= 0.5f;
        text.alignment = TextAlignmentOptions.Center;
        text.transform.SetParent(HudManager.Instance.transform);
        text.transform.localPosition = new Vector3(0, -2f, -400);
        text.font = HudManager.Instance.roomTracker.text.font;
        text.fontMaterial = HudManager.Instance.roomTracker.text.fontMaterial;
        HudManager.Instance.FullScreen.maskInteraction = SpriteMaskInteraction.VisibleOutsideMask;
        var mask = new GameObject("Mask").AddComponent<SpriteMask>();
        mask.sprite = EmotesModAssets.Circle;
        HudManagerPatches.HudManager_Start_Postfix(HudManager.Instance);
        mask.transform.position = HudManagerPatches.EmoteButton.transform.position;
        mask.gameObject.layer = LayerMask.NameToLayer("UI");
        mask.transform.SetParent(HudManager.Instance.transform, true);
        HudManager.Instance.FullScreen.gameObject.SetActive(true);
        StartCoroutine(Effects.ScaleIn(mask.transform, 50, 1, 1));
        StartCoroutine(Effects.ColorFade(HudManager.Instance.FullScreen, Color.clear, new Color(0, 0, 0, .6f), .7f));
        yield return WaitForEmoteWheelToBeOpened();
        StartCoroutine(Effects.ColorFade(HudManager.Instance.FullScreen, new Color(0, 0, 0, .6f), Color.clear, .7f));
        yield return StartCoroutine(Effects.ScaleIn(mask.transform, 1, 50, 2));
        Destroy(mask.gameObject);
        yield return WaitForPlayerToEmote();
        yield return new WaitForSeconds(1);
        charAnim.Play(BoingClip);
        dialogue.NextDialogue();
        yield return WaitForEmoteWheelToBeOpened();
        yield return WaitForPlayerToEmote();
        var wardrobe = Instantiate(AmongUsClient.Instance.NonAddressableSpawnableObjects.First(
            x => x.gameObject.name == "Lobby").transform.FindChild("panel_Wardrobe"));
        var wardrobeSlideTarget = ShipStatus.Instance.EmergencyButton.transform.position + Vector3.left * 2;
        var wardrobeSlideSource = wardrobeSlideTarget + Vector3.up * 10;
        yield return StartCoroutine(Effects.Slide2DWorld(wardrobe, wardrobeSlideSource, wardrobeSlideTarget, 1f));
        yield return StartCoroutine(Effects.Bounce(wardrobe, .5f, 1f));
        yield return StartCoroutine(Effects.Bounce(wardrobe, .3f, .3f));
        dialogue.NextDialogue();
        yield return WaitForWardrobeToBeOpened();
        dialogue.transform.localPosition = new Vector3(0, -2.75f, -800);
        var customizationMenu = PlayerCustomizationMenu.Instance;
        var matchInfoButton = HudManager.Instance.MapButton.transform.parent.GetChild(2);
        matchInfoButton.GetComponent<AspectPosition>().enabled = false;
        StartCoroutine(Effects.Slide2DWorld(matchInfoButton, matchInfoButton.position,
            matchInfoButton.position + Vector3.up, 0.6f));
        customizationMenu.Start();
        customizationMenu.enabled = false;
        var tab = customizationMenu.Tabs[7];
        foreach (var otherTab in customizationMenu.Tabs.Where(x => x != tab))
        {
            otherTab.Button.gameObject.SetActive(false);
            otherTab.Button.transform.parent.GetChild(0).GetComponent<SpriteRenderer>().color = new(1, 1, 1, .5f);
        }
        HudManager.Instance.FullScreen.maskInteraction = SpriteMaskInteraction.VisibleOutsideMask;
        mask = new GameObject("Mask").AddComponent<SpriteMask>();
        mask.sprite = EmotesModAssets.Circle;
        mask.transform.position = tab.Button.transform.position;
        mask.gameObject.layer = LayerMask.NameToLayer("UI");
        mask.transform.SetParent(HudManager.Instance.transform, true);
        HudManager.Instance.FullScreen.gameObject.SetActive(true);
        StartCoroutine(Effects.ScaleIn(mask.transform, 50, 1, 1));
        StartCoroutine(Effects.ColorFade(HudManager.Instance.FullScreen, Color.clear, new Color(0, 0, 0, .8f), .7f));
        yield return WaitForGameObjectToBeActive(tab.Tab.gameObject);
        StartCoroutine(Effects.ColorFade(HudManager.Instance.FullScreen, new Color(0, 0, 0, .8f), Color.clear, .7f));
        yield return StartCoroutine(Effects.ScaleIn(mask.transform, 1, 50, 2));
        Destroy(mask.gameObject);
        dialogue.NextDialogue();
        charTransform.position = PlayerControl.LocalPlayer.transform.position + Vector3.left * .5f;
        yield return WaitForWardrobeToBeClosed();
        text.transform.localPosition = new Vector3(0, -2f, -400);
        PlayerControl.LocalPlayer.moveable = false;
        PlayerControl.LocalPlayer.MyPhysics.FlipX = false;
        yield return new WaitForSeconds(.5f);
        PlayerControl.LocalPlayer.MyPhysics.FlipX = false;
        dialogue.NextDialogue();
        HudManager.Instance.PlayerCam.enabled = false;
        dialogue.paused = false;
        yield return WaitForNextStep();

        // Ignore clicks during the outro, otherwise they skip ahead through the remaining dialogue
        dialogue.paused = true;
        charAnim.Play(SpinClip);
        StartCoroutine(Effects.Slide2D(charTransform, charTransform.position, charTransform.position + Vector3.up * 10,
            2));
        yield return new WaitForSeconds(0.1f);
        StartCoroutine(Effects.Slide2D(PlayerControl.LocalPlayer.transform, PlayerControl.LocalPlayer.transform.position, PlayerControl.LocalPlayer.transform.position + Vector3.up * 10,
            2));
        PlayerControl.LocalPlayer.RpcPlayEmote(SpinEmote);
        PlayerControl.LocalPlayer.lightSource.transform.parent = null;
        yield return StartCoroutine(HudManager.Instance.CoFadeFullScreen(Color.clear, Color.black, 1.6f));
        EmotesPlugin.Instance.HasFinishedIntroduction.Value = true;
        text.transform.SetParent(transform, true);
        text.alignment = MenuAlignment;
        SetMainMenuPositionFromAspect(Screen.width / (float) Screen.height);
        AmongUsClient.Instance.ExitGame(DisconnectReasons.ExitGame);
        yield return WaitForExitGame();
        //Back to mainmenu
        var panel = GameObject.Find("LeftPanel");
        Camera.main.transform.position = targetCamSlidePos;
        bg = GameObject.Find("BackgroundTexture").GetComponent<SpriteRenderer>();
        bg.transform.localScale *= 1.5f;
        panel.SetActive(false);
        charTransform.localScale *= 2;
        yield return null;
        yield return AnimateFirstSlide();
        charAnim.Play(ThumbsUpClip);
        dialogue.paused = false;
        dialogue.NextDialogue();
        yield return WaitForNextStep();
        yield return WaitForNextStep();
        Destroy(dialogue.gameObject);
        var aspectPosition = panel.GetComponent<AspectPosition>();
        aspectPosition.enabled = false;
        StartCoroutine(Effects.ScaleIn(bg.transform, 1.5f, 1, 0.7f));
        yield return StartCoroutine(Effects.Slide2DWorld(Camera.main.transform, targetCamSlidePos, Vector2.zero));
        panel.SetActive(true);
        StartCoroutine(Effects.Slide2DWorld(accountHeader, accountHeader.position,
            accountHeader.position + Vector3.down * 2));
        yield return StartCoroutine(Effects.Slide2DWorld(panel.transform, panel.transform.position + Vector3.left * 10, panel.transform.position));
        aspectPosition.enabled = true;
        Destroy(gameObject);
    }

    public static AnimationClip WaveClip => EmotesModAssets.AllEmotes.Find(x => x.name == "Wave").animation.Value;
    public static Emote SpinEmote => EmotesModAssets.AllEmotes.Find(x => x.name == "Spin");
    public static AnimationClip SpinClip => SpinEmote.animation.Value;
    public static AnimationClip ThinkClip => EmotesModAssets.AllEmotes.Find(x => x.name == "Think").animation.Value;
    public static AnimationClip BoingClip => EmotesModAssets.AllEmotes.Find(x => x.name == "Boing").animation.Value;
    public static AnimationClip ThumbsUpClip => EmotesModAssets.AllEmotes.Find(x => x.name == "Thumbs Up").animation.Value;

    public IEnumerator AnimateFirstSlide()
    {
        charTransform.position += new Vector3(0, 0, 20);

        var targetPos = new Vector3(-.5f, -1.75f, -80f);
        var sourcePos = targetPos + Vector3.up * 6;
        charAnim.Play(SpinClip);
        yield return Effects.Slide2D(charTransform, sourcePos, targetPos, 1);
        charTransform.position -= new Vector3(0, 0, 100);
        charAnim.Play(WaveClip);
    }

    public IEnumerator WaitForNextStep()
    {
        int index = dialogue.index;
        while (dialogue.index == index)
        {
            yield return null;
        }
    }

    public IEnumerator WaitForEnterGame()
    {
        while (PlayerControl.LocalPlayer == null || ShipStatus.Instance == null || !HudManager.InstanceExists)
        {
            yield return null;
        }
    }
    
    public IEnumerator WaitForExitGame()
    {
        while (PlayerControl.LocalPlayer)
        {
            yield return null;
        }
    }

    public IEnumerator WaitForEmoteWheelToBeOpened()
    {
        while (!HudManagerPatches.EmoteWheelExists)
        {
            yield return null;
        }
    }

    public IEnumerator WaitForPlayerToEmote()
    {
        while (EmoteBehaviour.Local == null || !EmoteBehaviour.Local.IsEmoting)
        {
            yield return null;
        }
    }

    public IEnumerator WaitForWardrobeToBeOpened()
    {
        while (!PlayerCustomizationMenu.Instance)
        {
            yield return null;
        }
    }

    public IEnumerator WaitForWardrobeToBeClosed()
    {
        while (PlayerCustomizationMenu.Instance)
        {
            yield return null;
        }
    }

    public IEnumerator WaitForGameObjectToBeActive(GameObject go)
    {
        // Also stop waiting if the object is destroyed (e.g. the wardrobe was closed first)
        while (go != null && !go.activeInHierarchy)
        {
            yield return null;
        }
    }
}