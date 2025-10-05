using System;
using UnityEngine;
using UnityEngine.UI;

public class ExperienceHandler : MonoBehaviour
{
    [SerializeField] private Slider xpBar;
    [SerializeField] public float m_currentXp;
    [SerializeField] private float m_maxXp;

    private void Start()
    {
        m_currentXp = PlayerPrefs.GetFloat("CurrentXp", 0);

        m_maxXp = GetMaxXP();
    }

    private void Update()
    {
        xpBar.value = m_currentXp / m_maxXp;
        if (IsLevelPass())
        {
            PlayerManager.instance.PlayerLevel++;
            m_currentXp -= m_maxXp;

            m_maxXp = GetMaxXP();
        }
    }

    private void OnApplicationQuit()
    {
        PlayerPrefs.SetFloat("CurrentXp", m_currentXp);
    }

    private float GetMaxXP()
    {
        return 100 + ((1.0f / 16.0f) * ((float)PlayerManager.instance.PlayerLevel * (float)PlayerManager.instance.PlayerLevel)) * 100.0f;
    }


    private bool IsLevelPass()
    {
        return m_currentXp >= m_maxXp;
    }

    public void AddXp(float _xpAmount)
    {
        m_currentXp += _xpAmount;
        xpBar.value = m_currentXp / m_maxXp;
    }

    public void ResetXp()
    {
        m_currentXp = 0;
        xpBar.value = m_currentXp / m_maxXp;
    }
}
