using System;
using System.Collections;
using UnityEngine;
using TMPro;

public class DeliveryManager : MonoBehaviour
{
    [Header("Location References")]
    public Transform shopsParent;                // Parent transform obsahujúci všetky obchody
    public Transform deliverableHousesParent;    // Parent transform s domami, kam sa doručuje
    public Transform playerCar;                  // Referencia na auto hráča

    [Header("Line Settings")]
    public Material shopLineMaterial;            // Materiál pre čiaru k obchodu
    public Material houseLineMaterial;           // Materiál pre čiaru k domu
    public Color shopLineColor = Color.yellow;   // Farba čiary k obchodu
    public Color houseLineColor = Color.green;   // Farba čiary k domu
    public float lineWidth = 0.5f;               // Šírka čiar navigácie

    [Header("Notification UI")]
    public GameObject notificationPanel;         // Panel notifikácie
    public TextMeshProUGUI notificationText;     // Text notifikácie
    public float notificationDuration = 2f;      // Doba zobrazenia notifikácie

    [Header("Finish Screen (Scene Reference)")]
    public FinishScreenAnimato finishScreen;     // Animácia ukončenia misie

    [Header("Money Formula Inputs")]
    public float baseZ = 15f;   // Základ z pre výpočet odmien (5-25€ náhodne)

    [Header("After Finish -> Phone")]
    public float phoneDelayAfterFinishScreen = 2.5f; // Oneskorenie po ukončení misie pred novou objednávkou

    private float missionStartTime;               // Čas začiatku misie
    private Vector3 shopPickupPos;                // Pozícia obchodu (vyzdvihnutie)

    private GameObject currentShop;               // Aktuálny obchod pre misiu
    private GameObject currentHouse;              // Aktuálny dom pre doručenie
    private LineRenderer shopLine;                // Čiara navigácie k obchodu
    private LineRenderer houseLine;               // Čiara navigácie k domu
    private bool isAtShop;                        // Či už hráč vyzdvihol objednávku
    private bool missionActive;                   // Či je misia aktívna

    private Coroutine phoneRoutine;               // Referencia na coroutine plánovania telefónu

    void Start()
    {
        // Vytvoríme LineRenderer komponenty pre navigáciu
        CreateLineRenderers();

        // Pripojíme event handler pre ukončenie finish screenu
        if (finishScreen == null)
            Debug.LogError("FinishScreenAnimator reference not assigned!");
        else
        {
            finishScreen.OnHidden -= HandleFinishHidden;
            finishScreen.OnHidden += HandleFinishHidden;
        }

        // Skryjeme notifikačný panel na začiatku
        if (notificationPanel)
            notificationPanel.SetActive(false);
    }

    void OnDestroy()
    {
        // Odpojíme event handler, aby nedošlo k memory leak
        if (finishScreen != null)
            finishScreen.OnHidden -= HandleFinishHidden;
    }

    void CreateLineRenderers()
    {
        // Vytvoríme dve LineRenderer čiaru k obchodu a k domu
        shopLine = CreateLine("ShopLine", shopLineMaterial, shopLineColor);
        houseLine = CreateLine("HouseLine", houseLineMaterial, houseLineColor);
    }

    LineRenderer CreateLine(string name, Material mat, Color col)
    {
        // Vytvoríme nový GameObject pre LineRenderer
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(transform);

        // Pridáme LineRenderer komponent
        LineRenderer lr = obj.AddComponent<LineRenderer>();

        // Nastavíme materiál (ak nie je, použijeme default)
        lr.material = mat ? mat : new Material(Shader.Find("Sprites/Default"));

        // Nastavíme šírku čiary
        lr.startWidth = lr.endWidth = lineWidth;

        // LineRenderer bude mať 2 body (od auta po cieľ)
        lr.positionCount = 2;
        lr.enabled = false;

        // Použijeme world space koordináty
        lr.useWorldSpace = true;

        // Nastavíme farbu cez gradient
        lr.colorGradient = new Gradient
        {
            colorKeys = new[]
            {
                new GradientColorKey(col, 0),
                new GradientColorKey(col, 1)
            }
        };

        return lr;
    }

    public void StartDeliveryMission()
    {
        // Ak je už misia aktívna, nerobíme nič
        if (missionActive) return;

        // Zastavíme všetky telefónne popupy
        if (PhonePopup.Instance != null)
            PhonePopup.Instance.StopAllPopups();

        // Zastavíme coroutine plánovania telefónu
        if (phoneRoutine != null)
        {
            StopCoroutine(phoneRoutine);
            phoneRoutine = null;
        }

        // Náhodne vyberieme obchod a dom
        currentShop = GetRandomChild(shopsParent);
        currentHouse = GetRandomChild(deliverableHousesParent);

        // Ak chýba obchod alebo dom, misia sa nespustí
        if (!currentShop || !currentHouse)
        {
            Debug.LogError("Mission start failed: shop or house missing");
            return;
        }

        // Zaznamenáme čas začiatku a pozíciu obchodu
        missionStartTime = Time.time;
        shopPickupPos = currentShop.transform.position;

        // Zobrazíme čiaru k obchodu, skryjeme čiaru k domu
        shopLine.enabled = true;
        houseLine.enabled = false;

        // Označíme stav misie
        isAtShop = false;
        missionActive = true;

        Debug.Log("Delivery mission STARTED");
    }

