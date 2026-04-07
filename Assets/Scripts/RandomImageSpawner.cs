using UnityEngine;
using UnityEngine.UI;

public class RandomImageSpawner : MonoBehaviour
{
    [Header("Prefab & UI parent")]
    public GameObject smallPhonePrefab;  // Prefab malého telefónu (napr. notifikácia)
    public Transform parentForUI;        // Canvas alebo inı UI parent, pod ktorı sa prefab vytvorí

    [Header("Objects to open")]
    public GameObject bigPhone;          // Prvı objekt, ktorı sa má po kliknutí zobrazi
    public GameObject secondObject;      // Druhı objekt, ktorı sa má po kliknutí zobrazi

    [Header("Random spawn time (seconds)")]
    public float minDelay = 2f;          // Minimálny èas èakania pred spawnom
    public float maxDelay = 5f;          // Maximálny èas èakania pred spawnom

    [Header("Fade settings")]
    public float fadeDuration = 1f;      // Ako dlho trvá fade-in animácia

    void Start()
    {
        // Na zaèiatku skryjeme oba objekty, ktoré sa majú zobrazi a po kliknutí
        if (bigPhone != null) bigPhone.SetActive(false);
        if (secondObject != null) secondObject.SetActive(false);

        // Spustíme coroutine, ktorá po náhodnom èase vytvorí telefón
        StartCoroutine(SpawnPhoneAfterRandomTime());
    }

    System.Collections.IEnumerator SpawnPhoneAfterRandomTime()
    {
        // Vygenerujeme náhodné oneskorenie medzi minDelay a maxDelay
        float delay = Random.Range(minDelay, maxDelay);

        // Poèkáme danı èas
        yield return new WaitForSeconds(delay);

        // Vytvoríme inštanciu prefab-u pod zadanım UI parentom
        GameObject instance = Instantiate(smallPhonePrefab, parentForUI);

        // Skúsime nájs CanvasGroup na fade-in efekt
        CanvasGroup cg = instance.GetComponent<CanvasGroup>();
        if (cg != null)
        {
            // Zaèneme úplne nevidite¾nı
            cg.alpha = 0f;

            // Spustíme fade-in coroutine
            StartCoroutine(FadeIn(cg));
        }

        // Skúsime nájs Button komponent v potomkoch prefab-u
        Button btn = instance.GetComponentInChildren<Button>();
        if (btn != null)
        {
            // Odstránime všetky predchádzajúce listenery
            btn.onClick.RemoveAllListeners();

            // Pridáme novı listener po kliknutí
            btn.onClick.AddListener(() =>
            {
                // Zobrazíme hlavnı telefón
                if (bigPhone != null) bigPhone.SetActive(true);

                // Zobrazíme aj druhı objekt
                if (secondObject != null) secondObject.SetActive(true);

                // Volite¾ne znièíme malı telefón po kliknutí
                Destroy(instance);
            });
        }
    }

    System.Collections.IEnumerator FadeIn(CanvasGroup cg)
    {
        float t = 0f;

        // Postupne zvyšujeme alpha od 0 po 1
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            cg.alpha = Mathf.Clamp01(t / fadeDuration);
            yield return null;
        }

        // Na konci nastavíme plnú vidite¾nos
        cg.alpha = 1f;
    }
}