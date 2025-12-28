using UnityEngine;
using UnityEngine.UI;

public class BigPhoneController : MonoBehaviour
{
    [Header("Button Names - EXACT names from your prefab")]
    public string yesButtonName = "YesButton";      // Your Yes button name
    public string noButtonName = "NoButton";        // Your No button name
    public string closeButtonName = "CloseButton";  // Your X/Close button name

    void Start()
    {
        // Wire all 3 buttons
        Button yesButton = GetChildButtonByName(yesButtonName);
        Button noButton = GetChildButtonByName(noButtonName);
        Button closeButton = GetChildButtonByName(closeButtonName);

        if (yesButton != null)
        {
            yesButton.onClick.AddListener(OnYesClicked);
            Debug.Log("Yes button wired: " + yesButton.name);
        }

        if (noButton != null)
        {
            noButton.onClick.AddListener(OnNoClicked);
            Debug.Log("No button wired: " + noButton.name);
        }

        if (closeButton != null)
        {
            closeButton.onClick.AddListener(OnCloseClicked);
            Debug.Log("Close button wired: " + closeButton.name);
        }
        else
        {
            Debug.LogWarning("Close button '" + closeButtonName + "' not found!");
        }
    }

    Button GetChildButtonByName(string buttonName)
    {
        foreach (Transform child in transform.GetComponentsInChildren<Transform>(true))
        {
            if (child.name == buttonName && child.GetComponent<Button>() != null)
                return child.GetComponent<Button>();
        }
        return null;
    }

    public void OnYesClicked()
    {
        Debug.Log("YES clicked! Connecting to DeliveryManager...");

        // OPTION A: find DeliveryManager and call StartDeliveryMission
        DeliveryManager deliveryManager = FindObjectOfType<DeliveryManager>();
        if (deliveryManager != null)
        {
            deliveryManager.StartDeliveryMission();
            Debug.Log("Delivery mission started from BigPhone.");
        }
        else
        {
            Debug.LogWarning("DeliveryManager not found in scene!");
        }

        CloseBigPhone();
    }

    public void OnNoClicked()
    {
        Debug.Log("NO clicked! (Decline - just closing)");
        CloseBigPhone();
    }

    public void OnCloseClicked()
    {
        Debug.Log("CLOSE (X) clicked!");
        CloseBigPhone();
    }

    void CloseBigPhone()
    {
        gameObject.SetActive(false);

        // Schedule next small phone popup
        PhonePopup[] managers = FindObjectsOfType<PhonePopup>();
        if (managers.Length > 0)
        {
            managers[0].ScheduleNextPopup();
            Debug.Log("Scheduled next small phone popup");
        }
    }
}
