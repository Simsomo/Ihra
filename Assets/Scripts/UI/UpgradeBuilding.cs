using UnityEngine;

public class UpgradeBuilding : MonoBehaviour
{
    [Header("References")]
    public GameObject upgradeWindow;
    public UpgradeUI upgradeUI;
    public CarPhysics carPhysics;
    public DeliveryManager deliveryManager;

    [Header("Upgrade Costs")]
    public float[] speedCosts = { 500f, 1200f };
    public float[] bonusCosts = { 600f, 1200f, 2000f, 3000f, 4500f, 6000f };
    public float[] frequencyCosts = { 600f, 1200f, 2000f, 3000f, 4500f, 6000f };

    [Header("Base Car Stats")]
    public float baseMaxSpeed = 40f;
    public float baseMaxTorque = 620f;
    public float basePowerScale = 1.2f;
    public float baseSideFriction = 0.30f;
    public float baseRearGripBoost = 1.10f;
    public float baseWheelLateralGrip = 1.0f;

    [Header("Speed Multipliers (Level 1-3)")]
    public float[] speedMultipliers = { 1.0f, 1.18f, 1.38f };

    [Header("Money Bonus Multipliers (Level 1-7)")]
    public float[] deliveryMoneyMultipliers = { 1.00f, 1.20f, 1.40f, 1.60f, 1.80f, 2.00f, 2.20f };

    [Header("Frequency Multipliers (Level 1-7)")]
    public float[] deliveryFrequencyMultipliers = { 1.00f, 1.10f, 1.25f, 1.40f, 1.60f, 1.80f, 2.00f };

    [Header("Delivery Base Stats")]
    public float baseDeliveryMoney = 3000f;
    public float baseDeliveryInterval = 15f;
    public float maxDeliveryBonus = 9000f;

    private void Awake()
    {
        if (upgradeWindow != null) upgradeWindow.SetActive(false);
    }

    private void Start()
    {
        ApplyAllUpgrades();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (upgradeWindow != null) upgradeWindow.SetActive(true);
        if (upgradeUI != null) upgradeUI.RefreshUI();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (upgradeWindow != null) upgradeWindow.SetActive(false);
    }

    // SPEED
    public void UpgradeSpeed()
    {
        if (MoneyManager.Instance == null) return;
        int level = MoneyManager.Instance.SpeedLevel;
        if (level >= 3) return;
        float cost = speedCosts[level - 1];
        if (MoneyManager.Instance.Balance < cost || !MoneyManager.Instance.SpendMoney(cost)) return;
        MoneyManager.Instance.SetSpeedLevel(level + 1);  // OK - existuje
        ApplyAllUpgrades();
        upgradeUI?.RefreshUI();
    }

    public void DowngradeSpeed()
    {
        if (MoneyManager.Instance == null) return;
        int level = MoneyManager.Instance.SpeedLevel;
        if (level <= 1) return;
        float refund = speedCosts[level - 2];
        MoneyManager.Instance.AddMoney(refund);
        MoneyManager.Instance.SetSpeedLevel(level - 1);
        ApplyAllUpgrades();
        upgradeUI?.RefreshUI();
    }

    // BONUS (NOVÉ - namiesto DeliveryLevel)
    public void UpgradeBonus()
    {
        if (MoneyManager.Instance == null) return;
        int level = MoneyManager.Instance.BonusLevel;  // NOVÉ pole
        if (level >= 7) return;
        float cost = bonusCosts[level - 1];
        if (MoneyManager.Instance.Balance < cost || !MoneyManager.Instance.SpendMoney(cost)) return;
        MoneyManager.Instance.SetBonusLevel(level + 1);  // NOVÁ metóda
        ApplyAllUpgrades();
        upgradeUI?.RefreshUI();
    }

    public void DowngradeBonus()
    {
        if (MoneyManager.Instance == null) return;
        int level = MoneyManager.Instance.BonusLevel;
        if (level <= 1) return;
        float refund = bonusCosts[level - 2];
        MoneyManager.Instance.AddMoney(refund);
        MoneyManager.Instance.SetBonusLevel(level - 1);
        ApplyAllUpgrades();
        upgradeUI?.RefreshUI();
    }

    // FREQUENCY (NOVÉ - namiesto DeliveryLevel)
    public void UpgradeFrequency()
    {
        if (MoneyManager.Instance == null) return;
        int level = MoneyManager.Instance.FrequencyLevel;  // NOVÉ pole
        if (level >= 7) return;
        float cost = frequencyCosts[level - 1];
        if (MoneyManager.Instance.Balance < cost || !MoneyManager.Instance.SpendMoney(cost)) return;
        MoneyManager.Instance.SetFrequencyLevel(level + 1);  // NOVÁ metóda
        ApplyAllUpgrades();
        upgradeUI?.RefreshUI();
    }

    public void DowngradeFrequency()
    {
        if (MoneyManager.Instance == null) return;
        int level = MoneyManager.Instance.FrequencyLevel;
        if (level <= 1) return;
        float refund = frequencyCosts[level - 2];
        MoneyManager.Instance.AddMoney(refund);
        MoneyManager.Instance.SetFrequencyLevel(level - 1);
        ApplyAllUpgrades();
        upgradeUI?.RefreshUI();
    }

    private void ApplyAllUpgrades()
    {
        if (MoneyManager.Instance == null) return;

        int speedLevel = Mathf.Clamp(MoneyManager.Instance.SpeedLevel, 1, 3);
        int bonusLevel = Mathf.Clamp(MoneyManager.Instance.BonusLevel, 1, 7);     // NOVÉ
        int frequencyLevel = Mathf.Clamp(MoneyManager.Instance.FrequencyLevel, 1, 7);  // NOVÉ

        // 1) Car physics
        if (carPhysics != null)
        {
            float speedMult = speedMultipliers[speedLevel - 1];
            carPhysics.maxSpeed = baseMaxSpeed * speedMult;
            carPhysics.maxTorque = baseMaxTorque * speedMult;
            carPhysics.enginePowerScale = basePowerScale * speedMult;
            carPhysics.sideFriction = baseSideFriction;
            carPhysics.rearGripBoost = baseRearGripBoost;
            for (int i = 0; i < carPhysics.wheels.Length; i++)
                carPhysics.wheels[i].lateralGrip = baseWheelLateralGrip;
        }

        // 2) Money bonus → DeliveryManager (použije BonusLevel v CalculateMoney)
        if (deliveryManager != null)
        {
            // baseZ sa už nepoužíva - CalculateMoney má vlastný Random(5-25)
            // Zachovať pre kompatibilitu
            deliveryManager.baseZ = baseDeliveryMoney;
        }

        // 3) Frequency → PhonePopup
        if (PhonePopup.Instance != null)
        {
            float freqMult = deliveryFrequencyMultipliers[frequencyLevel - 1];
            PhonePopup.Instance.SetFrequencyMultiplier(freqMult);
        }
    }
}