using System;
using UnityEngine;
using TMPro;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager Instance { get; private set; }

    [Header("Save")]
    [SerializeField] private string saveKey = "PlayerMoney";

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI moneyText; // drag your HUD TMP text here
    [SerializeField] private string suffix = " €";

    public float Balance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        Balance = PlayerPrefs.GetFloat(saveKey, 0f); // default 0 if missing [web:218]
        Balance = Round2(Balance);
        RefreshUI();
    }

    public void AddMoney(float amount)
    {
        amount = Round2(amount);
        if (amount <= 0f) return;

        Balance = Round2(Balance + amount);
        PlayerPrefs.SetFloat(saveKey, Balance); // stores float [web:214]
        RefreshUI();
    }

    public bool SpendMoney(float amount)
    {
        amount = Round2(amount);
        if (amount <= 0f) return true;
        if (Balance < amount) return false;

        Balance = Round2(Balance - amount);
        PlayerPrefs.SetFloat(saveKey, Balance); // stores float [web:214]
        RefreshUI();
        return true;
    }

    public void RefreshUI()
    {
        if (!moneyText) return;
        moneyText.text = Balance.ToString("0.00") + suffix;
    }

    static float Round2(float v)
    {
        return (float)Math.Round(v, 2, MidpointRounding.AwayFromZero); // 2 decimals [web:225]
    }
}
