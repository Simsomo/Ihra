using System;
using System.Collections;
using UnityEngine;
using TMPro;
using DG.Tweening;

public class FinishScreenAnimato : MonoBehaviour
{
    [Header("Finish Panel (NOT Canvas)")]
    public GameObject finishPanel;

    [Header("VALUE Texts")]
    public TextMeshProUGUI casText;
    public TextMeshProUGUI cestaText;
    public TextMeshProUGUI cenaText;
    public TextMeshProUGUI bonusText;
    public TextMeshProUGUI ziskText;

    [Header("Grades")]
    public GameObject[] grades = new GameObject[5];

    [Header("Test/Debug Values (Editor Only)")]
    public float testDistanceKm = 10f;
    public float testMissionTimeSec = 30f;
    public float earnedMoney = 0f;  // Nastaví sa z DeliveryManager

    [Header("Animation")]
    public float textRevealDelay = 0.8f;
    public float countTime = 1.5f;
    public float autoHideDelay = 8f;

    [Header("Tween Options")]
    public bool ignoreTimeScale = false;

    public event Action OnHidden;

    private int[] points = new int[5];
    private int finalGradeIndex;
    private Coroutine animRoutine;

    void Awake()
    {
        HideAllTexts();
        HideAllGrades();

        if (finishPanel != null)
            finishPanel.SetActive(false);
        else
            Debug.LogError("FinishScreenAnimator: finishPanel NOT ASSIGNED");
    }

    public void Play()
    {
        if (animRoutine != null)
            StopCoroutine(animRoutine);

        StopAllCoroutines();
        KillAllTweens();

        HideAllTexts();
        HideAllGrades();
        CalculateAllPoints();

        if (finishPanel == null)
        {
            Debug.LogError("FinishScreenAnimator.Play(): finishPanel NULL");
            return;
        }

        finishPanel.SetActive(true);
        animRoutine = StartCoroutine(SequentialAnimation());
    }

    IEnumerator SequentialAnimation()
    {
        yield return AnimateText(0, casText);
        yield return WaitDelay(textRevealDelay);

        yield return AnimateText(1, cestaText);
        yield return WaitDelay(textRevealDelay);

        yield return AnimateText(2, cenaText);
        yield return WaitDelay(textRevealDelay);

        yield return AnimateText(3, bonusText);
        yield return WaitDelay(textRevealDelay);

        yield return AnimateText(4, ziskText);

        yield return WaitDelay(0.5f);
        ShowFinalGrade();

        yield return WaitDelay(autoHideDelay);

        if (finishPanel != null)
            finishPanel.SetActive(false);

        OnHidden?.Invoke();
        animRoutine = null;
    }

    IEnumerator AnimateText(int index, TextMeshProUGUI text)
    {
        if (text == null)
        {
            Debug.LogError($"AnimateText: Text at index {index} is NULL");
            yield break;
        }

        text.DOKill(true);
        text.transform.DOKill(true);

        text.alpha = 0f;
        text.transform.localScale = Vector3.zero;
        text.text = "0";

        Sequence seq = DOTween.Sequence().SetUpdate(ignoreTimeScale);

        seq.Join(text.DOFade(1f, 0.6f).SetUpdate(ignoreTimeScale));
        seq.Join(text.transform.DOScale(1.1f, 0.6f).SetEase(Ease.OutBack).SetUpdate(ignoreTimeScale));

        seq.Append(DOTween.To(
                () => 0,
                x => text.text = x.ToString(),
                points[index],
                countTime
            )
            .SetEase(Ease.OutQuad)
            .SetUpdate(ignoreTimeScale));

        yield return seq.WaitForCompletion();
    }

    IEnumerator WaitDelay(float seconds)
    {
        if (ignoreTimeScale) yield return new WaitForSecondsRealtime(seconds);
        else yield return new WaitForSeconds(seconds);
    }

    /// <summary>
    /// Používa REÁLNE hodnoty z DeliveryManager + MoneyManager.BonusLevel
    /// </summary>
    void CalculateAllPoints()
    {
        // Čas (rýchlejší = viac bodov)
        points[0] = Mathf.Max(0, 9000 - (int)(testMissionTimeSec * 10f));

        // Cesta (kratšia = viac bodov)
        points[1] = Mathf.Max(0, 9000 - (int)(testDistanceKm * 50f));

        // Cena (z výpočtu v DeliveryManager)
        points[2] = (int)(earnedMoney * 450f);

        // Bonus (z MoneyManager.BonusLevel 1-7 → 0-1.5 * 1000)
        float bonusLevel = MoneyManager.Instance != null ? MoneyManager.Instance.BonusLevel : 1;
        float b = Mathf.Lerp(0f, 1.5f, (bonusLevel - 1f) / 6f);
        points[3] = (int)(b * 1000f);

        // Celkový zisk
        points[4] = points[0] + points[1] + points[2] + points[3];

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
        foreach (var g in grades)
            if (g) g.SetActive(false);

        if (finalGradeIndex >= 0 && finalGradeIndex < grades.Length && grades[finalGradeIndex] != null)
        {
            GameObject g = grades[finalGradeIndex];
            g.SetActive(true);
            g.transform.localScale = Vector3.zero;

            g.transform.DOKill(true);
            g.transform.DOScale(1.5f, 0.8f).SetEase(Ease.OutElastic).SetUpdate(ignoreTimeScale);
        }
    }

    void HideAllTexts()
    {
        if (casText) casText.alpha = 0f;
        if (cestaText) cestaText.alpha = 0f;
        if (cenaText) cenaText.alpha = 0f;
        if (bonusText) bonusText.alpha = 0f;
        if (ziskText) ziskText.alpha = 0f;
    }

    void HideAllGrades()
    {
        foreach (var g in grades)
            if (g) g.SetActive(false);
    }

    void KillAllTweens()
    {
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