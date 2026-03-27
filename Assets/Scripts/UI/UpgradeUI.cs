using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeUI : MonoBehaviour
{
    [Header("Speed Upgrade")]
    [SerializeField] private GameObject[] speedLevelIndicators;
    [SerializeField] private Button speedUpgradeButton;
    [SerializeField] private Button speedDowngradeButton;
    [SerializeField] private TextMeshProUGUI speedCostText;

    [Header("Bonus Upgrade")]
    [SerializeField] private GameObject[] bonusLevelIndicators;
    [SerializeField] private Button bonusUpgradeButton;
    [SerializeField] private Button bonusDowngradeButton;
    [SerializeField] private TextMeshProUGUI bonusCostText;

    [Header("Frequency Upgrade")]
    [SerializeField] private GameObject[] frequencyLevelIndicators;
    [SerializeField] private Button frequencyUpgradeButton;
    [SerializeField] private Button frequencyDowngradeButton;
    [SerializeField] private TextMeshProUGUI frequencyCostText;

    [Header("References")]
    [SerializeField] private UpgradeBuilding upgradeBuilding;
    [SerializeField] private GameObject upgradeWindow; // NEW: UI window reference

    [Header("Colors")]
    [SerializeField] private Color activeColor = new Color(0.3f, 0.7f, 1f, 1f);
    [SerializeField] private Color inactiveColor = new Color(0.5f, 0.5f, 0.5f, 0.3f);

    // NEW: Trigger functionality
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (upgradeWindow != null)
            upgradeWindow.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (upgradeWindow != null)
            upgradeWindow.SetActive(false);
    }

    private void OnEnable()
    {
        RefreshUI();
    }

    public void RefreshUI()
    {
        if (MoneyManager.Instance == null) return;

        // Update speed UI
        UpdateLevelIndicators(speedLevelIndicators, MoneyManager.Instance.SpeedLevel);
        UpdateUpgradeButton(speedUpgradeButton, speedCostText,
            MoneyManager.Instance.SpeedLevel, upgradeBuilding.speedCosts);
        UpdateDowngradeButton(speedDowngradeButton, MoneyManager.Instance.SpeedLevel,
            upgradeBuilding.speedCosts);

        // Update bonus UI
        UpdateLevelIndicators(bonusLevelIndicators, MoneyManager.Instance.DeliveryLevel);
        UpdateUpgradeButton(bonusUpgradeButton, bonusCostText,
            MoneyManager.Instance.DeliveryLevel, upgradeBuilding.deliveryCosts);
        UpdateDowngradeButton(bonusDowngradeButton, MoneyManager.Instance.DeliveryLevel,
            upgradeBuilding.deliveryCosts);

        // Update frequency UI
        UpdateLevelIndicators(frequencyLevelIndicators, MoneyManager.Instance.DeliveryLevel);
        UpdateUpgradeButton(frequencyUpgradeButton, frequencyCostText,
            MoneyManager.Instance.DeliveryLevel, upgradeBuilding.deliveryCosts);
        UpdateDowngradeButton(frequencyDowngradeButton, MoneyManager.Instance.DeliveryLevel,
            upgradeBuilding.deliveryCosts);
    }

    private void UpdateLevelIndicators(GameObject[] indicators, int currentLevel)
    {
        for (int i = 0; i < indicators.Length; i++)
        {
            if (indicators[i] == null) continue;

            Image img = indicators[i].GetComponent<Image>();
            if (img != null)
            {
                img.color = (i < currentLevel) ? activeColor : inactiveColor;
            }
        }
    }

    private void UpdateUpgradeButton(Button button, TextMeshProUGUI costText,
        int currentLevel, float[] costs)
    {
        if (button == null) return;

        if (currentLevel >= 3)
        {
            button.interactable = false;
            if (costText != null)
                costText.text = "MAX";
            return;
        }

        int index = currentLevel - 1;
        float cost = costs[index];

        bool hasEnoughMoney = (MoneyManager.Instance.Balance >= cost);
        button.interactable = hasEnoughMoney;

        if (costText != null)
        {
            costText.text = cost.ToString("0") + " €";
            costText.color = hasEnoughMoney ? Color.white : Color.red;
        }
    }

    private void UpdateDowngradeButton(Button button, int currentLevel, float[] costs)
    {
        if (button == null) return;

        button.interactable = (currentLevel > 1);
    }

    public void OnUpgradePurchased()
    {
        RefreshUI();
    }
}