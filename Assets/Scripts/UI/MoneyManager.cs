using System;
using UnityEngine;
using TMPro;

public class MoneyManager : MonoBehaviour
{
    // Singleton inötancia, aby sa k MoneyManageru dalo dostaù glob·lne
    public static MoneyManager Instance { get; private set; }

    [Header("Save")]
    [SerializeField] private string saveKey = "PlayerMoney";
    public string SaveKey => saveKey;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI moneyText;
    [SerializeField] private string suffix = " Ä";

    [Serializable]
    private class SaveData
    {
        // D·ta, ktorÈ sa bud˙ ukladaù do PlayerPrefs cez JSON
        public float money;
        public int speedLevel = 1;
        public int gripLevel = 1;
        public int deliveryLevel = 1;
        public int bonusLevel = 1;
        public int frequencyLevel = 1;
    }

    // Aktu·lny zostatok hr·Ëa
    public float Balance { get; private set; }

    // Upgrady / levely
    public int SpeedLevel { get; private set; } = 1;
    public int GripLevel { get; private set; } = 1;
    public int DeliveryLevel { get; private set; } = 1;
    public int BonusLevel { get; private set; } = 1;
    public int FrequencyLevel { get; private set; } = 1;

#if UNITY_EDITOR
    [Header("Debug / Cheaty")]
    [SerializeField] private bool giveDebugMoneyOnStart = false;
    [SerializeField] private float debugMoneyOnStartAmount = 0f;
    [SerializeField] private float debugKeyAmount = 1000f;
    [SerializeField] private KeyCode debugMoneyKey = KeyCode.M;
#endif

    void Awake()
    {
        // Singleton ochrana:
        // ak uû existuje in· inötancia, t˙to zniËÌme
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Tento objekt sa nezniËÌ pri naËÌtanÌ Ôalöej scÈny
        DontDestroyOnLoad(gameObject);

        // NaËÌtame uloûenÈ d·ta
        Load();

#if UNITY_EDITOR
        // Voliteæn˝ cheat: prid· peniaze pri ötarte hry v editore
        if (giveDebugMoneyOnStart && debugMoneyOnStartAmount > 0f)
            AddMoney(debugMoneyOnStartAmount);
#endif

        // Aktualizujeme UI text
        RefreshUI();
    }

#if UNITY_EDITOR
    void Update()
    {
        // Debug kl·vesa na pridanie peÚazÌ poËas testovania
        if (Input.GetKeyDown(debugMoneyKey) && debugKeyAmount > 0f)
        {
            AddMoney(debugKeyAmount);
            Debug.Log($"[MoneyManager] Cheat: added {debugKeyAmount:F2}Ä");
        }
    }
#endif

    public void AddMoney(float amount)
    {
        // Zaokr˙hlime na 2 desatinnÈ miesta
        amount = Round2(amount);

        // Z·pornÈ alebo nulovÈ hodnoty ignorujeme
        if (amount <= 0f) return;

        // Prid·me peniaze do balance
        Balance = Round2(Balance + amount);

        // UloûÌme a obnovÌme UI
        Save();
        RefreshUI();
    }

    public bool SpendMoney(float amount)
    {
        // Zaokr˙hlenie na 2 desatinnÈ miesta
        amount = Round2(amount);

        // Ak je suma 0 alebo menej, niË netreba mÌÚaù
        if (amount <= 0f) return true;

        // Ak hr·Ë nem· dosù peÚazÌ, vr·time false
        if (Balance < amount) return false;

        // OdpoËÌtame peniaze
        Balance = Round2(Balance - amount);

        // UloûÌme a obnovÌme UI
        Save();
        RefreshUI();
        return true;
    }

    public void SetSpeedLevel(int level)
    {
        // Speed level mÙûe byù len od 1 do 3
        SpeedLevel = Mathf.Clamp(level, 1, 3);
        Save();
    }

    public void SetGripLevel(int level)
    {
        // Grip level mÙûe byù len od 1 do 3
        GripLevel = Mathf.Clamp(level, 1, 3);
        Save();
    }

    public void SetDeliveryLevel(int level)
    {
        // Delivery level mÙûe byù len od 1 do 3
        DeliveryLevel = Mathf.Clamp(level, 1, 3);
        Save();
    }

    public void SetBonusLevel(int level)
    {
        // Bonus level mÙûe byù len od 1 do 7
        BonusLevel = Mathf.Clamp(level, 1, 7);
        Save();
    }

    public void SetFrequencyLevel(int level)
    {
        // Frequency level mÙûe byù len od 1 do 7
        FrequencyLevel = Mathf.Clamp(level, 1, 7);
        Save();
    }

    public void RefreshUI()
    {
        // Ak nie je priraden˝ UI text, niË nerobÌme
        if (!moneyText) return;

        // ZobrazÌme aktu·lny zostatok s 2 desatinn˝mi miestami
        moneyText.text = Balance.ToString("0.00") + suffix;
    }

    private void Save()
    {
        // VytvorÌme save objekt s aktu·lnymi d·tami
        SaveData data = new SaveData
        {
            money = Balance,
            speedLevel = SpeedLevel,
            gripLevel = GripLevel,
            deliveryLevel = DeliveryLevel,
            bonusLevel = BonusLevel,
            frequencyLevel = FrequencyLevel
        };

        // Prevedieme save d·ta do JSON stringu
        string json = JsonUtility.ToJson(data);

        // UloûÌme JSON do PlayerPrefs pod dan˝m save key
        PlayerPrefs.SetString(saveKey, json);
        PlayerPrefs.Save();
    }

    private void Load()
    {
        // Ak save eöte neexistuje, nastavÌme default hodnoty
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
            // Pok˙sime sa naËÌtaù JSON save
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
            // Fallback pre star˝ save form·t,
            // kde mohla byù uloûen· len float hodnota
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
        // Zaokr˙hlenie na 2 desatinnÈ miesta
        return (float)Math.Round(v, 2, MidpointRounding.AwayFromZero);
    }
}