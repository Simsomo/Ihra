using UnityEngine;
using UnityEngine.UI;

public class BigPhoneController : MonoBehaviour
{
    // These public functions can be assigned in Button Inspector onClick events

    public void OnYesClicked()
    {
        Debug.Log("YES clicked! Starting delivery and closing phone...");

        // Start delivery mission
        DeliveryManager deliveryManager = FindObjectOfType<DeliveryManager>();
        if (deliveryManager != null)
        {
            deliveryManager.StartDeliveryMission();
            Debug.Log("Delivery mission started");
        }
        else
        {
            Debug.LogWarning("DeliveryManager not found!");
        }

        // Close the big phone
        gameObject.SetActive(false);
        Debug.Log("Big phone closed");
    }

    public void OnNoClicked()
    {
        Debug.Log("NO clicked! Declining order and generating new one...");

        // Close big phone
        gameObject.SetActive(false);

        // Schedule new order immediately
        PhonePopup phonePopup = FindObjectOfType<PhonePopup>();
        if (phonePopup != null)
        {
            phonePopup.ScheduleNextPopup();
            Debug.Log("New order scheduled");
        }
    }

    public void OnCloseClicked()
    {
        Debug.Log("CLOSE clicked! Just closing phone...");

        // Close big phone
        gameObject.SetActive(false);

        // Schedule next random popup
        PhonePopup phonePopup = FindObjectOfType<PhonePopup>();
        if (phonePopup != null)
        {
            phonePopup.ScheduleNextPopup();
            Debug.Log("Next order scheduled");
        }
    }
}
