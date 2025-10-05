using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class CraftUI : MonoBehaviour
{
    enum CraftState
    {
        NotStarted,
        Choice,
        Started,
        Finished,
        DisplayItemRecover
    }

    [SerializeField] private Button craftButton;
    [SerializeField] private Image filterImage;
    [SerializeField] private Button acceptButton;
    [SerializeField] private Button declineButton;
    [SerializeField] private Slider craftProgressBar;
    [SerializeField] private Image craftProgressBarBackground;
    [SerializeField] private Image craftProgressBarFill;
    [SerializeField] private TMP_Text craftProgressBarText;
    [SerializeField] private Button recoverButton;
    [SerializeField] private TMP_Text itemRecoverText;
    [SerializeField] private Image itemRecoverImage;

    [NonSerialized] public AlambicUI alambicUI;
    [NonSerialized] public AlambicCraft craft;

    private CraftState craftState = CraftState.NotStarted;
    private DateTime craftStartTime;
    private float displayItemRecoverTime;
    private float displayItemRecoverDuration = 2f;

    private void Start()
    {
        if (craft.name == PlayerPrefs.GetString("alambicCraft" + AlambicUI.alambicId, ""))
        {
            alambicUI.isCraft = true;
            alambicUI.PlayCraftingSound(true);
            craftState = CraftState.Started;
            craftStartTime = new DateTime(long.Parse(PlayerPrefs.GetString("alambicCraftStart" + AlambicUI.alambicId)));

            craftButton.interactable = false;
            filterImage.enabled = true;

            DisplayCraftProgressBar(true);
        }
        else
        {
            filterImage.enabled = false;
            DisplayCraftProgressBar(false);
        }

        DisplayChoiceButtons(false);
        DisplayItemRecover(false);

        recoverButton.interactable = false;
        recoverButton.GetComponent<Image>().enabled = false;

        itemRecoverImage.sprite = Sprite.Create(craft.itemCrafted.itemSprite, new Rect(0, 0, craft.itemCrafted.itemSprite.width, 
            craft.itemCrafted.itemSprite.height), Vector2.zero);
    }

    private void Update()
    {
        if (craftState == CraftState.NotStarted)
        {
            if (PlayerManager.instance.GetItemAmount(craft.itemUsed[0]) > 0
            && PlayerManager.instance.GetItemAmount(craft.itemUsed[1]) > 0
            && !alambicUI.isCraft)
            {
                craftButton.interactable = true;
            }
            else
            {
                craftButton.interactable = false;
            }
        }
        else if (craftState == CraftState.Started)
        {
            TimeSpan timePass = DateTime.Now - craftStartTime;
            float progress = (float)(timePass).TotalSeconds / craft.craftDuration;

            if (progress > 1)
            {
                alambicUI.PlayCraftingSound(false);
                craftState = CraftState.Finished;
                DisplayCraftProgressBar(false);
                recoverButton.interactable = true;
                recoverButton.GetComponent<Image>().enabled = true;
            }
            else
            {
                craftProgressBar.value = progress;
                timePass = TimeSpan.FromSeconds(craft.craftDuration + 1 - timePass.TotalSeconds);
                craftProgressBarText.SetText(string.Format("{0:00}:{1:00}", (int)timePass.TotalMinutes, (int)timePass.Seconds));
            }
        }
        else if (craftState == CraftState.DisplayItemRecover)
        {
            DisplayItemRecover(true);

            if (displayItemRecoverTime > displayItemRecoverDuration)
            {
                DisplayItemRecover(false);
                craftState = CraftState.NotStarted;
                filterImage.enabled = false;
                craftButton.interactable = true;
            }
            else
            {
                displayItemRecoverTime += Time.deltaTime;
            }
        }
    }

    public void CraftRecipeClick()
    {
        AudioManager.instance.PlaySound("QOL_UI_Click");

        craftState = CraftState.Choice;

        alambicUI.SetCraftUISelected(this);

        craftButton.interactable = false;
        filterImage.enabled = true;
        DisplayChoiceButtons(true);
    }

    public void Decline()
    {
        AudioManager.instance.PlaySound("QOL_UI_Click");

        craftState = CraftState.NotStarted;
        craftButton.interactable = true;
        filterImage.enabled = false;
        DisplayChoiceButtons(false);
    }

    public void Accept()
    {
        AudioManager.instance.PlaySound("QOL_UI_Click");

        alambicUI.isCraft = true;
        alambicUI.PlayCraftingSound(true);

        DisplayChoiceButtons(false);

        craftState = CraftState.Started;
        craftStartTime = DateTime.Now;
        PlayerPrefs.SetString("alambicCraft" + AlambicUI.alambicId, craft.name);
        PlayerPrefs.SetString("alambicCraftStart" + AlambicUI.alambicId, craftStartTime.Ticks.ToString());

        DisplayCraftProgressBar(true);
    }

    public void Recover()
    {
        AudioManager.instance.PlaySound("QOL_UI_Click");

        if (PlayerManager.instance.IsEnoughtPlace())
        {
            PlayerManager.instance.AddItems(craft.itemCrafted, 1);
            PlayerManager.instance.experienceHandler.AddXp(craft.xpWon);

            craftState = CraftState.DisplayItemRecover;
            PlayerPrefs.SetString("alambicCraft" + AlambicUI.alambicId, "");

            recoverButton.interactable = false;
            recoverButton.GetComponent<Image>().enabled = false;

            displayItemRecoverTime = 0;

            alambicUI.isCraft = false;
        }
    }

    private void DisplayChoiceButtons(bool display)
    {
        acceptButton.interactable = display;
        acceptButton.GetComponent<Image>().enabled = display;
        declineButton.interactable = display;
        declineButton.GetComponent<Image>().enabled = display;
    }

    private void DisplayCraftProgressBar(bool display)
    {
        craftProgressBar.enabled = display;
        craftProgressBarBackground.enabled = display;
        craftProgressBarFill.enabled = display;
        craftProgressBarText.enabled = display;
    }

    private void DisplayItemRecover(bool display)
    {
        itemRecoverText.enabled = display;
        itemRecoverImage.enabled = display;
    }
}
