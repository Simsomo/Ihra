using UnityEngine;
using UnityEngine.UI;

public class PhonePopup : MonoBehaviour
{
    [Header("Phones")]
    public RectTransform smallPhoneRect;    // Small phone UI
    public GameObject bigPhone;             // Big phone prefab/panel

    [Header("Timing")]
    public float minDelay = 5f;
    public float maxDelay = 15f;

    private Canvas canvas;

    void Start()
    {
        canvas = FindObjectOfType<Canvas>();
        if (bigPhone != null)
            bigPhone.SetActive(false);
        if (smallPhoneRect != null)
            smallPhoneRect.gameObject.SetActive(false);

        ScheduleNextPopup();
    }

    public void ScheduleNextPopup()  // ← PUBLIC so BigPhone can call it
    {
        CancelInvoke(nameof(ShowSmallPhone));  // Cancel any pending
        float delay = Random.Range(minDelay, maxDelay);
        Invoke(nameof(ShowSmallPhone), delay);
        Debug.Log($"Next small phone in {delay:F1} seconds");
    }

    void ShowSmallPhone()
    {
        if (smallPhoneRect == null) return;

        Vector2 randomPos = new Vector2(
            Random.Range(551f, 551f),
            Random.Range(-129f, -129f)
        );
        smallPhoneRect.anchoredPosition = randomPos;
        smallPhoneRect.gameObject.SetActive(true);
        Debug.Log("Small phone shown at: " + randomPos);
    }

    public void OnSmallPhoneClicked()
    {
        if (smallPhoneRect != null)
            smallPhoneRect.gameObject.SetActive(false);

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
        }
    }
}
