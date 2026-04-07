using UnityEngine;
using UnityEngine.UI;
using TMPro;  // TextMeshPro namespace pre prácu s TMP textom

public class UISpeedometer : MonoBehaviour
{
    [Header("Speed source")]
    public Rigidbody carRigidbody;       // Sem priraï Rigidbody auta
    public float maxSpeedKph = 240f;     // Maximálna rıchlos, pri ktorej bude ukazovate¾ plnı

    [Header("Speed display text")]
    public TMP_Text speedText;           // Sem priraï TextMeshProUGUI komponent pre zobrazenie rıchlosti

    [Header("Slices in order (low -> high)")]
    public Image[] speedSlices;          // Pole obrázkov segmentov rıchlomera (od najnišieho po najvyšší)

    [Header("Warning lights")]
    public Image lightIcon;              // Ikona svetiel
    public Sprite lightOffSprite;        // Sprite pre vypnuté svetlá
    public Sprite lightOnSprite;         // Sprite pre zapnuté svetlá

    public Image brakeIcon;              // Ikona ruènej brzdy / bàzd
    public Sprite brakesOffSprite;       // Sprite pre vypnuté brzdy
    public Sprite brakesOnSprite;        // Sprite pre aktívne brzdy

    [Header("Thresholds")]
    public float lightOnSpeedKph = 120f; // Hranica rıchlosti pre warning (aktuálne sa tu ešte nevyuíva)

    float currentSpeedKph;               // Aktuálna rıchlos auta v km/h
    bool handbrakePressed = false;       // Èi je momentálne stlaèená ruèná brzda
    bool lightToggleState = false;       // Stav svetiel (zapnuté / vypnuté)

    void Update()
    {
        // Kadı frame obnovíme všetky prvky UI rıchlomera
        UpdateSpeed();
        UpdateSlices();
        HandleInput();
        UpdateWarningLights();
        UpdateSpeedText();
    }

    void UpdateSpeed()
    {
        // Rigidbody.velocity.magnitude vracia rıchlos v m/s
        // Násobením 3.6 ju prevedieme na km/h
        currentSpeedKph = carRigidbody.velocity.magnitude * 3.6f;
    }

    void UpdateSlices()
    {
        // Prevedieme aktuálnu rıchlos na hodnotu od 0 do 1
        float t = Mathf.InverseLerp(0f, maxSpeedKph, currentSpeedKph);

        // Zistíme poèet segmentov rıchlomera
        int sliceCount = speedSlices.Length;

        // Pod¾a rıchlosti vypoèítame, ko¾ko segmentov má by zapnutıch
        int activeSlices = Mathf.RoundToInt(t * sliceCount);

        // Prejdeme všetky segmenty a zapneme len tie, ktoré majú svieti
        for (int i = 0; i < sliceCount; i++)
        {
            bool shouldBeOn = i < activeSlices;

            if (speedSlices[i] != null)
                speedSlices[i].enabled = shouldBeOn;
        }
    }

    void HandleInput()
    {
        // Kontrola, èi hráè drí medzerník = ruèná brzda
        handbrakePressed = Input.GetKey(KeyCode.Space);

        // Po stlaèení klávesy L sa prepne stav svetiel
        if (Input.GetKeyDown(KeyCode.L))
        {
            lightToggleState = !lightToggleState;
        }
    }

    void UpdateWarningLights()
    {
        // Nastavenie ikonky svetiel pod¾a aktuálneho stavu
        if (lightIcon != null)
        {
            lightIcon.sprite = lightToggleState ? lightOnSprite : lightOffSprite;
        }

        // Nastavenie ikonky bàzd pod¾a toho, èi je stlaèenı handbrake
        if (brakeIcon != null)
        {
            brakeIcon.sprite = handbrakePressed ? brakesOnSprite : brakesOffSprite;
        }
    }

    void UpdateSpeedText()
    {
        if (speedText != null)
        {
            // Zaokrúhlime rıchlos na celé èíslo
            int speedRounded = Mathf.RoundToInt(currentSpeedKph);

            // Zobrazíme rıchlos ako text
            speedText.text = speedRounded.ToString();

            // Pri menších èíslach necháme text vycentrovanı
            if (speedRounded < 100)
            {
                speedText.alignment = TMPro.TextAlignmentOptions.Center;
            }
            else
            {
                // Pri trojcifernıch èíslach zarovnáme text do¾ava
                // (alebo doprava pod¾a toho, ako máš spravenı layout)
                speedText.alignment = TMPro.TextAlignmentOptions.Left;
            }
        }
    }
}