using UnityEngine;
using UnityEngine.UI;
using TMPro;  // Add this for TextMeshPro

public class UISpeedometer : MonoBehaviour
{
    [Header("Speed source")]
    public Rigidbody carRigidbody;       // assign your car’s Rigidbody
    public float maxSpeedKph = 240f;     // max speed represented by full gauge

    [Header("Speed display text")]
    public TMP_Text speedText;           // assign your TextMeshProUGUI component here

    [Header("Slices in order (low -> high)")]
    public Image[] speedSlices;          // 0 = Speed_1, 1 = Speed_2, ... 5 = Speed_6

    [Header("Warning lights")]
    public Image lightIcon;             // assigns light_off / light_on
    public Sprite lightOffSprite;
    public Sprite lightOnSprite;

    public Image brakeIcon;             // assigns brakes_off / brakes_on
    public Sprite brakesOffSprite;
    public Sprite brakesOnSprite;

    [Header("Thresholds")]
    public float lightOnSpeedKph = 120f; // e.g. high-speed warning

    float currentSpeedKph;
    bool handbrakePressed = false;
    bool lightToggleState = false;

    void Update()
    {
        UpdateSpeed();
        UpdateSlices();
        HandleInput();
        UpdateWarningLights();
        UpdateSpeedText();
    }

    void UpdateSpeed()
    {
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

    void HandleInput()
    {
        handbrakePressed = Input.GetKey(KeyCode.Space);  // Replace with your actual handbrake key
        if (Input.GetKeyDown(KeyCode.L))
        {
            lightToggleState = !lightToggleState;
        }
    }

    void UpdateWarningLights()
    {
        if (lightIcon != null)
        {
            lightIcon.sprite = lightToggleState ? lightOnSprite : lightOffSprite;
        }
        if (brakeIcon != null)
        {
            brakeIcon.sprite = handbrakePressed ? brakesOnSprite : brakesOffSprite;
        }
    }

    void UpdateSpeedText()
    {
        if (speedText != null)
        {
            int speedRounded = Mathf.RoundToInt(currentSpeedKph);
            speedText.text = speedRounded.ToString();

            if (speedRounded < 100)
            {
                speedText.alignment = TMPro.TextAlignmentOptions.Center;
            }
            else
            {
                speedText.alignment = TMPro.TextAlignmentOptions.Left; // or Right, depending on your layout
            }
        }
    }
}
