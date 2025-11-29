using UnityEngine;
using UnityEngine.UI;

public class UISpeedometer : MonoBehaviour
{
    [Header("Speed source")]
    public Rigidbody carRigidbody;       // assign your car’s Rigidbody
    public float maxSpeedKph = 240f;     // max speed represented by full gauge

    [Header("Slices in order (low -> high)")]
    public Image[] speedSlices;          // 0 = Speed_1, 1 = Speed_2, ... 5 = Speed_6

    [Header("Warning lights")]
    public Image lightIcon;             // assigns light_off / light_on
    public Sprite lightOffSprite;
    public Sprite lightOnSprite;

    public Image brakeIcon;             // assigns breaks_off / breaks_on
    public Sprite brakesOffSprite;
    public Sprite brakesOnSprite;

    [Header("Thresholds")]
    public float lightOnSpeedKph = 120f; // e.g. high-speed warning
    public bool brakesApplied;           // set this from your car controller

    float currentSpeedKph;

    void Update()
    {
        UpdateSpeed();
        UpdateSlices();
        UpdateWarningLights();
    }

    void UpdateSpeed()
    {
        // convert m/s to km/h
        currentSpeedKph = carRigidbody.velocity.magnitude * 3.6f;
    }

    void UpdateSlices()
    {
        float t = Mathf.InverseLerp(0f, maxSpeedKph, currentSpeedKph);
        int sliceCount = speedSlices.Length;
        int activeSlices = Mathf.RoundToInt(t * sliceCount);

        for (int i = 0; i < sliceCount; i++)
        {
            bool shouldBeOn = i < activeSlices;
            if (speedSlices[i] != null)
                speedSlices[i].enabled = shouldBeOn;
        }
    }

    void UpdateWarningLights()
    {
        // Speed-based light (e.g. high-speed or traction warning)
        if (lightIcon != null)
        {
            bool highSpeed = currentSpeedKph >= lightOnSpeedKph;
            lightIcon.sprite = highSpeed ? lightOnSprite : lightOffSprite;
        }

        // Brake warning (e.g. handbrake or ABS)
        if (brakeIcon != null)
        {
            brakeIcon.sprite = brakesApplied ? brakesOnSprite : brakesOffSprite;
        }
    }

    // Optional helper so your car script can set this
    public void SetBrakesApplied(bool value)
    {
        brakesApplied = value;
    }
}
