using UnityEngine;
using UnityEngine.UI;

public class PhonePopup : MonoBehaviour
{
    [Header("Phones")]
    public RectTransform smallPhoneRect;
    public GameObject bigPhone;

    [Header("Timing")]
    public float minDelay = 5f;
    public float maxDelay = 15f;

    private Canvas canvas;

    void Start()
    {
        canvas = FindObjectOfType<Canvas>();

        if (bigPhone != null)
        {
            bigPhone.SetActive(false);
            Debug.Log("Big phone hidden at start");
        }
        else
        {
            Debug.LogError("Big Phone reference is NULL!");
        }

        if (smallPhoneRect != null)
        {
            smallPhoneRect.gameObject.SetActive(false);
            Debug.Log("Small phone hidden at start");
        }
        else
        {
            Debug.LogError("Small Phone reference is NULL!");
        }

        ScheduleNextPopup();
    }

    public void ScheduleNextPopup()
    {
        CancelInvoke(nameof(ShowSmallPhone));
        float delay = Random.Range(minDelay, maxDelay);
        Invoke(nameof(ShowSmallPhone), delay);
        Debug.Log($"=== SCHEDULED: Next small phone in {delay:F1} seconds ===");
    }

    void ShowSmallPhone()
    {
        if (smallPhoneRect == null)
        {
            Debug.LogError("Cannot show small phone - smallPhoneRect is NULL!");
            return;
        }

        // Fixed position (you had same value for min and max)
        Vector2 randomPos = new Vector2(551f, -129f);
        smallPhoneRect.anchoredPosition = randomPos;
        smallPhoneRect.gameObject.SetActive(true);

        Debug.Log("=== SMALL PHONE SHOWN at: " + randomPos + " ===");
    }

    public void OnSmallPhoneClicked()
    {
        Debug.Log("Small phone clicked!");

        if (smallPhoneRect != null)
        {
            smallPhoneRect.gameObject.SetActive(false);
            Debug.Log("Small phone hidden");
        }

        if (bigPhone != null)
        {
            bigPhone.SetActive(true);
            RectTransform bigRect = bigPhone.GetComponent<RectTransform>();
            if (bigRect != null)
            {
                bigRect.anchorMin = Vector2.zero;
                bigRect.anchorMax = Vector2.one;
                bigRect.offsetMin = Vector2.zero;
                bigRect.offsetMax = Vector2.zero;
            }
            Debug.Log("Big phone opened");
        }
        else
        {
            Debug.LogError("Big phone reference is NULL!");
        }
    }
}
