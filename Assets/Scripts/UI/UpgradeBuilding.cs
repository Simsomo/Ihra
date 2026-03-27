using UnityEngine;

public class UpgradeBuilding : MonoBehaviour
{
    [Header("References")]
    public GameObject upgradeWindow;
    public UpgradeUI upgradeUI;
    public CarPhysics carPhysics;
    public MonoBehaviour deliveryManager;

    [Header("Upgrade Costs (Level 1→2, Level 2→3)")]
    public float[] speedCosts = { 500f, 1200f };
    public float[] gripCosts = { 400f, 1000f };
    public float[] deliveryCosts = { 600f, 1500f };

    [Header("Base Car Stats")]
    public float baseMaxSpeed = 40f;
    public float baseMaxTorque = 620f;
    public float basePowerScale = 1.2f;
    public float baseSideFriction = 0.30f;
    public float baseRearGripBoost = 1.10f;
    public float baseWheelLateralGrip = 1.0f;

    [Header("Speed Multipliers (Level 1, 2, 3)")]
    public float[] speedMultipliers = { 1.0f, 1.18f, 1.38f };

    [Header("Grip Multipliers (Level 1, 2, 3)")]
    public float[] gripMultipliers = { 1.0f, 1.12f, 1.26f };

    [Header("Delivery Bonus Multipliers (Level 1, 2, 3)")]
    public float[] deliveryMoneyMultipliers = { 1.0f, 1.25f, 1.55f };
    public float[] deliveryFrequencyMultipliers = { 1.0f, 1.20f, 1.45f };

    [Header("Delivery Base Stats")]
    public float baseDeliveryMoney = 50f;
    public float baseDeliveryInterval = 15f;

    private void Start()
    {
        if (upgradeWindow != null)
            upgradeWindow.SetActive(false);

        ApplyAllUpgrades();
    }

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

    #region Upgrade Methods

    public void UpgradeSpeed()
    {
        if (MoneyManager.Instance == null) return;

        int currentLevel = MoneyManager.Instance.SpeedLevel;
        if (currentLevel >= 3) return;

        int index = currentLevel - 1;
        float cost = speedCosts[index];

        // Check if player has enough money
        if (MoneyManager.Instance.Balance < cost)
        {
            Debug.Log($"Not enough money! Need {cost:F2}€, have {MoneyManager.Instance.Balance:F2}€");
            return;
        }

        if (!MoneyManager.Instance.SpendMoney(cost)) return;

        MoneyManager.Instance.SetSpeedLevel(currentLevel + 1);
        ApplyAllUpgrades();

        if (upgradeUI != null)
            upgradeUI.OnUpgradePurchased();
    }

    public void UpgradeGrip()
    {
        if (MoneyManager.Instance == null) return;

        int currentLevel = MoneyManager.Instance.GripLevel;
        if (currentLevel >= 3) return;

        int index = currentLevel - 1;
        float cost = gripCosts[index];

        if (MoneyManager.Instance.Balance < cost)
        {
            Debug.Log($"Not enough money! Need {cost:F2}€, have {MoneyManager.Instance.Balance:F2}€");
            return;
        }

        if (!MoneyManager.Instance.SpendMoney(cost)) return;

        MoneyManager.Instance.SetGripLevel(currentLevel + 1);
        ApplyAllUpgrades();

        if (upgradeUI != null)
            upgradeUI.OnUpgradePurchased();
    }

    public void UpgradeDeliveryBonus()
    {
        if (MoneyManager.Instance == null) return;

        int currentLevel = MoneyManager.Instance.DeliveryLevel;
        if (currentLevel >= 3) return;

        int index = currentLevel - 1;
        float cost = deliveryCosts[index];

        if (MoneyManager.Instance.Balance < cost)
        {
            Debug.Log($"Not enough money! Need {cost:F2}€, have {MoneyManager.Instance.Balance:F2}€");
            return;
        }

        if (!MoneyManager.Instance.SpendMoney(cost)) return;

        MoneyManager.Instance.SetDeliveryLevel(currentLevel + 1);
        ApplyAllUpgrades();

        if (upgradeUI != null)
            upgradeUI.OnUpgradePurchased();
    }

