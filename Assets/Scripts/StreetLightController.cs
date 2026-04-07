using UnityEngine;

public class StreetLightController : MonoBehaviour
{
    [Header("Street Lights Parent")]
    public Transform streetLightsParent;  // Sem priraï parent objekt, pod ktorým sú všetky poulièné lampy

    [Header("Day-Night Settings")]
    public float dayLengthInSeconds = 120f; // Dåžka celého dòa v sekundách
    public float nightStartHour = 0.65f;    // Èas, kedy zaèína noc
    public float nightEndHour = 0.25f;      // Èas, kedy noc konèí

    private Light[] streetLights;           // Pole všetkých svetiel pod parent objektom
    private float timeOfDay = 0f;           // Aktuálny èas dòa v rozsahu 0 až 1

    void Start()
    {
        // Kontrola, èi je priradený parent objekt so svetlami
        if (streetLightsParent == null)
        {
            Debug.LogError("Assign Street Lights Parent in inspector!");
            return;
        }

        // Získame všetky Light komponenty z parent objektu aj jeho potomkov
        streetLights = streetLightsParent.GetComponentsInChildren<Light>();

        // Kontrola, èi sa nejaké svetlá našli
        if (streetLights.Length == 0)
        {
            Debug.LogError("No lights found in " + streetLightsParent.name);
        }
        else
        {
            Debug.Log("Found " + streetLights.Length + " lights in " + streetLightsParent.name);
        }
    }

    void Update()
    {
        // Posúvame èas dòa pod¾a deltaTime
        timeOfDay += Time.deltaTime / dayLengthInSeconds;

        // Udržíme hodnotu v rozsahu 0 až 1
        timeOfDay %= 1f;

        // Je noc, ak sme za nightStartHour alebo pred nightEndHour
        // Toto funguje aj cez prechod cez polnoc
        bool isNight = timeOfDay >= nightStartHour || timeOfDay <= nightEndHour;

        // Prejdeme všetky poulièné svetlá
        foreach (Light light in streetLights)
        {
            if (light != null)
            {
                // Zapneme ich v noci, cez deò vypneme
                light.enabled = isNight;
            }
        }
    }
}