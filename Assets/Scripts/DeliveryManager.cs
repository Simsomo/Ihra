using UnityEngine;
using UnityEngine.UI;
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

    private float reachDistanceThreshold = 20f;

    private GameObject currentShop;
    private GameObject currentHouse;
    private LineRenderer shopLine;
    private LineRenderer houseLine;
    private bool isAtShop = false;
    private bool missionActive = false;

    void Start()
    {
        reachDistanceThreshold = 20f;

        CreateLineRenderers();

        if (notificationPanel != null)
            notificationPanel.SetActive(false);

        Debug.Log("=== DeliveryManager Started - Threshold: " + reachDistanceThreshold + " ===");
    }

    void CreateLineRenderers()
    {
        GameObject shopLineObj = new GameObject("ShopLine");
        shopLine = shopLineObj.AddComponent<LineRenderer>();

        if (shopLineMaterial != null)
            shopLine.material = shopLineMaterial;
        else
            shopLine.material = new Material(Shader.Find("Sprites/Default"));

        shopLine.startColor = shopLineColor;
        shopLine.endColor = shopLineColor;
        shopLine.startWidth = lineWidth;
        shopLine.endWidth = lineWidth;
        shopLine.positionCount = 2;
        shopLine.enabled = false;

        Debug.Log("Shop line created");

        GameObject houseLineObj = new GameObject("HouseLine");
        houseLine = houseLineObj.AddComponent<LineRenderer>();

        if (houseLineMaterial != null)
            houseLine.material = houseLineMaterial;
        else
            houseLine.material = new Material(Shader.Find("Sprites/Default"));

        houseLine.startColor = houseLineColor;
        houseLine.endColor = houseLineColor;
        houseLine.startWidth = lineWidth;
        houseLine.endWidth = lineWidth;
        houseLine.positionCount = 2;
        houseLine.enabled = false;

        Debug.Log("House line created");
    }

    public void StartDeliveryMission()
    {
        Debug.Log("========================================");
        Debug.Log("STARTING NEW DELIVERY MISSION");
        Debug.Log("========================================");

        currentShop = GetRandomChild(shopsParent);
        currentHouse = GetRandomChild(deliverableHousesParent);

        if (currentShop != null && currentHouse != null)
        {
            Debug.Log($"SHOP: {currentShop.name} at position {currentShop.transform.position}");
            Debug.Log($"HOUSE: {currentHouse.name} at position {currentHouse.transform.position}");

            // CRITICAL: Shop line enabled FIRST
            shopLine.enabled = true;
            houseLine.enabled = false;
            isAtShop = false;
            missionActive = true;

            Debug.Log("SHOP LINE ENABLED = " + shopLine.enabled);
            Debug.Log("HOUSE LINE ENABLED = " + houseLine.enabled);
            Debug.Log("isAtShop = " + isAtShop);
            Debug.Log("========================================");
        }
        else
        {
            Debug.LogError("Could not find shop or house!");
            if (currentShop == null) Debug.LogError("currentShop is NULL!");
            if (currentHouse == null) Debug.LogError("currentHouse is NULL!");
        }
    }

    GameObject GetRandomChild(Transform parent)
    {
        if (parent == null || parent.childCount == 0)
        {
            Debug.LogError($"Parent {(parent != null ? parent.name : "null")} has no children!");
            return null;
        }

        int randomIndex = Random.Range(0, parent.childCount);
        GameObject child = parent.GetChild(randomIndex).gameObject;
        Debug.Log($"Selected random child: {child.name} from {parent.name}");
        return child;
    }

    void Update()
    {
        if (!missionActive || currentShop == null || currentHouse == null)
            return;

        // PHASE 1: Going to SHOP
        if (!isAtShop && shopLine.enabled)
        {
            shopLine.SetPosition(0, playerCar.position);
            shopLine.SetPosition(1, currentShop.transform.position);

            float distanceToShop = Vector3.Distance(playerCar.position, currentShop.transform.position);

            Debug.Log($"[PHASE 1 - SHOP] Distance: {distanceToShop:F1} / Threshold: {reachDistanceThreshold}");

            if (distanceToShop < reachDistanceThreshold)
            {
                Debug.Log("========================================");
                Debug.Log(">>> REACHED SHOP! <<<");
                Debug.Log("========================================");
                OnReachedShop();
            }
        }
        // PHASE 2: Going to HOUSE (only after collecting from shop)
        else if (isAtShop && houseLine.enabled)
        {
            houseLine.SetPosition(0, playerCar.position);
            houseLine.SetPosition(1, currentHouse.transform.position);

            float distanceToHouse = Vector3.Distance(playerCar.position, currentHouse.transform.position);

            Debug.Log($"[PHASE 2 - HOUSE] Distance: {distanceToHouse:F1} / Threshold: {reachDistanceThreshold}");

            if (distanceToHouse < reachDistanceThreshold)
            {
                Debug.Log("========================================");
                Debug.Log(">>> REACHED HOUSE! <<<");
                Debug.Log("========================================");
                OnReachedHouse();
            }
        }
        else
        {
            Debug.LogWarning($"UNEXPECTED STATE: isAtShop={isAtShop}, shopLine.enabled={shopLine.enabled}, houseLine.enabled={houseLine.enabled}");
        }
    }

    void OnReachedShop()
    {
        Debug.Log($"Order collected from {currentShop.name}!");

        ShowNotification("Order Collected!");

        // Disable shop line, enable house line
        shopLine.enabled = false;
        houseLine.enabled = true;
        isAtShop = true;

        Debug.Log("SWITCHED TO PHASE 2:");
        Debug.Log("  shopLine.enabled = " + shopLine.enabled);
        Debug.Log("  houseLine.enabled = " + houseLine.enabled);
        Debug.Log("  isAtShop = " + isAtShop);
    }

    void OnReachedHouse()
    {
        Debug.Log($"Order delivered to {currentHouse.name}!");

        ShowNotification("Order Delivered!");

        houseLine.enabled = false;

        currentShop = null;
        currentHouse = null;
        isAtShop = false;
        missionActive = false;

        Debug.Log("MISSION COMPLETE - Scheduling next order");

        // THIS LINE schedules the next small phone popup
        PhonePopup phonePopup = FindObjectOfType<PhonePopup>();
        if (phonePopup != null)
        {
            phonePopup.ScheduleNextPopup();  // ← This triggers it!
        }
    }


    void ShowNotification(string message)
    {
        if (notificationPanel != null && notificationText != null)
        {
            notificationText.text = message;
            notificationPanel.SetActive(true);

            CancelInvoke(nameof(HideNotification));
            Invoke(nameof(HideNotification), notificationDuration);

            Debug.Log("Notification shown: " + message);
        }
        else
        {
            Debug.LogWarning("Notification UI not assigned! Message: " + message);
        }
    }

    void HideNotification()
    {
        if (notificationPanel != null)
            notificationPanel.SetActive(false);
    }

    public void CancelDelivery()
    {
        Debug.Log("Delivery mission cancelled");
        shopLine.enabled = false;
        houseLine.enabled = false;
        currentShop = null;
        currentHouse = null;
        isAtShop = false;
        missionActive = false;
        HideNotification();
    }
}
