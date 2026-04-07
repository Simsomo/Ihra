using UnityEngine;

public class UpgradeBuilding : MonoBehaviour
{
    [Header("References")]
    public GameObject upgradeWindow;     // UI okno upgradov, ktoré sa zobrazí pri vstupe
    public UpgradeUI upgradeUI;          // Skript UI, ktorý zobrazuje aktuálne levely a ceny
    public CarPhysics carPhysics;        // Skript fyziky auta, kam sa aplikujú vylepšenia
    public DeliveryManager deliveryManager; // Manažér doručení, ktorý sa upravuje

    [Header("Upgrade Costs")]
    public float[] speedCosts = { 500f, 1200f };      // Ceny pre rýchlosť (level 1→2, 2→3)
    public float[] bonusCosts = { 600f, 1200f, 2000f, 3000f, 4500f, 6000f }; // Ceny bonusu (až po level 7)
    public float[] frequencyCosts = { 600f, 1200f, 2000f, 3000f, 4500f, 6000f }; // Ceny frekvencie

    [Header("Base Car Stats")]
    // Level 1 = 19.4 m/s (~70 km/h)
    // Level 2 = 21.7 m/s (~78 km/h)  
    // Level 3 = 23.1 m/s (~83 km/h)  <- hard cap
    public float baseMaxSpeedKmh = 70f;   // Základná maximálna rýchlosť v km/h (level 1)
    public float baseMaxTorque = 75f;     // Základný krútiaci moment
    public float basePowerScale = 0.11f;  // Základný scaling výkonu motora
    public float baseSideFriction = 0.72f; // Základná bočná frikcia (ovplyvňuje drift)
    public float baseRearGripBoost = 1.05f; // Zvýšenie gripu zadných kolies
    public float baseWheelLateralGrip = 1.0f; // Základný grip kolies

    // Rýchlosť v km/h pre jednotlivé levely rýchlosti
    // Level 1 = 70 km/h, Level 2 = 78 km/h, Level 3 = 83 km/h
    [Header("Max Speed Per Level (km/h)")]
    public float[] speedLimitKmh = { 70f, 78f, 83f };

    [Header("Speed Torque Multipliers (Level 1-3)")]
    public float[] speedMultipliers = { 1.0f, 1.21f, 1.57f }; // Multiplikátory pre rýchlosť

    [Header("Money Bonus Multipliers (Level 1-7)")]
    public float[] deliveryMoneyMultipliers = { 1.00f, 1.20f, 1.40f, 1.60f, 1.80f, 2.00f, 2.20f }; // Bonus za doručenie

    [Header("Frequency Multipliers (Level 1-7)")]
    public float[] deliveryFrequencyMultipliers = { 1.00f, 1.10f, 1.25f, 1.40f, 1.60f, 1.80f, 2.00f }; // Frekvencia objednávok

    [Header("Delivery Base Stats")]
    public float baseDeliveryMoney = 3000f;  // Základná odmena za doručenie
    public float baseDeliveryInterval = 15f; // Základný interval medzi objednávkami
    public float maxDeliveryBonus = 9000f;   // Maximálny bonus za doručenie

    private void Awake()
    {
        // Na začiatku hry skryjeme upgrade okno
        if (upgradeWindow != null) upgradeWindow.SetActive(false);
    }

    private void Start()
    {
        // Aplikujeme všetky upgrady podľa uložených levelov
        ApplyAllUpgrades();
    }

    private void OnTriggerEnter(Collider other)
    {
        // Keď hráč vstúpi do triggeru, zobrazíme upgrade UI
        if (!other.CompareTag("Player")) return;

        if (upgradeWindow != null) upgradeWindow.SetActive(true);

        // Obnovíme UI s aktuálnymi cenami a levelmi
        if (upgradeUI != null) upgradeUI.RefreshUI();
    }

    private void OnTriggerExit(Collider other)
    {
        // Keď hráč odíde, skryjeme upgrade UI
        if (!other.CompareTag("Player")) return;

        if (upgradeWindow != null) upgradeWindow.SetActive(false);
    }

