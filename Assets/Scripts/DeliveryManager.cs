using UnityEngine;

public class DeliveryManager : MonoBehaviour
{
    [Header("Location References")]
    public Transform shopsParent;               // The "Shops" parent GameObject
    public Transform deliverableHousesParent;   // The "Deliverable houses" parent
    public Transform playerCar;                // Your car/player

    [Header("Line Settings")]
    public Material lineMaterial;              // Material for the line
    public Color shopLineColor = Color.yellow;
    public Color houseLineColor = Color.green;
    public float lineWidth = 0.5f;

    private GameObject currentShop;
    private GameObject currentHouse;
    private LineRenderer shopLine;
    private LineRenderer houseLine;
    private bool isAtShop = false;

    void Start()
    {
        // Create line renderers
        CreateLineRenderers();
    }

    void CreateLineRenderers()
    {
        // Create shop line
        GameObject shopLineObj = new GameObject("ShopLine");
        shopLine = shopLineObj.AddComponent<LineRenderer>();
        shopLine.material = lineMaterial;
        shopLine.startColor = shopLineColor;
        shopLine.endColor = shopLineColor;
        shopLine.startWidth = lineWidth;
        shopLine.endWidth = lineWidth;
        shopLine.positionCount = 2;
        shopLine.enabled = false;

        // Create house line
        GameObject houseLineObj = new GameObject("HouseLine");
        houseLine = houseLineObj.AddComponent<LineRenderer>();
        houseLine.material = lineMaterial;
        houseLine.startColor = houseLineColor;
        houseLine.endColor = houseLineColor;
        houseLine.startWidth = lineWidth;
        houseLine.endWidth = lineWidth;
        houseLine.positionCount = 2;
        houseLine.enabled = false;
    }

    // OPTION A ENTRY: called from BigPhoneController when YES is pressed
    public void StartDeliveryMission()
    {
        Debug.Log("DeliveryManager: StartDeliveryMission called from BigPhone!");
        StartDelivery();   // Use your existing logic
    }

    public void StartDelivery()
    {
        // Pick random shop from Shops parent
        currentShop = GetRandomChild(shopsParent);

        // Pick random house from Deliverable houses parent
        currentHouse = GetRandomChild(deliverableHousesParent);

        if (currentShop != null && currentHouse != null)
        {
            Debug.Log($"Delivery from {currentShop.name} to {currentHouse.name}");

            // Show line to shop
            shopLine.enabled = true;
            isAtShop = false;
        }
        else
        {
            Debug.LogError("Could not find shop or house!");
        }
    }

    GameObject GetRandomChild(Transform parent)
    {
        if (parent == null || parent.childCount == 0)
            return null;

        int randomIndex = Random.Range(0, parent.childCount);
        return parent.GetChild(randomIndex).gameObject;
    }

    void Update()
    {
        if (currentShop == null || currentHouse == null)
            return;

        // Update line positions
        if (!isAtShop && shopLine.enabled)
        {
            // Draw line from player to shop
            shopLine.SetPosition(0, playerCar.position);
            shopLine.SetPosition(1, currentShop.transform.position);

            // Check if player reached shop
            float distanceToShop = Vector3.Distance(playerCar.position, currentShop.transform.position);
            if (distanceToShop < 5f) // Adjust distance threshold
            {
                OnReachedShop();
            }
        }
        else if (isAtShop && houseLine.enabled)
        {
            // Draw line from player to house
            houseLine.SetPosition(0, playerCar.position);
            houseLine.SetPosition(1, currentHouse.transform.position);

            // Check if player reached house
            float distanceToHouse = Vector3.Distance(playerCar.position, currentHouse.transform.position);
            if (distanceToHouse < 5f) // Adjust distance threshold
            {
                OnReachedHouse();
            }
        }
    }

    void OnReachedShop()
    {
        Debug.Log("Reached shop! Now go to delivery house.");

        // Hide shop line, show house line
        shopLine.enabled = false;
        houseLine.enabled = true;
        isAtShop = true;
    }

    void OnReachedHouse()
    {
        Debug.Log("Delivery completed!");

        // Hide house line
        houseLine.enabled = false;

        // Reset mission
        currentShop = null;
        currentHouse = null;
        isAtShop = false;
    }

    public void CancelDelivery()
    {
        shopLine.enabled = false;
        houseLine.enabled = false;
        currentShop = null;
        currentHouse = null;
        isAtShop = false;
    }
}
