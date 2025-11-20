using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    public Light sun; // Assign your directional light representing the sun
    public float fullDayLength = 120f; // Duration of a full day in seconds
    [Range(0, 1)]
    public float currentTimeOfDay = 0f; // Start time (0 = midnight, 0.5 = noon)

    private float timeMultiplier;

    void Start()
    {
        if (sun == null)
        {
            sun = GetComponent<Light>();
        }
        timeMultiplier = 1f / fullDayLength;
    }

    void Update()
    {
        UpdateSun();
        currentTimeOfDay += timeMultiplier * Time.deltaTime;
        if (currentTimeOfDay >= 1f)
        {
            currentTimeOfDay = 0f; // Loop back to start of day
        }
    }

    void UpdateSun()
    {
        // Calculate sun's rotation (sun rises in east (-90), sets in west (270))
        float sunRotation = Mathf.Lerp(-90f, 270f, currentTimeOfDay);
        sun.transform.rotation = Quaternion.Euler(sunRotation, 170f, 0f);

        // Optional: Adjust sun intensity based on time of day
        float intensity;
        if (currentTimeOfDay < 0.23f || currentTimeOfDay > 0.75f)
        {
            // Night time
            intensity = 0f;
        }
        else if (currentTimeOfDay < 0.25f)
        {
            // Sunrise
            intensity = Mathf.InverseLerp(0.23f, 0.25f, currentTimeOfDay);
        }
        else if (currentTimeOfDay > 0.73f)
        {
            // Sunset
            intensity = Mathf.InverseLerp(0.75f, 0.73f, currentTimeOfDay);
        }
        else
        {
            // Day time
            intensity = 1f;
        }
        sun.intensity = intensity;
    }
}
