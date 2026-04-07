using UnityEngine;
using UnityEngine.UI;

public class PhonePopup : MonoBehaviour
{
    // Singleton inštancia pre jednoduchý globálny prístup
    public static PhonePopup Instance { get; private set; }

    [Header("Telefóny")]
    public RectTransform smallPhoneRect;
    public GameObject bigPhone;

    [Header("Časovanie")]
    public float minDelay = 5f;
    public float maxDelay = 15f;

    [Header("Správanie")]
    public bool scheduleOnStart = true;

    [Header("Profilové obrázky")]
    [SerializeField] private Sprite[] profilePictures;

    // Sem si uložíme aktuálne vybraný avatar
    private Sprite _chosenSprite;

    // Pôvodný transform malého telefónu,
    // aby sa dal vždy obnoviť do správnej pozície
    private Vector2 smallPhoneDefaultAnchoredPos;
    private Vector2 smallPhoneDefaultAnchorMin;
    private Vector2 smallPhoneDefaultAnchorMax;
    private Vector2 smallPhoneDefaultPivot;
    private Vector2 smallPhoneDefaultSizeDelta;
    private Quaternion smallPhoneDefaultRotation;
    private Vector3 smallPhoneDefaultScale;

    // Základné delay hodnoty,
    // aby sa dali neskôr meniť cez multiplier
    private float baseMinDelay;
    private float baseMaxDelay;

    void Awake()
    {
        // Singleton ochrana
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

        // Uložíme si pôvodné delay hodnoty
        baseMinDelay = minDelay;
        baseMaxDelay = maxDelay;

        // Hneď v Awake si uložíme transform malého telefónu,
        // ešte skôr než ho iné scripty stihnú zmeniť alebo vypnúť
        if (smallPhoneRect != null)
        {
            SaveSmallPhoneTransform();
        }
    }

    void Start()
    {
        // Veľký telefón schováme na začiatku
        if (bigPhone != null)
        {
            bigPhone.SetActive(false);
            Debug.Log("Big phone hidden at start");
        }
        else
        {
            Debug.LogError("Big Phone reference is NULL!");
        }

        // Malý telefón schováme na začiatku
        if (smallPhoneRect != null)
        {
            smallPhoneRect.gameObject.SetActive(false);
            Debug.Log("Small phone hidden at start");
        }
        else
        {
            Debug.LogError("Small Phone reference is NULL!");
        }

        // Ak je zapnuté scheduleOnStart,
        // naplánujeme prvý popup automaticky
        if (scheduleOnStart)
            ScheduleNextPopup();
    }

    void OnDisable()
    {
        // Keď sa objekt vypne, zrušíme všetky čakajúce Invoke volania
        CancelInvoke();
    }

    void SaveSmallPhoneTransform()
    {
        // Uložíme všetky dôležité hodnoty RectTransformu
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
        // Obnovíme malý telefón do pôvodného UI stavu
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
        // Ochrana proti príliš malej alebo nulovej hodnote
        multiplier = Mathf.Max(0.1f, multiplier);

        // Vyšší multiplier = častejšie popupy
        minDelay = baseMinDelay / multiplier;
        maxDelay = baseMaxDelay / multiplier;

        Debug.Log($"PhonePopup frequency updated: mult={multiplier:F2}, min={minDelay:F1}, max={maxDelay:F1}");
    }

    public void StopAllPopups()
    {
        // Zrušíme všetky naplánované popupy
        CancelInvoke();

        // Schováme malý telefón
        if (smallPhoneRect != null)
            smallPhoneRect.gameObject.SetActive(false);

        // Schováme veľký telefón
        if (bigPhone != null)
            bigPhone.SetActive(false);
    }

    public void ScheduleNextPopup()
    {
        // Zrušíme prípadné predošlé naplánovanie
        CancelInvoke(nameof(ShowSmallPhone));

        // Vyberieme náhodný čas medzi min a max delay
        float delay = Random.Range(minDelay, maxDelay);

        // Naplánujeme zobrazenie malého telefónu
        Invoke(nameof(ShowSmallPhone), delay);
        Debug.Log($"=== SCHEDULED: Next small phone in {delay:F1} seconds ===");
    }

    public void ScheduleNextPopupAfter(float delay)
    {
        // Naplánujeme popup po presne danom čase
        CancelInvoke(nameof(ShowSmallPhone));
        Invoke(nameof(ShowSmallPhone), delay);
        Debug.Log($"=== SCHEDULED: Next small phone in {delay:F1} seconds ===");
    }

    private void SetRandomAvatar()
    {
        // Ak nie sú žiadne profilové obrázky, upozorníme na to
        if (profilePictures == null || profilePictures.Length == 0)
        {
            Debug.LogWarning("SetRandomAvatar: profilePictures array is empty! Add sprites to the array.");
            _chosenSprite = null;
            return;
        }

        // Náhodne vyberieme avatar
        int index = Random.Range(0, profilePictures.Length);
        _chosenSprite = profilePictures[index];
        Debug.Log($"SetRandomAvatar: picked index {index} → {_chosenSprite.name}");
    }

    void ShowSmallPhone()
    {
        // Ak smallPhoneRect neexistuje, nemôžeme ho zobraziť
        if (smallPhoneRect == null)
        {
            Debug.LogError("Cannot show small phone - smallPhoneRect is NULL!");
            return;
        }

        // Vrátime telefón do pôvodného UI stavu
        RestoreSmallPhoneTransform();

        // Vyberieme náhodný avatar pre tento popup
        SetRandomAvatar();

        // Zobrazíme malý telefón
        smallPhoneRect.gameObject.SetActive(true);
        Debug.Log("=== SMALL PHONE SHOWN at: " + smallPhoneRect.anchoredPosition + " ===");

        // Odomkneme kurzor, aby sa na telefón dalo kliknúť
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void OnSmallPhoneClicked()
    {
        Debug.Log("Small phone clicked!");

        // Schováme malý telefón
        if (smallPhoneRect != null)
            smallPhoneRect.gameObject.SetActive(false);

        if (bigPhone != null)
        {
            // Zobrazíme veľký telefón
            bigPhone.SetActive(true);

            // Nastavíme veľký telefón tak, aby vyplnil rodiča
            RectTransform bigRect = bigPhone.GetComponent<RectTransform>();
            if (bigRect != null)
            {
                bigRect.anchorMin = Vector2.zero;
                bigRect.anchorMax = Vector2.one;
                bigRect.offsetMin = Vector2.zero;
                bigRect.offsetMax = Vector2.zero;
            }

            // Pošleme vybraný avatar do big phone controlleru
            BigPhoneController bigPhoneController = bigPhone.GetComponent<BigPhoneController>();
            if (bigPhoneController != null)
                bigPhoneController.SetAvatar(_chosenSprite);

            Debug.Log("Big phone opened");

            // Oznámime PauseMenu, že telefón je otvorený
            PauseMenu.Instance.OpenPhone();
        }
        else
        {
            Debug.LogError("Big phone reference is NULL!");
        }
    }

    public void OnBigPhoneClosed()
    {
        // Schováme veľký telefón
        if (bigPhone != null)
            bigPhone.SetActive(false);

        // Oznámime PauseMenu, že telefón sa zavrel
        PauseMenu.Instance.ClosePhone();

        // Naplánujeme ďalší popup
        ScheduleNextPopup();
        Debug.Log("Big phone closed");
    }
}