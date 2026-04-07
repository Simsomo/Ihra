using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeUI : MonoBehaviour
{
    [Header("Speed Upgrade")]
    [SerializeField] private GameObject[] speedLevelIndicators;   // Vizuálne indikátory levelu rýchlosti
    [SerializeField] private Button speedUpgradeButton;           // Tlačidlo na zvýšenie rýchlosti
    [SerializeField] private Button speedDowngradeButton;         // Tlačidlo na zníženie rýchlosti
    [SerializeField] private TMP_Text speedCostText;              // Text zobrazujúci cenu upgradu rýchlosti

    [Header("Bonus Upgrade")]
    [SerializeField] private GameObject[] bonusLevelIndicators;   // Vizuálne indikátory levelu bonusu
    [SerializeField] private Button bonusUpgradeButton;           // Tlačidlo na zvýšenie bonusu
    [SerializeField] private Button bonusDowngradeButton;         // Tlačidlo na zníženie bonusu
    [SerializeField] private TMP_Text bonusCostText;              // Text zobrazujúci cenu upgradu bonusu

    [Header("Frequency Upgrade")]
    [SerializeField] private GameObject[] frequencyLevelIndicators; // Vizuálne indikátory levelu frekvencie
    [SerializeField] private Button frequencyUpgradeButton;         // Tlačidlo na zvýšenie frekvencie
    [SerializeField] private Button frequencyDowngradeButton;       // Tlačidlo na zníženie frekvencie
    [SerializeField] private TMP_Text frequencyCostText;            // Text zobrazujúci cenu upgradu frekvencie

    [Header("References")]
    [SerializeField] private UpgradeBuilding upgradeBuilding;     // Referencia na skript, ktorý reálne vykonáva upgrady

    [Header("Colors")]
    [SerializeField] private Color activeColor = new Color(0.3f, 0.7f, 1f, 1f);     // Farba aktívneho level indikátora
    [SerializeField] private Color inactiveColor = new Color(0.5f, 0.5f, 0.5f, 0.3f); // Farba neaktívneho indikátora

    private const int MaxSpeedLevel = 3;      // Maximálny level pre rýchlosť
    private const int MaxDeliveryLevel = 7;   // Maximálny level pre bonus a frekvenciu

    private void Awake()
    {
        // Upozornenie do konzoly, ak nie je nastavený UpgradeBuilding
        if (upgradeBuilding == null)
            Debug.LogWarning("UpgradeUI: UpgradeBuilding reference not set!");
    }

    private void OnEnable()
    {
        // Keď sa UI zapne, hneď sa obnoví jeho obsah
        RefreshUI();
    }

    public void RefreshUI()
    {
        // Ak neexistuje MoneyManager alebo UpgradeBuilding, nemáme z čoho čítať dáta
        if (MoneyManager.Instance == null || upgradeBuilding == null) return;

        // Získame aktuálne levely a obmedzíme ich na povolený rozsah
        int speedLevel = Mathf.Clamp(MoneyManager.Instance.SpeedLevel, 1, MaxSpeedLevel);
        int bonusLevel = Mathf.Clamp(MoneyManager.Instance.BonusLevel, 1, MaxDeliveryLevel);
        int frequencyLevel = Mathf.Clamp(MoneyManager.Instance.FrequencyLevel, 1, MaxDeliveryLevel);

        // SPEED
        UpdateLevelIndicators(speedLevelIndicators, speedLevel, MaxSpeedLevel);
        UpdateUpgradeButton(speedUpgradeButton, speedCostText, speedLevel, MaxSpeedLevel, upgradeBuilding.speedCosts);
        UpdateDowngradeButton(speedDowngradeButton, speedLevel, 1);

        // BONUS
        UpdateLevelIndicators(bonusLevelIndicators, bonusLevel, MaxDeliveryLevel);
        UpdateUpgradeButton(bonusUpgradeButton, bonusCostText, bonusLevel, MaxDeliveryLevel, upgradeBuilding.bonusCosts);
        UpdateDowngradeButton(bonusDowngradeButton, bonusLevel, 1);

        // FREQUENCY
        UpdateLevelIndicators(frequencyLevelIndicators, frequencyLevel, MaxDeliveryLevel);
        UpdateUpgradeButton(frequencyUpgradeButton, frequencyCostText, frequencyLevel, MaxDeliveryLevel, upgradeBuilding.frequencyCosts);
        UpdateDowngradeButton(frequencyDowngradeButton, frequencyLevel, 1);
    }

    private void UpdateLevelIndicators(GameObject[] indicators, int currentLevel, int maxLevel)
    {
        // Ak pole indikátorov neexistuje alebo je prázdne, skončíme
        if (indicators == null || indicators.Length == 0) return;

        // Istota, že currentLevel bude v správnom rozsahu
        currentLevel = Mathf.Clamp(currentLevel, 1, maxLevel);

        // Prepočítame level na hodnotu od 0 do 1
        float t = (currentLevel - 1f) / (maxLevel - 1f);

        // Zistíme, koľko indikátorov má byť aktívnych
        int activeCount = Mathf.FloorToInt(t * indicators.Length + 0.0001f);

        // Prejdeme všetky indikátory a zmeníme ich farbu podľa toho,
        // či majú byť aktívne alebo neaktívne
        for (int i = 0; i < indicators.Length; i++)
        {
            if (indicators[i] == null) continue;

            Image img = indicators[i].GetComponent<Image>();
            if (img == null) continue;

            img.color = i < activeCount ? activeColor : inactiveColor;
        }
    }

    private void UpdateUpgradeButton(Button button, TMP_Text costText, int currentLevel, int maxLevel, float[] costs)
    {
        // Ak chýba button alebo pole cien, nič nerobíme
        if (button == null || costs == null || costs.Length == 0) return;

        // Ak je upgrade už na maxime, tlačidlo vypneme a zobrazíme MAX
        if (currentLevel >= maxLevel)
        {
            button.interactable = false;

            if (costText != null)
                costText.text = "MAX";

            return;
        }

        // Zistíme index ceny podľa aktuálneho levelu
        int costIndex = Mathf.Clamp(currentLevel - 1, 0, costs.Length - 1);
        float cost = costs[costIndex];

        // Skontrolujeme, či má hráč dosť peňazí
        bool canAfford = MoneyManager.Instance.Balance >= cost;

        // Tlačidlo bude aktívne len ak si hráč upgrade môže dovoliť
        button.interactable = canAfford;

        if (costText != null)
        {
            // Zobrazíme cenu
            costText.text = cost.ToString("0") + " €";

            // Ak hráč má peniaze, text bude biely, inak červený
            costText.color = canAfford ? Color.white : Color.red;
        }
    }

    private void UpdateDowngradeButton(Button button, int currentLevel, int minLevel)
    {
        // Ak button neexistuje, nič nerobíme
        if (button == null) return;

        // Downgrade je možný len ak je level vyšší než minimum
        button.interactable = currentLevel > minLevel;
    }

    // Metódy pre kliknutia na tlačidlá v UI
    public void OnSpeedUpgradeClicked() => upgradeBuilding?.UpgradeSpeed();
    public void OnSpeedDowngradeClicked() => upgradeBuilding?.DowngradeSpeed();

    public void OnBonusUpgradeClicked() => upgradeBuilding?.UpgradeBonus();
    public void OnBonusDowngradeClicked() => upgradeBuilding?.DowngradeBonus();

    public void OnFrequencyUpgradeClicked() => upgradeBuilding?.UpgradeFrequency();
    public void OnFrequencyDowngradeClicked() => upgradeBuilding?.DowngradeFrequency();
}