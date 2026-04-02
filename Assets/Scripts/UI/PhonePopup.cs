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
    public bool scheduleOnStart = true;

    private Vector2 smallPhoneDefaultAnchoredPos;
    private Vector2 smallPhoneDefaultAnchorMin;
    private Vector2 smallPhoneDefaultAnchorMax;
    private Vector2 smallPhoneDefaultPivot;
    private Vector2 smallPhoneDefaultSizeDelta;
    private Quaternion smallPhoneDefaultRotation;
    private Vector3 smallPhoneDefaultScale;

    private float baseMinDelay;
    private float baseMaxDelay;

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

        baseMinDelay = minDelay;
        baseMaxDelay = maxDelay;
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
            SaveSmallPhoneTransform();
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

    void OnDisable()
    {
        CancelInvoke();
    }

    void SaveSmallPhoneTransform()
    {
        smallPhoneDefaultAnchoredPos = smallPhoneRect.anchoredPosition;
        smallPhoneDefaultAnchorMin = smallPhoneRect.anchorMin;
        smallPhoneDefaultAnchorMax = smallPhoneRect.anchorMax;
        smallPhoneDefaultPivot = smallPhoneRect.pivot;
        smallPhoneDefaultSizeDelta = smallPhoneRect.sizeDelta;
        smallPhoneDefaultRotation = smallPhoneRect.localRotation;
        smallPhoneDefaultScale = smallPhoneRect.localScale;
    }

    void RestoreSmallPhoneTransform()
    {
        smallPhoneRect.anchorMin = smallPhoneDefaultAnchorMin;
        smallPhoneRect.anchorMax = smallPhoneDefaultAnchorMax;
        smallPhoneRect.pivot = smallPhoneDefaultPivot;
        smallPhoneRect.sizeDelta = smallPhoneDefaultSizeDelta;
        smallPhoneRect.anchoredPosition = smallPhoneDefaultAnchoredPos;
        smallPhoneRect.localRotation = smallPhoneDefaultRotation;
        smallPhoneRect.localScale = smallPhoneDefaultScale;
    }

    public void SetFrequencyMultiplier(float multiplier)
    {
        multiplier = Mathf.Max(0.1f, multiplier);

        minDelay = baseMinDelay / multiplier;
        maxDelay = baseMaxDelay / multiplier;

        Debug.Log($"PhonePopup frequency updated: mult={multiplier:F2}, min={minDelay:F1}, max={maxDelay:F1}");
    }

    public void StopAllPopups()
    {
        CancelInvoke();

        if (smallPhoneRect != null)
            smallPhoneRect.gameObject.SetActive(false);

        if (bigPhone != null)
            bigPhone.SetActive(false);
    }

    public void ScheduleNextPopup()
    {
        Debug.Log("ScheduleNextPopup CALLED");

        CancelInvoke(nameof(ShowSmallPhone));

        float delay = Random.Range(minDelay, maxDelay);
        Invoke(nameof(ShowSmallPhone), delay);

        Debug.Log($"=== SCHEDULED: Next small phone in {delay:F1} seconds ===");
    }

    public void ScheduleNextPopupAfter(float delay)
    {
        Debug.Log("ScheduleNextPopupAfter CALLED");

        CancelInvoke(nameof(ShowSmallPhone));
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

        RestoreSmallPhoneTransform();
        smallPhoneRect.gameObject.SetActive(true);

        Debug.Log("=== SMALL PHONE SHOWN at: " + smallPhoneRect.anchoredPosition + " ===");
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