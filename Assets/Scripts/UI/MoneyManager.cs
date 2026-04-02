using System;
using UnityEngine;
using TMPro;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager Instance { get; private set; }

    [Header("Save")]
    [SerializeField] private string saveKey = "PlayerMoney";
    public string SaveKey => saveKey;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI moneyText;
    [SerializeField] private string suffix = " €";

    [Serializable]
    private class SaveData
    {
        public float money;
        public int speedLevel = 1;
        public int gripLevel = 1;
        public int deliveryLevel = 1;
        public int bonusLevel = 1;
        public int frequencyLevel = 1;
    }

    public float Balance { get; private set; }
    public int SpeedLevel { get; private set; } = 1;
    public int GripLevel { get; private set; } = 1;
    public int DeliveryLevel { get; private set; } = 1;
    public int BonusLevel { get; private set; } = 1;
    public int FrequencyLevel { get; private set; } = 1;

#if UNITY_EDITOR
    [Header("Debug / Cheats")]
    [SerializeField] private bool giveDebugMoneyOnStart = false;
    [SerializeField] private float debugMoneyOnStartAmount = 0f;
    [SerializeField] private float debugKeyAmount = 1000f;
    [SerializeField] private KeyCode debugMoneyKey = KeyCode.M;
#endif

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Load();

#if UNITY_EDITOR
        if (giveDebugMoneyOnStart && debugMoneyOnStartAmount > 0f)
            AddMoney(debugMoneyOnStartAmount);
#endif

        RefreshUI();
    }

#if UNITY_EDITOR
    void Update()
    {
        if (Input.GetKeyDown(debugMoneyKey) && debugKeyAmount > 0f)
        {
            AddMoney(debugKeyAmount);
            Debug.Log($"[MoneyManager] Cheat: added {debugKeyAmount:F2}€");
        }
    }
#endif

    public void AddMoney(float amount)
    {
        amount = Round2(amount);
        if (amount <= 0f) return;

        Balance = Round2(Balance + amount);
        Save();
        RefreshUI();
    }

    public bool SpendMoney(float amount)
    {
        amount = Round2(amount);
        if (amount <= 0f) return true;
        if (Balance < amount) return false;

        Balance = Round2(Balance - amount);
        Save();
        RefreshUI();
        return true;
    }

    public void SetSpeedLevel(int level)
    {
        SpeedLevel = Mathf.Clamp(level, 1, 3);
        Save();
    }

    public void SetGripLevel(int level)
    {
        GripLevel = Mathf.Clamp(level, 1, 3);
        Save();
    }

    public void SetDeliveryLevel(int level)
    {
        DeliveryLevel = Mathf.Clamp(level, 1, 3);
        Save();
    }

    public void SetBonusLevel(int level)
    {
        BonusLevel = Mathf.Clamp(level, 1, 7);
        Save();
    }

    public void SetFrequencyLevel(int level)
    {
        FrequencyLevel = Mathf.Clamp(level, 1, 7);
        Save();
    }

    public void RefreshUI()
    {
        if (!moneyText) return;
        moneyText.text = Balance.ToString("0.00") + suffix;
    }

    private void Save()
    {
        SaveData data = new SaveData
        {
            money = Balance,
            speedLevel = SpeedLevel,
            gripLevel = GripLevel,
            deliveryLevel = DeliveryLevel,
            bonusLevel = BonusLevel,
            frequencyLevel = FrequencyLevel
        };

        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(saveKey, json);
        PlayerPrefs.Save();
    }

    private void Load()
    {
        if (!PlayerPrefs.HasKey(saveKey))
        {
            Balance = 0f;
            SpeedLevel = 1;
            GripLevel = 1;
            DeliveryLevel = 1;
            BonusLevel = 1;
            FrequencyLevel = 1;
            Save();
            return;
        }

        string json = PlayerPrefs.GetString(saveKey);

        try
        {
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            Balance = Round2(data.money);
            SpeedLevel = Mathf.Clamp(data.speedLevel, 1, 3);
            GripLevel = Mathf.Clamp(data.gripLevel, 1, 3);
            DeliveryLevel = Mathf.Clamp(data.deliveryLevel, 1, 3);
            BonusLevel = Mathf.Clamp(data.bonusLevel, 1, 7);
            FrequencyLevel = Mathf.Clamp(data.frequencyLevel, 1, 7);
        }
        catch
        {
            Balance = PlayerPrefs.GetFloat(saveKey, 0f);
            SpeedLevel = 1;
            GripLevel = 1;
            DeliveryLevel = 1;
            BonusLevel = 1;
            FrequencyLevel = 1;
            Save();
        }
    }

    private static float Round2(float v)
    {
        return (float)Math.Round(v, 2, MidpointRounding.AwayFromZero);
    }
}