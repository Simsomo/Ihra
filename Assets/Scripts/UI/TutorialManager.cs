using System.Collections;
using TMPro;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject tutorialPanel;
    public CanvasGroup canvasGroup;
    public TMP_Text titleText;
    public TMP_Text bodyText;
    public TMP_Text continueText;

    [Header("UI to Hide")]
    public GameObject moneyTextObject;

    [Header("Hráè")]
    public MonoBehaviour playerController;

    [Header("Other Scripts")]
    public PhonePopup phonePopup;

    [Header("Písanie textu")]
    public float letterDelay = 0.03f;
    public float clickDelay = 3.5f;
    public float fadeDuration = 0.25f;

    [TextArea(2, 4)]
    public string movementText = "Pomocou W a S jazdíš dopredu a dozadu, A a D slúžia na zatáèanie a medzerník je ruèná brzda.";
    [TextArea(2, 4)]
    public string objectiveText = "Vyzdvihni objednávku a doruè ju na správnu adresu. Za každé doruèenie získaš peniaze.";

    private int step = 0;
    private bool canContinue = false;
    private Coroutine typingRoutine;

    [System.Serializable]
    private class TutorialSaveData
    {
        public float money;
        public int speedLevel = 1;
        public int gripLevel = 1;
        public int deliveryLevel = 1;
        public int bonusLevel = 1;
        public int frequencyLevel = 1;
        public bool tutorialShown = false;
    }

    void Start()
    {
        if (IsTutorialAlreadyShown())
        {
            tutorialPanel.SetActive(false);

            if (moneyTextObject != null)
                moneyTextObject.SetActive(true);

            if (playerController != null)
                playerController.enabled = true;

            if (phonePopup != null)
                phonePopup.enabled = true;

            enabled = false;
            return;
        }

        if (moneyTextObject != null)
            moneyTextObject.SetActive(false);

        if (playerController != null)
            playerController.enabled = false;

        if (phonePopup != null)
        {
            phonePopup.StopAllPopups();
            phonePopup.enabled = false;
        }

        tutorialPanel.SetActive(true);
        canvasGroup.alpha = 0f;
        StartCoroutine(BeginTutorial());
    }

    IEnumerator BeginTutorial()
    {
        yield return StartCoroutine(FadeCanvas(0f, 1f));
        ShowStep(0);
    }

    void Update()
    {
        if (!tutorialPanel.activeSelf) return;
        if (!canContinue) return;

        if (Input.GetMouseButtonDown(0) || Input.touchCount > 0)
        {
            if (step == 0)
            {
                step = 1;
                ShowStep(1);
            }
            else
            {
                StartCoroutine(EndTutorial());
            }
        }
    }

    void ShowStep(int index)
    {
        canContinue = false;
        continueText.alpha = 0f;

        if (typingRoutine != null)
            StopCoroutine(typingRoutine);

        if (index == 0)
        {
            titleText.text = "Ovládanie";
            typingRoutine = StartCoroutine(TypeText(movementText));
        }
        else if (index == 1)
        {
            titleText.text = "Cie¾ hry";
            typingRoutine = StartCoroutine(TypeText(objectiveText));
        }
    }

    IEnumerator TypeText(string message)
    {
        bodyText.text = message;
        bodyText.ForceMeshUpdate();
        bodyText.maxVisibleCharacters = 0;

        int totalCharacters = bodyText.textInfo.characterCount;

        for (int i = 0; i <= totalCharacters; i++)
        {
            bodyText.maxVisibleCharacters = i;
            yield return new WaitForSeconds(letterDelay);
        }

        yield return new WaitForSeconds(clickDelay);

        canContinue = true;
        continueText.text = "Klikni kamko¾vek pre pokraèovanie";
        StartCoroutine(FadeContinueText());
    }

    IEnumerator FadeContinueText()
    {
        float time = 0f;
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

        SaveTutorialShown();

        yield return StartCoroutine(FadeCanvas(1f, 0f));

        tutorialPanel.SetActive(false);

        if (moneyTextObject != null)
            moneyTextObject.SetActive(true);

        if (playerController != null)
            playerController.enabled = true;

        if (phonePopup != null)
        {
            phonePopup.enabled = true;
            phonePopup.ScheduleNextPopup();
        }

        enabled = false;
    }

    IEnumerator FadeCanvas(float from, float to)
    {
        float time = 0f;
        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(from, to, time / fadeDuration);
            yield return null;
        }
        canvasGroup.alpha = to;
    }

    string GetSaveKey()
    {
        if (MoneyManager.Instance != null)
            return MoneyManager.Instance.SaveKey;

        return "PlayerMoney";
    }

    bool IsTutorialAlreadyShown()
    {
        string saveKey = GetSaveKey();

        if (!PlayerPrefs.HasKey(saveKey))
            return false;

        string json = PlayerPrefs.GetString(saveKey, "");
        if (string.IsNullOrEmpty(json))
            return false;

        try
        {
            TutorialSaveData data = JsonUtility.FromJson<TutorialSaveData>(json);
            return data != null && data.tutorialShown;
        }
        catch
        {
            return false;
        }
    }

    void SaveTutorialShown()
    {
        string saveKey = GetSaveKey();
        TutorialSaveData data = new TutorialSaveData();

        if (PlayerPrefs.HasKey(saveKey))
        {
            string json = PlayerPrefs.GetString(saveKey, "");

            if (!string.IsNullOrEmpty(json))
            {
                try
                {
                    data = JsonUtility.FromJson<TutorialSaveData>(json);
                }
                catch
                {
                    data = new TutorialSaveData();
                }
            }
        }

        data.tutorialShown = true;

        string updatedJson = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(saveKey, updatedJson);
        PlayerPrefs.Save();
    }
}