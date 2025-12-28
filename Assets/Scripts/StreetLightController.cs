using UnityEngine;

public class StreetLightController : MonoBehaviour
{
    [Header("Street Lights Parent")]
    public Transform streetLightsParent;  // Assign the parent GameObject here

    [Header("Day-Night Settings")]
    public float dayLengthInSeconds = 120f;
    public float nightStartHour = 0.65f;
    public float nightEndHour = 0.25f;

    private Light[] streetLights;
    private float timeOfDay = 0f;

    void Start()
    {
        if (streetLightsParent == null)
        {
            Debug.LogError("Assign Street Lights Parent in inspector!");
            return;
        }

        // Get all Light components from the defined parent (recursive)
        streetLights = streetLightsParent.GetComponentsInChildren<Light>();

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
        timeOfDay += Time.deltaTime / dayLengthInSeconds;
        timeOfDay %= 1f;

        bool isNight = timeOfDay >= nightStartHour || timeOfDay <= nightEndHour;

        foreach (Light light in streetLights)
        {
            if (light != null)
            {
                light.enabled = isNight;
            }
        }
    }
}
