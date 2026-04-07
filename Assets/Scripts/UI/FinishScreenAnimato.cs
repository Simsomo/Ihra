using System;
using System.Collections;
using UnityEngine;
using TMPro;
using DG.Tweening;

public class FinishScreenAnimato : MonoBehaviour
{
    [Header("Finish Panel (NIE Canvas)")]
    public GameObject finishPanel;

    [Header("VALUE texty")]
    public TextMeshProUGUI casText;
    public TextMeshProUGUI cestaText;
    public TextMeshProUGUI cenaText;
    public TextMeshProUGUI bonusText;
    public TextMeshProUGUI ziskText;

    [Header("Hodnotenia")]
    public GameObject[] grades = new GameObject[5];

    [Header("Test/Debug hodnoty (len v Editore)")]
    public float testDistanceKm = 10f;
    public float testMissionTimeSec = 30f;
    public float earnedMoney = 0f;  // Nastaví sa z DeliveryManager

    [Header("Animácia")]
    public float textRevealDelay = 0.8f;
    public float countTime = 1.5f;
    public float autoHideDelay = 8f;

    [Header("Tween možnosti")]
    public bool ignoreTimeScale = false;

    public event Action OnHidden;

    private int[] points = new int[5];
    private int finalGradeIndex;
    private Coroutine animRoutine;

    void Awake()
    {
        // Skryjeme všetky texty a ratingy na začiatku
        HideAllTexts();
        HideAllGrades();

        // Finish panel je na začiatku vypnutý
        if (finishPanel != null)
            finishPanel.SetActive(false);
        else
            Debug.LogError("FinishScreenAnimator: finishPanel NOT ASSIGNED");
    }

    public void Play()
    {
        // Ak nejaká animácia už beží, zastavíme ju
        if (animRoutine != null)
            StopCoroutine(animRoutine);

        StopAllCoroutines();
        KillAllTweens();

        // Znovu skryjeme všetko pred prehratím animácie
        HideAllTexts();
        HideAllGrades();
        CalculateAllPoints();

        if (finishPanel == null)
        {
            Debug.LogError("FinishScreenAnimator.Play(): finishPanel NULL");
            return;
        }

        // Zapneme panel a spustíme sekvenčnú animáciu
        finishPanel.SetActive(true);
        animRoutine = StartCoroutine(SequentialAnimation());
    }

    IEnumerator SequentialAnimation()
    {
        // Postupne animujeme všetky texty jeden po druhom
        yield return AnimateText(0, casText);
        yield return WaitDelay(textRevealDelay);

        yield return AnimateText(1, cestaText);
        yield return WaitDelay(textRevealDelay);

        yield return AnimateText(2, cenaText);
        yield return WaitDelay(textRevealDelay);

        yield return AnimateText(3, bonusText);
        yield return WaitDelay(textRevealDelay);

        yield return AnimateText(4, ziskText);

        // Krátka pauza a potom ukážeme finálnu známku
        yield return WaitDelay(0.5f);
        ShowFinalGrade();

        // Po určitej dobe panel automaticky zmizne
        yield return WaitDelay(autoHideDelay);

        if (finishPanel != null)
            finishPanel.SetActive(false);

        OnHidden?.Invoke();
        animRoutine = null;
    }

    IEnumerator AnimateText(int index, TextMeshProUGUI text)
    {
        // Ochrana proti null referencii
        if (text == null)
        {
            Debug.LogError($"AnimateText: Text at index {index} is NULL");
            yield break;
        }

        // Zrušíme staré tweens na texte a jeho transforme
        text.DOKill(true);
        text.transform.DOKill(true);

        // Začiatok animácie: text je neviditeľný a malý
        text.alpha = 0f;
        text.transform.localScale = Vector3.zero;
        text.text = "0";

        // Vytvoríme DOTween sekvenciu
        Sequence seq = DOTween.Sequence().SetUpdate(ignoreTimeScale);

        // Fade-in + scale-up naraz
        seq.Join(text.DOFade(1f, 0.6f).SetUpdate(ignoreTimeScale));
        seq.Join(text.transform.DOScale(1.1f, 0.6f).SetEase(Ease.OutBack).SetUpdate(ignoreTimeScale));

        // Potom odpočítavanie čísla až na cieľovú hodnotu
        seq.Append(DOTween.To(
                () => 0,
                x => text.text = x.ToString(),
                points[index],
                countTime
            )
            .SetEase(Ease.OutQuad)
            .SetUpdate(ignoreTimeScale));

        // Počkáme, kým sekvencia skončí
        yield return seq.WaitForCompletion();
    }

