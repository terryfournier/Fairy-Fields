using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RequestUI : MonoBehaviour
{
    [SerializeField] private Image background;
    [SerializeField] private Button acceptButton;
    [SerializeField] private Image itemRequest;
    [SerializeField] private TMP_Text amountText;
    [SerializeField] private TMP_Text rewardText;
    [SerializeField] private TMP_Text plpppReward;
 
    [NonSerialized] public Request request;
    [NonSerialized] public RequestPanel requestPanel;
    [NonSerialized] public int id;

    private void Start()
    {
        background.sprite = request.background;
        itemRequest.sprite = Sprite.Create(request.itemRequest.itemSprite, new Rect(0, 0, request.itemRequest.itemSprite.width,
            request.itemRequest.itemSprite.height), Vector2.zero);
        amountText.SetText((request.amount * PlayerManager.instance.PlayerLevel).ToString());
        rewardText.SetText((request.reward * PlayerManager.instance.PlayerLevel).ToString());
        plpppReward.SetText("1");
    }

    private void Update()
    {
        if (amountText.text != (request.amount * PlayerManager.instance.PlayerLevel).ToString())
        {
            amountText.SetText((request.amount * PlayerManager.instance.PlayerLevel).ToString());
            rewardText.SetText((request.reward * PlayerManager.instance.PlayerLevel).ToString());
        }

        if (PlayerManager.instance.GetItemAmount(request.itemRequest) >= request.amount * PlayerManager.instance.PlayerLevel)
        {
            acceptButton.interactable = true;
        }
        else
        {
            acceptButton.interactable = false;
        }
    }

    public void Accept()
    {
        if (PlayerManager.instance.GetItemAmount(request.itemRequest) >= request.amount * PlayerManager.instance.PlayerLevel)
        {
            AudioManager.instance.PlaySound("QOL_UI_Click");

            PlayerManager.instance.RemoveItem(request.itemRequest, request.amount * PlayerManager.instance.PlayerLevel);
            PlayerManager.instance.AddDragonScale(request.reward * PlayerManager.instance.PlayerLevel);
            PlayerManager.instance.Addplppp(1);
            PlayerManager.instance.experienceHandler.AddXp(request.xpWon * PlayerManager.instance.PlayerLevel);
            requestPanel.RequestFinish(id);
            Destroy(gameObject);
        } 
    }
}
