using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Sprout : MonoBehaviour
{
    [SerializeField] private SproutList sproutList;

    [NonSerialized] public Farmland farmland;

    private Animator animator;
    public SO_Sprout sprout;
    public DateTime startDateTime;
    private GameObject uiElement;

    public bool isSeeded = false;
    public bool isGrowthFinished = false;
    public bool isDrowProgressBar = false;
    public BoxCollider2D ProgressBarCollider;

    private float progressBarDeltaPosition = 0.9f;
    private float dropUi01DeltaPosition = 0.06f;
    private float dropUi02DeltaPosition = -0.58f;
    public bool dropIsDraw = false;
    public float dropDrawTime = 2f;
    public float dropTimer = 0;
    GameObject dropUiElement01;
    GameObject dropUiElement02;

    // Called when the script is initialized.
    // This function is used to set up the initial state of the object.

    public void LoadSaveData()
    {
        animator = transform.GetComponent<Animator>();

        GetComponent<SpriteRenderer>().sortingOrder = farmland.sortingNumber;

        if (PlayerPrefs.GetInt("FarmlandIsSeeded" + farmland.id) == 1)
        {
            isSeeded = true;
            isGrowthFinished = false;

            string sproutName = PlayerPrefs.GetString("FarmlandSproutName" + farmland.id);
            for (int i = 0; i < sproutList.list.Count; i++)
            {
                if (sproutList.list[i].sproutName == sproutName)
                {
                    sprout = sproutList.list[i];
                    break;
                }
            }

            startDateTime = new DateTime(long.Parse(PlayerPrefs.GetString("FarmlandSproutStart" + farmland.id)));

            animator.runtimeAnimatorController = sprout.animatorController;
            animator.SetInteger("step", 0);
        }
    }

    // Called every frame.
    // This function is used to update the state of the object.
    private void Update()
    {
        if (dropIsDraw)
        {
            dropTimer += Time.deltaTime;


            if (dropTimer >= dropDrawTime)
            {
                dropIsDraw = false;
                dropTimer = 0;
                UIHook[] uiHook = GetComponents<UIHook>();
                uiHook[1].UnhookUIElement();
                uiHook[2].UnhookUIElement();
            }
            else
            {
                dropUiElement01.transform.position = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * dropUi01DeltaPosition + Vector3.up * 0.5f * dropTimer);
                dropUiElement02.transform.position = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * dropUi02DeltaPosition + Vector3.up * 0.5f * dropTimer);
                dropUiElement01.GetComponent<Image>().color = new Color(1, 1, 1, 1 - dropTimer / dropDrawTime);
                dropUiElement01.GetComponentInChildren<TMP_Text>().color = new Color(1, 1, 1, 1 - dropTimer / dropDrawTime);
                dropUiElement02.GetComponent<Image>().color = new Color(1, 1, 1, 1 - dropTimer / dropDrawTime);
                dropUiElement02.GetComponentInChildren<TMP_Text>().color = new Color(1, 1, 1, 1 - dropTimer / dropDrawTime);
            }
        }

        if (isDrowProgressBar && isSeeded)
        {
            UpdateProgressBar();
        }

        if (!isSeeded || isGrowthFinished)
        {
            return;
        }

        UpdateStape();
    }

    // Plants a seed in the object.
    // This function is used to initialize the growth process.
    public void PlantSeed(SO_Seed seed)
    {
        if (isSeeded)
        {
            return;
        }

        if (PlayerManager.instance.GetItemAmount(seed.seedItem) <= 0)
        {
            return;
        }

        AudioManager.instance.PlaySound("Landscape_Planting");

        PlayerManager.instance.RemoveItem(seed.seedItem, 1);
        isSeeded = true;
        isGrowthFinished = false;
        sprout = seed.sprout;
        startDateTime = DateTime.Now;

        animator.runtimeAnimatorController = seed.sprout.animatorController;
        animator.SetInteger("step", 0);

        PlayerPrefs.SetInt("FarmlandIsSeeded" + farmland.id, 1);
        PlayerPrefs.SetString("FarmlandSproutName" + farmland.id, sprout.sproutName);
        PlayerPrefs.SetString("FarmlandSproutStart" + farmland.id, startDateTime.Ticks.ToString());
    }

    // Harvests the plant.
    // This function is used to reset the object's state after the growth process is complete.
    public void HarvestPlante()
    {
        if (!isSeeded || !isGrowthFinished)
        {
            return;
        }

        if (!PlayerManager.instance.IsEnoughtPlace(2))
        {
            return;
        }

        AudioManager.instance.PlaySound("QOL_Gameplay_Collect");

        int drop01 = UnityEngine.Random.Range(0, 2);
        int drop02 = UnityEngine.Random.Range(0, 2);

        PlayerManager.instance.AddItems(sprout.drops[drop01], 1);
        PlayerManager.instance.AddItems(sprout.drops[drop02], 1);

        PlayerManager.instance.experienceHandler.AddXp(sprout.xpWon);

        UIHook[] uiHook = GetComponents<UIHook>();

        dropUiElement01 = uiHook[1].HookUIElement();
        dropUiElement01.transform.position = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * dropUi01DeltaPosition);
        dropUiElement01.GetComponent<Image>().sprite = sprout.dropSprites[drop01];

        dropUiElement02 = uiHook[2].HookUIElement();
        dropUiElement02.transform.position = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * dropUi02DeltaPosition);
        dropUiElement02.GetComponent<Image>().sprite = sprout.dropSprites[drop02];

        dropIsDraw = true;
        dropTimer = 0;

        animator.runtimeAnimatorController = null;
        isSeeded = false;
        sprout = null;

        PlayerPrefs.SetInt("FarmlandIsSeeded" + farmland.id, 0);
    }

    // Updates the current stage of the plant's growth.
    // This function is used to animate the growth process.
    private void UpdateStape()
    {
        TimeSpan timePass = DateTime.Now - startDateTime;

        if (timePass.TotalSeconds >= sprout.growthDuration)
        {
            isGrowthFinished = true;

            if (animator.GetInteger("step") != 2)
            {
                animator.SetInteger("step", 2);
            }
        }
        else
        {
            int stape = (int)(timePass.TotalSeconds / (sprout.growthDuration / (2)));
            animator.SetInteger("step", stape);
        }
    }

    // Updates the progress bar.
    // This function is used to display the progress of the growth process.
    private void UpdateProgressBar()
    {
        TimeSpan timePass = DateTime.Now - startDateTime;
        float progressBarValue = (float)(timePass).TotalSeconds / (float)sprout.growthDuration;

        if (progressBarValue <= 1)
        {
            uiElement.transform.position = Camera.main.WorldToScreenPoint(transform.position + Vector3.down * progressBarDeltaPosition);
            uiElement.GetComponent<Slider>().value = progressBarValue;
            TMP_Text text = uiElement.GetComponentInChildren<TMP_Text>();
            TimeSpan ts = TimeSpan.FromSeconds(sprout.growthDuration + 1 - timePass.TotalSeconds);
            text.SetText(string.Format("{0:00}:{1:00}", (int)ts.TotalMinutes, (int)ts.Seconds));
        }
        else
        {
            DisableDisplayProgressBar();
        }
    }

    // Enables the display of the progress bar.
    // This function is used to show the progress bar on the UI.
    public void EnableDisplayProgressBar()
    {
        isDrowProgressBar = true;
        UIHook uiHook = GetComponent<UIHook>();
        uiElement = uiHook.HookUIElement();
        uiElement.transform.position = Camera.main.WorldToScreenPoint(transform.position + Vector3.down * progressBarDeltaPosition);
        ProgressBarCollider = uiElement.GetComponent<BoxCollider2D>();
        uiElement.GetComponent<FarmlandProgressBar>().sprout = this;
    }

    // Disables the display of the progress bar.
    // This function is used to hide the progress bar on the UI.
    public void DisableDisplayProgressBar()
    {
        isDrowProgressBar = false;
        GetComponent<UIHook>().UnhookUIElement();
        ProgressBarCollider = null;
    }
}
