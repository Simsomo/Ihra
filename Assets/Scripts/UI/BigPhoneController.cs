using UnityEngine;

public class BigPhoneController : MonoBehaviour
{
    public void OnYesClicked()
    {
        Debug.Log("YES clicked! Starting delivery and closing phone...");

        // Start delivery mission ONLY when player accepts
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

        gameObject.SetActive(false);
        Debug.Log("Big phone closed");
    }

    public void OnNoClicked()
    {
        Debug.Log("NO clicked! Declining order and generating new one...");

        gameObject.SetActive(false);

        if (PhonePopup.Instance != null)
        {
            PhonePopup.Instance.ScheduleNextPopup();
            Debug.Log("New order scheduled");
        }
    }

    public void OnCloseClicked()
    {
        Debug.Log("CLOSE clicked! Just closing phone...");

        gameObject.SetActive(false);

        if (PhonePopup.Instance != null)
        {
            PhonePopup.Instance.ScheduleNextPopup();
            Debug.Log("Next order scheduled");
        }
    }
}
