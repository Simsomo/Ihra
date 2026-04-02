using System;
using System.Collections;
using UnityEngine;
using TMPro;

public class DeliveryManager : MonoBehaviour
{
    [Header("Location References")]
    public Transform shopsParent;
    public Transform deliverableHousesParent;
    public Transform playerCar;

    [Header("Line Settings")]
    public Material shopLineMaterial;
    public Material houseLineMaterial;
    public Color shopLineColor = Color.yellow;
    public Color houseLineColor = Color.green;
    public float lineWidth = 0.5f;

    [Header("Notification UI")]
    public GameObject notificationPanel;
    public TextMeshProUGUI notificationText;
    public float notificationDuration = 2f;

    [Header("Finish Screen (Scene Reference)")]
    public FinishScreenAnimato finishScreen;

    [Header("Money Formula Inputs")]
    public float baseZ = 15f;   // Základ z (5-25€) - teraz náhodné v CalculateMoney

    [Header("After Finish -> Phone")]
    public float phoneDelayAfterFinishScreen = 2.5f;

    private float missionStartTime;
    private Vector3 shopPickupPos;

    private GameObject currentShop;
    private GameObject currentHouse;
    private LineRenderer shopLine;
    private LineRenderer houseLine;
    private bool isAtShop;
    private bool missionActive;

    private Coroutine phoneRoutine;

    void Start()
    {
        CreateLineRenderers();

        if (finishScreen == null)
            Debug.LogError("FinishScreenAnimator reference not assigned!");
        else
        {
            finishScreen.OnHidden -= HandleFinishHidden;
            finishScreen.OnHidden += HandleFinishHidden;
        }

        if (notificationPanel)
            notificationPanel.SetActive(false);
    }

    void OnDestroy()
    {
        if (finishScreen != null)
            finishScreen.OnHidden -= HandleFinishHidden;
    }

    void CreateLineRenderers()
    {
        shopLine = CreateLine("ShopLine", shopLineMaterial, shopLineColor);
        houseLine = CreateLine("HouseLine", houseLineMaterial, houseLineColor);
    }

    LineRenderer CreateLine(string name, Material mat, Color col)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(transform);

        LineRenderer lr = obj.AddComponent<LineRenderer>();
        lr.material = mat ? mat : new Material(Shader.Find("Sprites/Default"));
        lr.startWidth = lr.endWidth = lineWidth;
        lr.positionCount = 2;
        lr.enabled = false;
        lr.useWorldSpace = true;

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
        if (missionActive) return;

        if (PhonePopup.Instance != null)
            PhonePopup.Instance.StopAllPopups();

        if (phoneRoutine != null)
        {
            StopCoroutine(phoneRoutine);
            phoneRoutine = null;
        }

        currentShop = GetRandomChild(shopsParent);
        currentHouse = GetRandomChild(deliverableHousesParent);

        if (!currentShop || !currentHouse)
        {
            Debug.LogError("Mission start failed: shop or house missing");
            return;
        }

        missionStartTime = Time.time;
        shopPickupPos = currentShop.transform.position;

        shopLine.enabled = true;
        houseLine.enabled = false;

        isAtShop = false;
        missionActive = true;

        Debug.Log("Delivery mission STARTED");
    }

    GameObject GetRandomChild(Transform parent)
    {
        if (parent && parent.childCount > 0)
            return parent.GetChild(UnityEngine.Random.Range(0, parent.childCount)).gameObject;
        return null;
    }

    void Update()
    {
        if (!missionActive || !playerCar) return;

        Vector3 carPos = playerCar.position;

        if (!isAtShop)
        {
            shopLine.SetPositions(new[] { carPos, currentShop.transform.position });
            if (Vector3.Distance(carPos, currentShop.transform.position) < 15f)
                OnReachedShop();
        }
        else
        {
            houseLine.SetPositions(new[] { carPos, currentHouse.transform.position });
            if (Vector3.Distance(carPos, currentHouse.transform.position) < 15f)
                OnReachedHouse();
        }
    }

    void OnReachedShop()
    {
        Debug.Log("Reached SHOP");
        ShowNotification("Order Collected!");
        shopLine.enabled = false;
        houseLine.enabled = true;
        isAtShop = true;
    }

    void OnReachedHouse()
    {
        Debug.Log("Reached HOUSE");
        ShowNotification("Delivery Complete!");

        // Tvoja cesta = vzdialenosť od shopu po dom
        float cKm = Vector3.Distance(shopPickupPos, currentHouse.transform.position) / 1000f;  // m -> km

        // **PRESNÝ VZORec** a = [z + (z*b) + (c*0.05)*b]
        float earnedMoney = CalculateMoney(cKm);
        if (MoneyManager.Instance != null)
            MoneyManager.Instance.AddMoney(earnedMoney);

        float timeSec = Time.time - missionStartTime;
        ShowFinishScreen(timeSec, cKm, earnedMoney);
        ResetMission();
    }

    /// <summary>
    /// PRECÍZNY VZOREC: a = [z + (z*b) + (c*0.05)*b], zaokrúhlené na 2 desatinné
    /// z = 5-25€ náhodne, b = BonusLevel 1-7 → 0-1.5, c = km od shopu po dom
    /// </summary>
    float CalculateMoney(float cKm)
    {
        // Základ z (5-25€)
        float z = UnityEngine.Random.Range(5f, 25f);

        // Bonus b podľa levelu (1-7 → 0-1.5)
        int bonusLevel = MoneyManager.Instance != null ? MoneyManager.Instance.BonusLevel : 1;
        float b = Mathf.Lerp(0f, 1.5f, (bonusLevel - 1f) / 6f);

        // Celkový zisk a
        float a = z + (z * b) + ((cKm * 0.05f) * b);
        return (float)Math.Round(a, 2, MidpointRounding.AwayFromZero);
    }

    void ShowFinishScreen(float timeSec, float distKm, float money)
    {
        if (finishScreen == null) return;

        finishScreen.testMissionTimeSec = timeSec;
        finishScreen.testDistanceKm = distKm;
        finishScreen.earnedMoney = money;  // Pridaj toto pole do FinishScreenAnimator ak chýba
        finishScreen.Play();
    }

    void HandleFinishHidden()
    {
        if (phoneRoutine != null)
            StopCoroutine(phoneRoutine);

        phoneRoutine = StartCoroutine(DelayThenSchedulePhone());
    }

    IEnumerator DelayThenSchedulePhone()
    {
        yield return new WaitForSeconds(phoneDelayAfterFinishScreen);

        if (PhonePopup.Instance != null)
            PhonePopup.Instance.ScheduleNextPopup();

        phoneRoutine = null;
    }

    void ResetMission()
    {
        currentShop = null;
        currentHouse = null;
        missionActive = false;
        isAtShop = false;
    }

    void ShowNotification(string msg)
    {
        if (!notificationPanel || !notificationText) return;

        notificationText.text = msg;
        notificationPanel.SetActive(true);
        CancelInvoke(nameof(HideNotification));
        Invoke(nameof(HideNotification), notificationDuration);
    }

    void HideNotification()
    {
        if (notificationPanel)
            notificationPanel.SetActive(false);
    }
}