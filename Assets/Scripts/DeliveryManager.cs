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

    [Header("Phone System")]
    public GameObject telefonPrefab;  // ← DRAG "Telefon prefab" HERE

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

        Debug.Log("=== DeliveryManager Started ===");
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
    }

    public void StartDeliveryMission()
    {
        Debug.Log("=== STARTING MISSION ===");

        currentShop = GetRandomChild(shopsParent);
        currentHouse = GetRandomChild(deliverableHousesParent);

        if (currentShop != null && currentHouse != null)
        {
            Debug.Log($"SHOP: {currentShop.name}");
            Debug.Log($"HOUSE: {currentHouse.name}");

            shopLine.enabled = true;
            houseLine.enabled = false;
            isAtShop = false;
            missionActive = true;
        }
        else
        {
            Debug.LogError("Could not find shop or house!");
        }
    }

    GameObject GetRandomChild(Transform parent)
    {
        if (parent == null || parent.childCount == 0)
        {
            Debug.LogError($"Parent has no children!");
            return null;
        }

        int randomIndex = Random.Range(0, parent.childCount);
        return parent.GetChild(randomIndex).gameObject;
    }

    void Update()
    {
        if (!missionActive || currentShop == null || currentHouse == null)
            return;

        if (!isAtShop && shopLine.enabled)
        {
            shopLine.SetPosition(0, playerCar.position);
            shopLine.SetPosition(1, currentShop.transform.position);

            float distanceToShop = Vector3.Distance(playerCar.position, currentShop.transform.position);

            if (distanceToShop < reachDistanceThreshold)
            {
                OnReachedShop();
            }
        }
        else if (isAtShop && houseLine.enabled)
        {
            houseLine.SetPosition(0, playerCar.position);
            houseLine.SetPosition(1, currentHouse.transform.position);

            float distanceToHouse = Vector3.Distance(playerCar.position, currentHouse.transform.position);

            if (distanceToHouse < reachDistanceThreshold)
            {
                OnReachedHouse();
            }
        }
    }

    void OnReachedShop()
    {
        Debug.Log("Order Collected!");
        ShowNotification("Order Collected!");

        shopLine.enabled = false;
        houseLine.enabled = true;
        isAtShop = true;
    }

    void OnReachedHouse()
    {
        Debug.Log("Order Delivered!");
        ShowNotification("Order Delivered!");

        houseLine.enabled = false;
        currentShop = null;
        currentHouse = null;
        isAtShop = false;
        missionActive = false;

        // DIRECT REFERENCE - No more FindObjectOfType issues!
        if (telefonPrefab != null)
        {
            PhonePopup phonePopup = telefonPrefab.GetComponent<PhonePopup>();
            if (phonePopup != null)
            {
                phonePopup.ScheduleNextPopup();
                Debug.Log("✓ Scheduled next small phone via Telefon prefab");
            }
            else
            {
                Debug.LogError("✗ No PhonePopup component on Telefon prefab!");
            }
        }
        else
        {
            Debug.LogError("✗ Telefon prefab reference is NULL! Drag it into Inspector.");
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
        }
    }

    void HideNotification()
    {
        if (notificationPanel != null)
            notificationPanel.SetActive(false);
    }

    public void CancelDelivery()
    {
        shopLine.enabled = false;
        houseLine.enabled = false;
        currentShop = null;
        currentHouse = null;
        isAtShop = false;
        missionActive = false;
        HideNotification();
    }
}
