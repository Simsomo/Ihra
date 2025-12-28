using UnityEngine;
using UnityEngine.UI;

public class RandomImageSpawner : MonoBehaviour
{
    [Header("Prefab & UI parent")]
    public GameObject smallPhonePrefab;  // Profil_specf prefab
    public Transform parentForUI;        // Canvas or other UI parent

    [Header("Objects to open")]
    public GameObject bigPhone;          // First object to show
    public GameObject secondObject;      // Second object to show

    [Header("Random spawn time (seconds)")]
    public float minDelay = 2f;
    public float maxDelay = 5f;

    [Header("Fade settings")]
    public float fadeDuration = 1f;

    void Start()
    {
        if (bigPhone != null) bigPhone.SetActive(false);
        if (secondObject != null) secondObject.SetActive(false);

        StartCoroutine(SpawnPhoneAfterRandomTime());
    }

    System.Collections.IEnumerator SpawnPhoneAfterRandomTime()
    {
        float delay = Random.Range(minDelay, maxDelay);
        yield return new WaitForSeconds(delay);

        GameObject instance = Instantiate(smallPhonePrefab, parentForUI);

        // Fade in via CanvasGroup
        CanvasGroup cg = instance.GetComponent<CanvasGroup>();
        if (cg != null)
        {
            cg.alpha = 0f;
            StartCoroutine(FadeIn(cg));
        }

        // Make it work as a button
        Button btn = instance.GetComponentInChildren<Button>();
        if (btn != null)
        {
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() =>
            {
                if (bigPhone != null) bigPhone.SetActive(true);
                if (secondObject != null) secondObject.SetActive(true);

                // Optional: remove the small phone after pressing
                Destroy(instance);
            });
        }
    }

    System.Collections.IEnumerator FadeIn(CanvasGroup cg)
    {
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            cg.alpha = Mathf.Clamp01(t / fadeDuration);
            yield return null;
        }
        cg.alpha = 1f;
    }
}
