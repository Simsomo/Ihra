using System.Collections;
using TMPro;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject tutorialPanel;      // Hlavný panel tutorialu
    public CanvasGroup canvasGroup;       // CanvasGroup kvôli fade in / fade out efektu
    public TMP_Text titleText;            // Nadpis aktuálneho kroku tutorialu
    public TMP_Text bodyText;             // Hlavný text tutorialu
    public TMP_Text continueText;         // Text „klikni pre pokračovanie“

    [Header("UI to Hide")]
    public GameObject moneyTextObject;    // UI objekt s peniazmi, ktorý sa počas tutorialu skryje

    [Header("Hráč")]
    public MonoBehaviour playerController; // Skript ovládania hráča, ktorý sa počas tutorialu vypne

    [Header("Other Scripts")]
    public PhonePopup phonePopup;         // Odkaz na skript telefónu / popup notifikácie

    [Header("Písanie textu")]
    public float letterDelay = 0.03f;     // Oneskorenie medzi jednotlivými písmenami
    public float clickDelay = 3.5f;       // Ako dlho po dopísaní čakať, kým sa dovolí pokračovať
    public float fadeDuration = 0.25f;    // Trvanie fade animácie panelu

    [TextArea(2, 4)]
    public string movementText = "Pomocou W a S jazdíš dopredu a dozadu, A a D slúžia na zatáčanie a medzerník je ručná brzda.";

    [TextArea(2, 4)]
    public string objectiveText = "Vyzdvihni objednávku a doruč ju na správnu adresu. Za každé doručenie získaš peniaze.";

    [TextArea(2, 4)]
    public string phoneText = "Toto je tvoj telefón! Keď ti príde objednávka, zobrazí sa notifikácia. Klikni na ňu pre zobrazenie detailov a prijatie objednávky.";

    [TextArea(2, 4)]
    public string navigationText = "Po prijatí objednávky sa na ceste zobrazia farebné línie. Sleduj ich a doveď ťa k cieľu. Zelená = vyzdvihnutie, Modrá = doručenie.";

    [TextArea(2, 4)]
    public string upgradeText = "Niekde v meste sa nachádza Upgrade stanica. Tam môžeš za zarobené peniaze vylepšiť auto – rýchlosť, grip, frekvenciu objednávok a ďalšie. Oplatí sa navštíviť ju pravidelne!";

    // ─── Stav čakania na telefón ───────────────────────────────────────────────
    [Header("Phone Tutorial Trigger")]
    [Tooltip("Sem môžeš priradiť GameObject malého telefónu, aby sa dalo zistiť, kedy sa zobrazí.")]
    public GameObject phoneUIObject;  // Voliteľné: použije sa na automatickú detekciu zobrazenia telefónu

    public bool waitForPhonePopup = true; // Ak je true, tutorial sa v danom kroku neposunie, kým sa neukáže telefón

    private int step = 0;                  // Aktuálny krok tutorialu
    private bool canContinue = false;      // Či hráč môže kliknúť a pokračovať ďalej
    private bool waitingForPhone = false;  // Či momentálne čakáme na zobrazenie telefónu
    private Coroutine typingRoutine;       // Referencia na coroutine písania textu
    private Coroutine phoneWatchCoroutine; // Referencia na coroutine, ktorá stráži timeout telefónu

    // Celkový počet krokov tutorialu:
    // 0 – Ovládanie
    // 1 – Cieľ hry
    // 2 – Telefón
    // 3 – Navigácia
    // 4 – Upgrade stanica
    private const int TOTAL_STEPS = 5;

    [System.Serializable]
    private class TutorialSaveData
    {
        public float money;
        public int speedLevel = 1;
        public int gripLevel = 1;
        public int deliveryLevel = 1;
        public int bonusLevel = 1;
        public int frequencyLevel = 1;
        public bool tutorialShown = false; // Informácia, či bol tutorial už zobrazený
    }

    // ──────────────────────────────────────────────────────────────────────────

    void Start()
    {
        // Ak už bol tutorial v save dátach označený ako zobrazený,
        // preskočíme ho a rovno povolíme hru.
        if (IsTutorialAlreadyShown())
        {
            SkipTutorial();
            return;
        }

        // Pripravíme UI a zablokujeme hráča
        BeginSetup();

        // Spustíme samotný tutorial
        StartCoroutine(BeginTutorial());
    }

    void BeginSetup()
    {
        // Skryjeme text s peniazmi počas tutorialu
        if (moneyTextObject != null)
            moneyTextObject.SetActive(false);

        // Vypneme ovládanie hráča, aby sa nemohol hýbať
        if (playerController != null)
            playerController.enabled = false;

        // Dočasne vypneme PhonePopup, zapne sa neskôr v správnom kroku
        if (phonePopup != null)
        {
            phonePopup.StopAllPopups();
            phonePopup.enabled = false;
        }

        // Zobrazíme tutorial panel, ale najprv bude neviditeľný kvôli fade-in animácii
        tutorialPanel.SetActive(true);
        canvasGroup.alpha = 0f;
    }

    void SkipTutorial()
    {
        // Skryjeme tutorial panel
        tutorialPanel.SetActive(false);

        // Znova zobrazíme peniaze
        if (moneyTextObject != null)
            moneyTextObject.SetActive(true);

        // Znova povolíme ovládanie hráča
        if (playerController != null)
            playerController.enabled = true;

        // Zapneme phone popup systém
        if (phonePopup != null)
            phonePopup.enabled = true;

        // Tento skript už netreba ďalej vykonávať
        enabled = false;
    }

    // ──────────────────────────────────────────────────────────────────────────

    IEnumerator BeginTutorial()
    {
        // Najprv spravíme fade-in panelu
        yield return StartCoroutine(FadeCanvas(0f, 1f));

        // Potom zobrazíme prvý krok tutorialu
        ShowStep(0);
    }

    void Update()
    {
        // Ak panel tutorialu nie je aktívny, nemusíme nič riešiť
        if (!tutorialPanel.activeSelf) return;

        // Ak čakáme na telefón, priebežne kontrolujeme, či sa objavil
        if (waitingForPhone)
        {
            if (IsPhoneVisible())
            {
                waitingForPhone = false;

                if (phoneWatchCoroutine != null)
                    StopCoroutine(phoneWatchCoroutine);

                // Keď sa telefón objaví, zobrazíme krok o telefóne
                ShowStep(2);
            }
            // Ak je povolené pokračovanie a hráč klikne, tutorial sa môže ukončiť
            else if (canContinue && (Input.GetMouseButtonDown(0) || Input.touchCount > 0))
            {
                waitingForPhone = false;

                if (phoneWatchCoroutine != null)
                    StopCoroutine(phoneWatchCoroutine);

                StartCoroutine(EndTutorial());
            }

            // Kým čakáme na telefón, nepovolíme klasické posúvanie krokov
            return;
        }

        // Ak ešte nie je povolené pokračovať, nič nerobíme
        if (!canContinue) return;

        // Klik myšou alebo dotykom posunie tutorial ďalej
        if (Input.GetMouseButtonDown(0) || Input.touchCount > 0)
        {
            AdvanceStep();
        }
    }

    void AdvanceStep()
    {
        // Posunieme index kroku
        step++;

        // Ak ešte existuje ďalší krok, zobrazíme ho
        if (step < TOTAL_STEPS)
        {
            ShowStep(step);
        }
        else
        {
            // Ak sme na konci, ukončíme tutorial
            StartCoroutine(EndTutorial());
        }
    }

    void ShowStep(int index)
    {
        // Pri novom kroku zatiaľ nedovolíme pokračovanie
        canContinue = false;
        step = index;
        continueText.alpha = 0f;

        // Ak sa ešte píše text z predošlého kroku, zastavíme to
        if (typingRoutine != null)
            StopCoroutine(typingRoutine);

        switch (index)
        {
            case 0:
                titleText.text = "Ovládanie";
                typingRoutine = StartCoroutine(TypeText(movementText));
                break;

            case 1:
                titleText.text = "Cieľ hry";
                typingRoutine = StartCoroutine(TypeText(objectiveText));

                // Po dopísaní textu aktivujeme telefón a budeme čakať na popup
                if (waitForPhonePopup)
                    StartCoroutine(WaitThenEnablePhone());
                break;

            case 2:
                titleText.text = "Tvoj telefón";
                typingRoutine = StartCoroutine(TypeText(phoneText));
                break;

            case 3:
                titleText.text = "Navigácia";
                typingRoutine = StartCoroutine(TypeText(navigationText));
                break;

            case 4:
                titleText.text = "Upgrade stanica";
                typingRoutine = StartCoroutine(TypeText(upgradeText));
                break;
        }
    }

    /// <summary>
    /// Po dopísaní kroku s cieľom hry sa zapne PhonePopup,
    /// aby sa mohla čo najskôr zobraziť prvá notifikácia.
    /// </summary>
    IEnumerator WaitThenEnablePhone()
    {
        // Počkáme, kým sa dopíše aktuálny text
        while (typingRoutine != null)
            yield return null;

        // Krátka pauza, aby si hráč stihol text prečítať
        yield return new WaitForSeconds(1f);

        if (phonePopup != null)
        {
            phonePopup.enabled = true;

            // Naplánujeme rýchle zobrazenie popupu telefónu
            phonePopup.ScheduleNextPopupAfter(0.5f);
        }

        // Znova povolíme hráčovi pohyb, aby mohol reagovať
        if (playerController != null)
            playerController.enabled = true;

        // Začneme čakať na telefón
        waitingForPhone = true;

        // Ak sa telefón neukáže, po čase sa tutorial posunie ďalej sám
        phoneWatchCoroutine = StartCoroutine(PhoneWatchdogTimeout(30f));
    }

    /// <summary>
    /// Záložný timeout, aby sa tutorial nezasekol,
    /// ak sa telefón z nejakého dôvodu neobjaví.
    /// </summary>
    IEnumerator PhoneWatchdogTimeout(float timeout)
    {
        yield return new WaitForSeconds(timeout);

        if (waitingForPhone)
        {
            waitingForPhone = false;
            ShowStep(2);
        }
    }

    /// <summary>
    /// Vráti true, ak je telefón aktuálne viditeľný.
    /// Najprv skúsi priamo priradený phoneUIObject,
    /// a ak nie je, použije údaje zo skriptu PhonePopup.
    /// </summary>
    bool IsPhoneVisible()
    {
        if (phoneUIObject != null)
            return phoneUIObject.activeInHierarchy;

        // Náhradná kontrola cez smallPhoneRect
        if (phonePopup != null && phonePopup.smallPhoneRect != null)
            return phonePopup.smallPhoneRect.gameObject.activeInHierarchy;

        return false;
    }

    // ──────────────────────────────────────────────────────────────────────────

    IEnumerator TypeText(string message)
    {
        // Nastavíme celý text naraz
        bodyText.text = message;

        // Aktualizujeme mesh, aby TMP vedel počet znakov
        bodyText.ForceMeshUpdate();

        // Na začiatku nebude viditeľný žiadny znak
        bodyText.maxVisibleCharacters = 0;

        int totalCharacters = bodyText.textInfo.characterCount;

        // Postupne odhaľujeme text po znakoch
        for (int i = 0; i <= totalCharacters; i++)
        {
            bodyText.maxVisibleCharacters = i;
            yield return new WaitForSeconds(letterDelay);
        }

        // Signalizácia, že písanie skončilo
        typingRoutine = null;

        // Počkáme ešte chvíľu pred povolením pokračovania
        yield return new WaitForSeconds(clickDelay);

        // Ak práve nečakáme na telefón, zobrazíme možnosť pokračovať
        if (!waitingForPhone)
        {
            canContinue = true;
            continueText.text = "Klikni kamkoľvek pre pokračovanie";
            StartCoroutine(FadeContinueText());
        }
    }

    IEnumerator FadeContinueText()
    {
        float time = 0f;

        // Jemne zobrazíme text pre pokračovanie
        while (time < 0.2f)
        {
            time += Time.deltaTime;
            continueText.alpha = Mathf.Lerp(0f, 1f, time / 0.2f);
            yield return null;
        }

        continueText.alpha = 1f;
    }

    IEnumerator EndTutorial()
    {
        canContinue = false;

        // Uložíme, že tutorial už bol zobrazený
        SaveTutorialShown();

        // Fade-out panelu
        yield return StartCoroutine(FadeCanvas(1f, 0f));

        // Skryjeme tutorial panel
        tutorialPanel.SetActive(false);

        // Znova zobrazíme peniaze
        if (moneyTextObject != null)
            moneyTextObject.SetActive(true);

        // Znova povolíme hráčovi ovládanie
        if (playerController != null)
            playerController.enabled = true;

        // Znova aktivujeme popup systém telefónu
        if (phonePopup != null)
        {
            phonePopup.enabled = true;
            phonePopup.ScheduleNextPopup();
        }

        // Tento skript už ďalej nepotrebujeme
        enabled = false;
    }

    IEnumerator FadeCanvas(float from, float to)
    {
        float time = 0f;

        // Plynulý prechod alpha hodnoty CanvasGroup
        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(from, to, time / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = to;
    }

    // ──────────────────────────────────────────────────────────────────────────

    string GetSaveKey()
    {
        // Ak existuje MoneyManager, použijeme jeho SaveKey
        if (MoneyManager.Instance != null)
            return MoneyManager.Instance.SaveKey;

        // Záložný názov kľúča pre save
        return "PlayerMoney";
    }

    bool IsTutorialAlreadyShown()
    {
        string saveKey = GetSaveKey();

        // Ak save key vôbec neexistuje, tutorial ešte nebol zobrazený
        if (!PlayerPrefs.HasKey(saveKey))
            return false;

        string json = PlayerPrefs.GetString(saveKey, "");

        // Ak je string prázdny alebo obsahuje iba medzery, berieme to ako neuložené
        if (string.IsNullOrWhiteSpace(json))
            return false;

        try
        {
            TutorialSaveData data = JsonUtility.FromJson<TutorialSaveData>(json);

            // Tutorial považujeme za zobrazený iba vtedy,
            // ak je objekt načítaný a flag tutorialShown je true
            return data != null && data.tutorialShown == true;
        }
        catch
        {
            // Ak je JSON poškodený, radšej tutorial zobrazíme znova
            return false;
        }
    }

    void SaveTutorialShown()
    {
        string saveKey = GetSaveKey();
        TutorialSaveData data = new TutorialSaveData();

        // Ak už nejaké save dáta existujú, pokúsime sa ich načítať
        if (PlayerPrefs.HasKey(saveKey))
        {
            string json = PlayerPrefs.GetString(saveKey, "");

            if (!string.IsNullOrWhiteSpace(json))
            {
                try
                {
                    data = JsonUtility.FromJson<TutorialSaveData>(json) ?? new TutorialSaveData();
                }
                catch
                {
                    // Ak je JSON poškodený, vytvoríme nové dáta
                    data = new TutorialSaveData();
                }
            }
        }

        // Označíme tutorial ako zobrazený
        data.tutorialShown = true;

        // Uložíme aktualizovaný JSON späť do PlayerPrefs
        string updatedJson = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(saveKey, updatedJson);
        PlayerPrefs.Save();
    }
}