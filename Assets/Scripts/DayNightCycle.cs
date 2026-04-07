using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    public Light sun; // Sem priraï Directional Light, ktorı predstavuje slnko
    public float fullDayLength = 120f; // Dåka celého dòa v sekundách
    [Range(0, 1)]
    public float currentTimeOfDay = 0f; // Aktuálny èas dòa (0 = polnoc, 0.5 = poludnie)

    private float timeMultiplier; // Hodnota, ktorou budeme posúva èas v Update

    void Start()
    {
        // Ak slnko nie je ruène priradené, skúsime ho získa z tohto objektu
        if (sun == null)
        {
            sun = GetComponent<Light>();
        }

        // Vypoèítame, o ko¾ko sa má posúva èas za sekundu
        timeMultiplier = 1f / fullDayLength;
    }

    void Update()
    {
        // Aktualizujeme rotáciu a intenzitu slnka
        UpdateSun();

        // Posúvame èas dòa pod¾a deltaTime
        currentTimeOfDay += timeMultiplier * Time.deltaTime;

        // Keï prejdeme celı deò, vrátime sa naspä na zaèiatok
        if (currentTimeOfDay >= 1f)
        {
            currentTimeOfDay = 0f; // Zaèiatok nového dòa
        }
    }

    void UpdateSun()
    {
        // Vypoèítame rotáciu slnka
        // -90 = vıchod / zaèiatok, 270 = západ / koniec celého obehu
        float sunRotation = Mathf.Lerp(-90f, 270f, currentTimeOfDay);

        // Nastavíme rotáciu Directional Light
        // X os = vıška slnka na oblohe
        // Y os = smer svetla do strany
        sun.transform.rotation = Quaternion.Euler(sunRotation, 170f, 0f);

        // Volite¾ne upravujeme intenzitu svetla pod¾a èasu dòa
        float intensity;

        if (currentTimeOfDay < 0.23f || currentTimeOfDay > 0.75f)
        {
            // Noc - slnko nesvieti
            intensity = 0f;
        }
        else if (currentTimeOfDay < 0.25f)
        {
            // Vıchod slnka - postupné rozsvietenie
            intensity = Mathf.InverseLerp(0.23f, 0.25f, currentTimeOfDay);
        }
        else if (currentTimeOfDay > 0.73f)
        {
            // Západ slnka - postupné zhasínanie
            intensity = Mathf.InverseLerp(0.75f, 0.73f, currentTimeOfDay);
        }
        else
        {
            // Deò - plná intenzita
            intensity = 1f;
        }

        // Aplikujeme intenzitu na slnko
        sun.intensity = intensity;
    }
}