    public void UpgradeSpeed()
    {
        // Kontrola MoneyManager
        if (MoneyManager.Instance == null) return;

        int level = MoneyManager.Instance.SpeedLevel;

        // Ak je už max level, nerobíme nič
        if (level >= 3) return;

        // Zistíme cenu pre aktuálny upgrade
        float cost = speedCosts[level - 1];

        // Ak nemáme dosť peňazí, ukončíme
        if (MoneyManager.Instance.Balance < cost || !MoneyManager.Instance.SpendMoney(cost)) return;

        // Zvýšime level rýchlosti
        MoneyManager.Instance.SetSpeedLevel(level + 1);

        // Aplikujeme všetky upgrady
        ApplyAllUpgrades();

        // Obnovíme UI
        upgradeUI?.RefreshUI();
    }

    public void DowngradeSpeed()
    {
        // Kontrola MoneyManager
        if (MoneyManager.Instance == null) return;

        int level = MoneyManager.Instance.SpeedLevel;

        // Ak je už min level, nerobíme nič
        if (level <= 1) return;

        // Vrátime peniaze za downgrade (cena predošlého upgradu)
        float refund = speedCosts[level - 2];

        MoneyManager.Instance.AddMoney(refund);

        // Znížime level
        MoneyManager.Instance.SetSpeedLevel(level - 1);

        // Aplikujeme zmeny
        ApplyAllUpgrades();

        // Obnovíme UI
        upgradeUI?.RefreshUI();
    }

    public void UpgradeBonus()
    {
        if (MoneyManager.Instance == null) return;

        int level = MoneyManager.Instance.BonusLevel;

        if (level >= 7) return;

        float cost = bonusCosts[level - 1];

        if (MoneyManager.Instance.Balance < cost || !MoneyManager.Instance.SpendMoney(cost)) return;

        MoneyManager.Instance.SetBonusLevel(level + 1);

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

    public void UpgradeFrequency()
    {
        if (MoneyManager.Instance == null) return;

        int level = MoneyManager.Instance.FrequencyLevel;

        if (level >= 7) return;

        float cost = frequencyCosts[level - 1];

        if (MoneyManager.Instance.Balance < cost || !MoneyManager.Instance.SpendMoney(cost)) return;

        MoneyManager.Instance.SetFrequencyLevel(level + 1);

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
        // Ak MoneyManager neexistuje, ukončíme
        if (MoneyManager.Instance == null) return;

        // Zabezpečíme, že levely sú v platnom rozsahu
        int speedLevel = Mathf.Clamp(MoneyManager.Instance.SpeedLevel, 1, 3);
        int bonusLevel = Mathf.Clamp(MoneyManager.Instance.BonusLevel, 1, 7);
        int frequencyLevel = Mathf.Clamp(MoneyManager.Instance.FrequencyLevel, 1, 7);

        // Aplikujeme upgrady na fyziku auta
        if (carPhysics != null)
        {
            // Multiplikátor pre rýchlosť podľa levelu
            float speedMult = speedMultipliers[speedLevel - 1];

            // Nastavíme maximálnu rýchlosť podľa levelu (hard cap)
            carPhysics.maxSpeedKmh = speedLimitKmh[speedLevel - 1];

            // Ovplyvníme iba torque a power, nie max speed cap
            carPhysics.maxTorque = baseMaxTorque * speedMult;
            carPhysics.enginePowerScale = basePowerScale * speedMult;

            // Grip zostáva nezmenený (alebo môžeš pridať grip upgrady)
            carPhysics.sideFriction = baseSideFriction;
            carPhysics.rearGripBoost = baseRearGripBoost;

            // Nastavíme grip všetkých kolies
            for (int i = 0; i < carPhysics.wheels.Length; i++)
                carPhysics.wheels[i].lateralGrip = baseWheelLateralGrip;
        }

        // Nastavíme základnú odmenu za doručenie
        if (deliveryManager != null)
        {
            deliveryManager.baseZ = baseDeliveryMoney;
        }

        // Nastavíme frekvenciu objednávok cez PhonePopup
        if (PhonePopup.Instance != null)
        {
            float freqMult = deliveryFrequencyMultipliers[frequencyLevel - 1];
            PhonePopup.Instance.SetFrequencyMultiplier(freqMult);
        }
    }
}