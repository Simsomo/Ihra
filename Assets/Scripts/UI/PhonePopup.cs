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

    private Canvas canvas;

    void Awake()
    {
        // Singleton pattern - ensures only one PhonePopup exists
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
        Debug.Log("ScheduleNextPopup CALLED");
        CancelInvoke(nameof(ShowSmallPhone));
        float delay = Random.Range(minDelay, maxDelay);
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

        Vector2 pos = new Vector2(551f, -129f);
        smallPhoneRect.anchoredPosition = pos;
        smallPhoneRect.gameObject.SetActive(true);

        Debug.Log("=== SMALL PHONE SHOWN at: " + pos + " ===");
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