    #endregion

    #region Downgrade Methods (NEW)

    public void DowngradeSpeed()
    {
        if (MoneyManager.Instance == null) return;

        int currentLevel = MoneyManager.Instance.SpeedLevel;
        if (currentLevel <= 1) return; // Can't downgrade below level 1

        // Refund the cost of the current level
        int refundIndex = currentLevel - 2; // Level 2→refund index 0, Level 3→refund index 1
        float refund = speedCosts[refundIndex];

        MoneyManager.Instance.AddMoney(refund);
        MoneyManager.Instance.SetSpeedLevel(currentLevel - 1);
        ApplyAllUpgrades();

        Debug.Log($"Speed downgraded to level {currentLevel - 1}. Refunded {refund:F2}€");

        if (upgradeUI != null)
            upgradeUI.OnUpgradePurchased();
    }

    public void DowngradeGrip()
    {
        if (MoneyManager.Instance == null) return;

        int currentLevel = MoneyManager.Instance.GripLevel;
        if (currentLevel <= 1) return;

        int refundIndex = currentLevel - 2;
        float refund = gripCosts[refundIndex];

        MoneyManager.Instance.AddMoney(refund);
        MoneyManager.Instance.SetGripLevel(currentLevel - 1);
        ApplyAllUpgrades();

        Debug.Log($"Grip downgraded to level {currentLevel - 1}. Refunded {refund:F2}€");

        if (upgradeUI != null)
            upgradeUI.OnUpgradePurchased();
    }

    public void DowngradeDeliveryBonus()
    {
        if (MoneyManager.Instance == null) return;

        int currentLevel = MoneyManager.Instance.DeliveryLevel;
        if (currentLevel <= 1) return;

        int refundIndex = currentLevel - 2;
        float refund = deliveryCosts[refundIndex];

        MoneyManager.Instance.AddMoney(refund);
        MoneyManager.Instance.SetDeliveryLevel(currentLevel - 1);
        ApplyAllUpgrades();

        Debug.Log($"Delivery bonus downgraded to level {currentLevel - 1}. Refunded {refund:F2}€");

        if (upgradeUI != null)
            upgradeUI.OnUpgradePurchased();
    }

    #endregion

    private void ApplyAllUpgrades()
    {
        if (MoneyManager.Instance == null) return;

        int speedLevel = Mathf.Clamp(MoneyManager.Instance.SpeedLevel, 1, 3);
        int gripLevel = Mathf.Clamp(MoneyManager.Instance.GripLevel, 1, 3);
        int deliveryLevel = Mathf.Clamp(MoneyManager.Instance.DeliveryLevel, 1, 3);

        if (carPhysics != null)
        {
            float speedMult = speedMultipliers[speedLevel - 1];
            float gripMult = gripMultipliers[gripLevel - 1];

            carPhysics.maxSpeed = baseMaxSpeed * speedMult;
            carPhysics.maxTorque = baseMaxTorque * speedMult;
            carPhysics.enginePowerScale = basePowerScale * speedMult;

            carPhysics.sideFriction = baseSideFriction * gripMult;
            carPhysics.rearGripBoost = baseRearGripBoost * gripMult;

            for (int i = 0; i < carPhysics.wheels.Length; i++)
            {
                carPhysics.wheels[i].lateralGrip = baseWheelLateralGrip * gripMult;
            }
        }

        if (deliveryManager != null)
        {
            float moneyMult = deliveryMoneyMultipliers[deliveryLevel - 1];
            float freqMult = deliveryFrequencyMultipliers[deliveryLevel - 1];
        }
    }
}