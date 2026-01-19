using UnityEngine;
using UnityEngine.UI;

public class PhonePopup : MonoBehaviour
{
    public static PhonePopup Instance { get; private set; }

    [Header("Phones")]
    public RectTransform smallPhoneRect;
    public GameObject bigPhone;

    [Header("Timing")]
    public float minDelay = 5f;
    public float maxDelay = 15f;

    [Header("Behavior")]
    public bool scheduleOnStart = true; // turn OFF if you only want orders after first delivery

    // Saved “designer placed” position (relative to anchors)
    private Vector2 smallPhoneDefaultAnchoredPos;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            Debug.Log("PhonePopup Instance created");
        }
        else
        {
            Debug.LogWarning("Duplicate PhonePopup found, destroying this one");
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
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
            // Save the position where you placed it in the Editor. anchoredPosition is relative to anchors. [web:81]
            smallPhoneDefaultAnchoredPos = smallPhoneRect.anchoredPosition; // [web:81]

            smallPhoneRect.gameObject.SetActive(false);
            Debug.Log("Small phone hidden at start");
        }
        else
        {
            Debug.LogError("Small Phone reference is NULL!");
        }

        if (scheduleOnStart)
            ScheduleNextPopup();
    }

    // Call this when you want to clear everything (ex: when mission starts)
    public void StopAllPopups()
    {
        // Cancels all scheduled Invoke calls on this MonoBehaviour. [web:76]
        CancelInvoke(); // [web:76]

        if (smallPhoneRect != null)
            smallPhoneRect.gameObject.SetActive(false);

        if (bigPhone != null)
            bigPhone.SetActive(false);
    }

    public void ScheduleNextPopup()
    {
        Debug.Log("ScheduleNextPopup CALLED");

        CancelInvoke(nameof(ShowSmallPhone)); // [web:76]

        float delay = Random.Range(minDelay, maxDelay);
        Invoke(nameof(ShowSmallPhone), delay);

        Debug.Log($"=== SCHEDULED: Next small phone in {delay:F1} seconds ===");
    }

    // Optional: schedule with fixed delay (useful right after finish screen)
    public void ScheduleNextPopupAfter(float delay)
    {
        Debug.Log("ScheduleNextPopupAfter CALLED");

        CancelInvoke(nameof(ShowSmallPhone)); // [web:76]
        Invoke(nameof(ShowSmallPhone), delay);

        Debug.Log($"=== SCHEDULED: Next small phone in {delay:F1} seconds ===");
    }

    void ShowSmallPhone()
    {
        Debug.Log("ShowSmallPhone INVOKED");

        if (smallPhoneRect == null)
        {
            Debug.LogError("Cannot show small phone - smallPhoneRect is NULL!");
            return;
        }

        // Use the saved “placed in editor” position instead of a hard-coded axis. [web:81]
        smallPhoneRect.anchoredPosition = smallPhoneDefaultAnchoredPos; // [web:81]
        smallPhoneRect.gameObject.SetActive(true);

        Debug.Log("=== SMALL PHONE SHOWN at: " + smallPhoneDefaultAnchoredPos + " ===");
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
                // Stretch to full screen.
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
