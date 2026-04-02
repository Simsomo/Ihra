using System;
using UnityEngine;
using TMPro;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager Instance { get; private set; }

    [Header("Save")]
    [SerializeField] private string saveKey = "PlayerMoney";

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI moneyText;
    [SerializeField] private string suffix = " €";

    // Save data structure that includes money AND upgrade levels
    [Serializable]
    private class SaveData
    {
        public float money;
        public int speedLevel = 1;
        public int gripLevel = 1;
        public int deliveryLevel = 1;
        public int bonusLevel = 1;      // NEW: Money bonus (1-7)
        public int frequencyLevel = 1;  // NEW: Order frequency (1-7)
    }

    public float Balance { get; private set; }
    public int SpeedLevel { get; private set; } = 1;
    public int GripLevel { get; private set; } = 1;
    public int DeliveryLevel { get; private set; } = 1;
    public int BonusLevel { get; private set; } = 1;      // NEW
    public int FrequencyLevel { get; private set; } = 1;  // NEW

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
        {
            AddMoney(debugMoneyOnStartAmount);
        }
#endif

        RefreshUI();
    }

#if UNITY_EDITOR
    void Update()
    {
        // Press M in editor play mode to give yourself money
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

    // NEW Bonus methods
    public void SetBonusLevel(int level)
    {
        BonusLevel = Mathf.Clamp(level, 1, 7);
        Save();
    }

    // NEW Frequency methods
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
            bonusLevel = BonusLevel,      // NEW
            frequencyLevel = FrequencyLevel  // NEW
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
            BonusLevel = 1;     // NEW
            FrequencyLevel = 1; // NEW
            Save();
            return;
        }

        string json = PlayerPrefs.GetString(saveKey);

        // Try to load as new format (JSON with upgrades)
        try
        {
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            Balance = Round2(data.money);
            SpeedLevel = Mathf.Clamp(data.speedLevel, 1, 3);
            GripLevel = Mathf.Clamp(data.gripLevel, 1, 3);
            DeliveryLevel = Mathf.Clamp(data.deliveryLevel, 1, 3);
            BonusLevel = Mathf.Clamp(data.bonusLevel, 1, 7);     // NEW
            FrequencyLevel = Mathf.Clamp(data.frequencyLevel, 1, 7); // NEW
        }
        catch
        {
            // Fallback: old format was just a float
            Balance = PlayerPrefs.GetFloat(saveKey, 0f);
            SpeedLevel = 1;
            GripLevel = 1;
            DeliveryLevel = 1;
            BonusLevel = 1;     // NEW
            FrequencyLevel = 1; // NEW
            Save(); // Convert to new format
        }
    }

    private static float Round2(float v)
    {
        return (float)Math.Round(v, 2, MidpointRounding.AwayFromZero);
    }
}