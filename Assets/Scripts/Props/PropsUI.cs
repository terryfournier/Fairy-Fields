using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PropsUI : MonoBehaviour
{
    private PropsDestructable propsInfo;
    [SerializeField] private TMP_Text propsText;
    [SerializeField] private TMP_Text noMoneyText;

    private float originAlphaNoMoneyText;
    private Vector3 originPosNoMoneyText;

    private void Start()
    {
        propsText.text = propsInfo.Price.ToString();

        originAlphaNoMoneyText = noMoneyText.color.a;
        originPosNoMoneyText = noMoneyText.transform.position;
        noMoneyText.color = new Color(noMoneyText.color.r, noMoneyText.color.g, noMoneyText.color.b, 0);
    }

    private void Update()
    {
        if (noMoneyText.color.a > 0)
        {
            UpdateNoMoneyText();
        }
    }

    private void UpdateNoMoneyText()
    {
        noMoneyText.transform.position += Vector3.up * 100 * Time.deltaTime;
        float alpha = noMoneyText.color.a - 0.5f * Time.deltaTime;

        noMoneyText.color = new Color(noMoneyText.color.r, noMoneyText.color.g, noMoneyText.color.b, alpha);
    }

    private void RestartNoMoneyText()
    {
        noMoneyText.transform.position = originPosNoMoneyText;
        noMoneyText.color = new Color(noMoneyText.color.r, noMoneyText.color.g, noMoneyText.color.b, originAlphaNoMoneyText);
    }

    public void SetInfo(PropsDestructable _props)
    {
        propsInfo = _props;
    }

    public void Accept()
    {
        propsInfo.tryDestroy();

        if (!propsInfo.IsDestructable())
        {
            RestartNoMoneyText();
        }
    }
}
