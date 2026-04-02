using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeUI : MonoBehaviour
{
    [Header("Speed Upgrade")]
    [SerializeField] private GameObject[] speedLevelIndicators;
    [SerializeField] private Button speedUpgradeButton;
    [SerializeField] private Button speedDowngradeButton;
    [SerializeField] private TMP_Text speedCostText;

    [Header("Bonus Upgrade")]
    [SerializeField] private GameObject[] bonusLevelIndicators;
    [SerializeField] private Button bonusUpgradeButton;
    [SerializeField] private Button bonusDowngradeButton;
    [SerializeField] private TMP_Text bonusCostText;

    [Header("Frequency Upgrade")]
    [SerializeField] private GameObject[] frequencyLevelIndicators;
    [SerializeField] private Button frequencyUpgradeButton;
    [SerializeField] private Button frequencyDowngradeButton;
    [SerializeField] private TMP_Text frequencyCostText;

    [Header("References")]
    [SerializeField] private UpgradeBuilding upgradeBuilding;

    [Header("Colors")]
    [SerializeField] private Color activeColor = new Color(0.3f, 0.7f, 1f, 1f);
    [SerializeField] private Color inactiveColor = new Color(0.5f, 0.5f, 0.5f, 0.3f);

    private const int MaxSpeedLevel = 3;
    private const int MaxDeliveryLevel = 7;

    private void Awake()
    {
        if (upgradeBuilding == null)
            Debug.LogWarning("UpgradeUI: UpgradeBuilding reference not set!");
    }

    private void OnEnable()
    {
        RefreshUI();
    }

    public void RefreshUI()
    {
        if (MoneyManager.Instance == null || upgradeBuilding == null) return;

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
        if (indicators == null || indicators.Length == 0) return;

        currentLevel = Mathf.Clamp(currentLevel, 1, maxLevel);
        float t = (currentLevel - 1f) / (maxLevel - 1f);
        int activeCount = Mathf.FloorToInt(t * indicators.Length + 0.0001f);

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
        if (button == null || costs == null || costs.Length == 0) return;

        if (currentLevel >= maxLevel)
        {
            button.interactable = false;
            if (costText != null) costText.text = "MAX";
            return;
        }

        int costIndex = Mathf.Clamp(currentLevel - 1, 0, costs.Length - 1);
        float cost = costs[costIndex];
        bool canAfford = MoneyManager.Instance.Balance >= cost;

        button.interactable = canAfford;
        if (costText != null)
        {
            costText.text = cost.ToString("0") + " €";
            costText.color = canAfford ? Color.white : Color.red;
        }
    }

    private void UpdateDowngradeButton(Button button, int currentLevel, int minLevel)
    {
        if (button == null) return;
        button.interactable = currentLevel > minLevel;
    }

    public void OnSpeedUpgradeClicked() => upgradeBuilding?.UpgradeSpeed();
    public void OnSpeedDowngradeClicked() => upgradeBuilding?.DowngradeSpeed();
    public void OnBonusUpgradeClicked() => upgradeBuilding?.UpgradeBonus();
    public void OnBonusDowngradeClicked() => upgradeBuilding?.DowngradeBonus();
    public void OnFrequencyUpgradeClicked() => upgradeBuilding?.UpgradeFrequency();
    public void OnFrequencyDowngradeClicked() => upgradeBuilding?.DowngradeFrequency();
}