    GameObject GetRandomChild(Transform parent)
    {
        // Vyberie náhodné dieťa z parent transformu
        if (parent && parent.childCount > 0)
            return parent.GetChild(UnityEngine.Random.Range(0, parent.childCount)).gameObject;
        return null;
    }

    void Update()
    {
        // Ak nie je aktívna misia alebo chýba auto, nič nerobíme
        if (!missionActive || !playerCar) return;

        Vector3 carPos = playerCar.position; // Aktuálna pozícia auta

        if (!isAtShop)
        {
            // Fáza 1: Cesta k obchodu
            shopLine.SetPositions(new[] { carPos, currentShop.transform.position });

            // Ak sme dosť blízko obchodu, prejdeme do fázy 2
            if (Vector3.Distance(carPos, currentShop.transform.position) < 15f)
                OnReachedShop();
        }
        else
        {
            // Fáza 2: Cesta k domu
            houseLine.SetPositions(new[] { carPos, currentHouse.transform.position });

            // Ak sme dosť blízko domu, dokončíme misiu
            if (Vector3.Distance(carPos, currentHouse.transform.position) < 15f)
                OnReachedHouse();
        }
    }

    void OnReachedShop()
    {
        Debug.Log("Reached SHOP");
        ShowNotification("Order Collected!");

        // Skryjeme čiaru k obchodu, zobrazíme čiaru k domu
        shopLine.enabled = false;
        houseLine.enabled = true;

        isAtShop = true;
    }

    void OnReachedHouse()
    {
        Debug.Log("Reached HOUSE");
        ShowNotification("Delivery Complete!");

        // Vypočítame vzdialenosť v km (pre výpočet odmien)
        float cKm = Vector3.Distance(shopPickupPos, currentHouse.transform.position) / 1000f;  // m -> km

        // **PRESNÝ VZORec** a = [z + (z*b) + (c*0.05)*b]
        float earnedMoney = CalculateMoney(cKm);

        // Pridáme peniaze do MoneyManager
        if (MoneyManager.Instance != null)
            MoneyManager.Instance.AddMoney(earnedMoney);

        float timeSec = Time.time - missionStartTime; // Celkový čas misie

        // Zobrazíme finish screen s výsledkami
        ShowFinishScreen(timeSec, cKm, earnedMoney);

        // Resetujeme misiu
        ResetMission();
    }

    /// <summary>
    /// PRECÍZNY VZOREC: a = [z + (z*b) + (c*0.05)*b], zaokrúhlené na 2 desatinné
    /// z = 5-25€ náhodne, b = BonusLevel 1-7 → 0-1.5, c = km od shopu po dom
    /// </summary>
    float CalculateMoney(float cKm)
    {
        // Základ z (5-25€) - náhodne
        float z = UnityEngine.Random.Range(5f, 25f);

        // Bonus b podľa levelu (1-7 → 0-1.5)
        int bonusLevel = MoneyManager.Instance != null ? MoneyManager.Instance.BonusLevel : 1;
        float b = Mathf.Lerp(0f, 1.5f, (bonusLevel - 1f) / 6f);

        // Celkový zisk a
        float a = z + (z * b) + ((cKm * 0.05f) * b);

        // Zaokrúhlime na 2 desatinné miesta
        return (float)Math.Round(a, 2, MidpointRounding.AwayFromZero);
    }

    void ShowFinishScreen(float timeSec, float distKm, float money)
    {
        if (finishScreen == null) return;

        // Nastavíme hodnoty pre finish screen animáciu
        finishScreen.testMissionTimeSec = timeSec;
        finishScreen.testDistanceKm = distKm;
        finishScreen.earnedMoney = money;  // Pridaj toto pole do FinishScreenAnimator ak chýba

        // Spustíme animáciu
        finishScreen.Play();
    }

    void HandleFinishHidden()
    {
        // Keď sa finish screen schová, naplánujeme novú objednávku
        if (phoneRoutine != null)
            StopCoroutine(phoneRoutine);

        phoneRoutine = StartCoroutine(DelayThenSchedulePhone());
    }

    IEnumerator DelayThenSchedulePhone()
    {
        // Počkáme pred naplánovaním novej objednávky
        yield return new WaitForSeconds(phoneDelayAfterFinishScreen);

        // Naplánujeme novú objednávku cez PhonePopup
        if (PhonePopup.Instance != null)
            PhonePopup.Instance.ScheduleNextPopup();

        phoneRoutine = null;
    }

    void ResetMission()
    {
        // Vyčistíme stav misie
        currentShop = null;
        currentHouse = null;
        missionActive = false;
        isAtShop = false;
    }

    void ShowNotification(string msg)
    {
        if (!notificationPanel || !notificationText) return;

        // Zobrazíme notifikáciu
        notificationText.text = msg;
        notificationPanel.SetActive(true);

        // Zrušíme predchádzajúci timer a spustíme nový
        CancelInvoke(nameof(HideNotification));
        Invoke(nameof(HideNotification), notificationDuration);
    }

    void HideNotification()
    {
        if (notificationPanel)
            notificationPanel.SetActive(false);
    }
}