    IEnumerator WaitDelay(float seconds)
    {
        // Ak ignorujeme timeScale, používame realtime wait
        if (ignoreTimeScale) yield return new WaitForSecondsRealtime(seconds);
        else yield return new WaitForSeconds(seconds);
    }

    /// <summary>
    /// Používa REÁLNE hodnoty z DeliveryManager + MoneyManager.BonusLevel
    /// </summary>
    void CalculateAllPoints()
    {
        // Čas: čím rýchlejšie, tým viac bodov
        points[0] = Mathf.Max(0, 9000 - (int)(testMissionTimeSec * 10f));

        // Cesta: čím kratšia, tým viac bodov
        points[1] = Mathf.Max(0, 9000 - (int)(testDistanceKm * 50f));

        // Cena: z hodnoty zarobenej v misii
        points[2] = (int)(earnedMoney * 450f);

        // Bonus: podľa bonus levelu od MoneyManagera
        float bonusLevel = MoneyManager.Instance != null ? MoneyManager.Instance.BonusLevel : 1;
        float b = Mathf.Lerp(0f, 1.5f, (bonusLevel - 1f) / 6f);
        points[3] = (int)(b * 1000f);

        // Celkový zisk
        points[4] = points[0] + points[1] + points[2] + points[3];

        // Podľa skóre vyberieme finálnu známku
        finalGradeIndex = points[4] switch
        {
            >= 36000 => 4,
            >= 32000 => 3,
            >= 24000 => 2,
            >= 16000 => 1,
            _ => 0
        };
    }

    void ShowFinalGrade()
    {
        // Skryjeme všetky grade objekty
        foreach (var g in grades)
            if (g) g.SetActive(false);

        // Ukážeme iba výslednú známku
        if (finalGradeIndex >= 0 && finalGradeIndex < grades.Length && grades[finalGradeIndex] != null)
        {
            GameObject g = grades[finalGradeIndex];
            g.SetActive(true);
            g.transform.localScale = Vector3.zero;

            // Jemný elastic scale-in efekt
            g.transform.DOKill(true);
            g.transform.DOScale(1.5f, 0.8f).SetEase(Ease.OutElastic).SetUpdate(ignoreTimeScale);
        }
    }

    void HideAllTexts()
    {
        // Všetky texty nastavíme na priehľadné
        if (casText) casText.alpha = 0f;
        if (cestaText) cestaText.alpha = 0f;
        if (cenaText) cenaText.alpha = 0f;
        if (bonusText) bonusText.alpha = 0f;
        if (ziskText) ziskText.alpha = 0f;
    }

    void HideAllGrades()
    {
        // Skryjeme všetky grade objekty
        foreach (var g in grades)
            if (g) g.SetActive(false);
    }

    void KillAllTweens()
    {
        // Zrušíme všetky tweeny na textoch a grafoch, aby sa neprekrývali
        if (casText) { casText.DOKill(true); casText.transform.DOKill(true); }
        if (cestaText) { cestaText.DOKill(true); cestaText.transform.DOKill(true); }
        if (cenaText) { cenaText.DOKill(true); cenaText.transform.DOKill(true); }
        if (bonusText) { bonusText.DOKill(true); bonusText.transform.DOKill(true); }
        if (ziskText) { ziskText.DOKill(true); ziskText.transform.DOKill(true); }

        if (grades != null)
        {
            foreach (var g in grades)
                if (g) g.transform.DOKill(true);
        }
    }
}