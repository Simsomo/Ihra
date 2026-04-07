using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(CarPhysics))]
[RequireComponent(typeof(Rigidbody))]
public class CarEngineAudio : MonoBehaviour
{
    [Header("Audio zdroje")]
    public AudioSource startupSource;
    public AudioSource idleSource;
    public AudioSource lowRPMSource;
    public AudioSource medRPMSource;
    public AudioSource highRPMSource;
    public AudioSource maxRPMSource;

    [Header("Nastavenia pitchu")]
    public float minPitch = 0.8f;
    public float maxPitch = 1.6f;

    [Header("Nastavenia RPM")]
    public float maxRPM = 7000f;
    public float rpmSmoothing = 5f;

    [Header("Zvuk radenia")]
    [Tooltip("O koľko RPM klesne pri preradení nahor (0 = bez poklesu, 1 = padne až na idle).")]
    [Range(0f, 1f)]
    public float upshiftRPMDrop = 0.30f;

    [Tooltip("O koľko RPM sa motor krátko vytiahne pri preradení nadol.")]
    [Range(1f, 2f)]
    public float downshiftRPMBlip = 1.15f;

    [Tooltip("Ako rýchlo sa posun RPM po radení vráti späť na nulu.")]
    public float shiftRPMRecovery = 4f;

    [Header("Zvuk šmyku")]
    public AudioSource skidSource;
    public float skidVolume = 0.8f;

    [Header("Zvuk nárazu")]
    public AudioSource crashSource;
    public AudioClip[] crashClips;

    [Tooltip("Minimálna sila nárazu, aby sa spustil crash zvuk (m/s).")]
    public float crashMinImpact = 10f;

    [Tooltip("Sila nárazu, pri ktorej hrá crash zvuk na plnú hlasitosť (m/s).")]
    public float crashMaxImpact = 18f;

    [Tooltip("Minimálne náhle spomalenie (m/s na frame), ktoré môže spustiť crash zvuk.")]
    public float crashDecelThreshold = 18f;

    [Tooltip("Cooldown v sekundách medzi crash zvukmi, aby sa nespamovali.")]
    public float crashCooldown = 1.5f;

    private CarPhysics carPhysics;
    private Rigidbody rb;
    private bool startupPlayed = false;

    private float rpmSmoothed = 0f;
    private float rpmAtShiftStart = 0f;
    private float shiftRPMOffset = 0f;
    private bool wasShifting = false;
    private int lastGear = 1;

    private float prevSpeedKmh = 0f;
    private float maxSpeedHoldTimer = 0f;

    private float crashCooldownTimer = 0f;

    void Start()
    {
        // Získame komponenty auta
        carPhysics = GetComponent<CarPhysics>();
        rb = GetComponent<Rigidbody>();

        // Nastavíme všetky slučkové audio zdroje
        SetupLoop(idleSource);
        SetupLoop(lowRPMSource);
        SetupLoop(medRPMSource);
        SetupLoop(highRPMSource);
        SetupLoop(maxRPMSource);

        // Spustíme looping vrstvy, ale budú na začiatku stíšené
        if (idleSource) idleSource.Play();
        if (lowRPMSource) lowRPMSource.Play();
        if (medRPMSource) medRPMSource.Play();
        if (highRPMSource) highRPMSource.Play();
        if (maxRPMSource) maxRPMSource.Play();

        // Nastavíme všetky hlasitosti na nulu
        SetAllVolumes(0f);

        // Nastavenie skid zvuku
        if (skidSource != null)
        {
            skidSource.loop = true;
            skidSource.playOnAwake = false;
            skidSource.volume = 0f;
            skidSource.Play();
        }

        // Uložíme si počiatočný gear a RPM
        lastGear = carPhysics != null ? carPhysics.currentGear : 1;
        rpmSmoothed = carPhysics != null ? carPhysics.idleRPM : 850f;
    }

    void Update()
    {
        if (carPhysics == null) return;

        // Odpočítavanie cooldownu pre crash zvuk
        if (crashCooldownTimer > 0f)
            crashCooldownTimer -= Time.deltaTime;

        // Zvuk štartu motora sa prehrá iba raz
        if (carPhysics.IsEngineStarted() && !startupPlayed)
        {
            startupPlayed = true;
            if (startupSource) startupSource.Play();
        }

        // Zistíme, či práve prebieha radenie
        bool isShifting = carPhysics.IsShifting();
        int currentGear = carPhysics.currentGear;

        // Keď radenie práve začalo, vypočítame posun RPM
        if (!wasShifting && isShifting)
        {
            rpmAtShiftStart = rpmSmoothed;
            int delta = currentGear - lastGear;

            // Pri preradení nahor RPM krátko klesne
            if (delta > 0)
                shiftRPMOffset = -(rpmAtShiftStart * upshiftRPMDrop);
            // Pri preradení nadol RPM krátko vyskočí
            else if (delta < 0)
                shiftRPMOffset = rpmAtShiftStart * (downshiftRPMBlip - 1f);

            lastGear = currentGear;
        }

        wasShifting = isShifting;

        // Posun RPM po radení sa postupne vracia späť na nulu
        shiftRPMOffset = Mathf.Lerp(shiftRPMOffset, 0f, Time.deltaTime * shiftRPMRecovery);

        // Zoberieme reálne RPM motora
        float rawRPM = carPhysics.GetRPM();

        // Stabilizácia pri maximálnej rýchlosti
        float speedKmh = carPhysics.GetSpeedKmh();
        float speedRatio = speedKmh / Mathf.Max(carPhysics.maxSpeedKmh, 1f);
        bool nearMaxSpeed = speedRatio > 0.92f && Mathf.Abs(speedKmh - prevSpeedKmh) / Time.deltaTime < 3f;
        prevSpeedKmh = speedKmh;

        if (nearMaxSpeed)
        {
            maxSpeedHoldTimer += Time.deltaTime;
            if (maxSpeedHoldTimer > 0.3f)
                rawRPM = Mathf.Lerp(rawRPM, maxRPM * 0.65f, Time.deltaTime * 2.5f);
        }
        else
        {
            maxSpeedHoldTimer = 0f;
        }

        // Vyhladenie RPM, aby zvuk neskákal príliš prudko
        float smoothFactor = Mathf.Lerp(rpmSmoothing, rpmSmoothing * 0.5f, Mathf.Clamp01(rpmSmoothed / maxRPM));
        rpmSmoothed = Mathf.Lerp(rpmSmoothed, rawRPM, Time.deltaTime * smoothFactor);

        // Výpočet finálneho audio RPM vrátane posunu po radení
        float audioRPM = Mathf.Max(rpmSmoothed + shiftRPMOffset, carPhysics.idleRPM);
        float rpmPercent = Mathf.Clamp01(audioRPM / maxRPM);

        // Výpočet hlasitosti pre jednotlivé vrstvy zvuku podľa RPM
        float idleVol = Mathf.Clamp01(1f - rpmPercent * 2.5f);
        float lowVol = Mathf.Clamp01(1f - Mathf.Abs(rpmPercent - 0.20f) * 5f);
        float medVol = Mathf.Clamp01(1f - Mathf.Abs(rpmPercent - 0.50f) * 4f);
        float highVol = Mathf.Clamp01(1f - Mathf.Abs(rpmPercent - 0.75f) * 4.5f);
        float maxVol = Mathf.Clamp01((rpmPercent - 0.70f) * 4f);

        // Ak motor nie je naštartovaný, všetko stíšime
        if (!carPhysics.IsEngineStarted())
            idleVol = lowVol = medVol = highVol = maxVol = 0f;

        // Plynulé nastavovanie hlasitosti jednotlivých vrstiev
        if (idleSource) idleSource.volume = Mathf.Lerp(idleSource.volume, idleVol, Time.deltaTime * 8f);
        if (lowRPMSource) lowRPMSource.volume = Mathf.Lerp(lowRPMSource.volume, lowVol, Time.deltaTime * 8f);
        if (medRPMSource) medRPMSource.volume = Mathf.Lerp(medRPMSource.volume, medVol, Time.deltaTime * 8f);
        if (highRPMSource) highRPMSource.volume = Mathf.Lerp(highRPMSource.volume, highVol, Time.deltaTime * 8f);
        if (maxRPMSource) maxRPMSource.volume = Mathf.Lerp(maxRPMSource.volume, maxVol, Time.deltaTime * 8f);

        // Pitch sa mení podľa RPM
        float pitch = Mathf.Lerp(minPitch, maxPitch, rpmPercent);
        ApplyPitch(pitch);

        // Aktualizujeme zvuk šmyku
        HandleSkidAudio();
    }

    // --- CRASH: detekcia cez kolíziu ---
    // Zachytí priamy náraz z fyziky (nefunguje)
    void OnCollisionEnter(Collision collision)
    {
        if (crashCooldownTimer > 0f) return;

        float impact = collision.relativeVelocity.magnitude;
        if (impact < crashMinImpact) return;

        float vol = Mathf.Clamp01(Mathf.InverseLerp(crashMinImpact, crashMaxImpact, impact));
        PlayCrash(vol);
    }

    void PlayCrash(float volume)
    {
        // Ak nie sú pripravené crash audio zdroje alebo klipy, nič neprehrávame
        if (crashSource == null || crashClips == null || crashClips.Length == 0) return;

        crashSource.Stop();
        crashSource.clip = crashClips[Random.Range(0, crashClips.Length)];
        crashSource.volume = volume;
        crashSource.pitch = Random.Range(0.88f, 1.12f);
        crashSource.Play();

        crashCooldownTimer = crashCooldown;
    }

    void SetupLoop(AudioSource src)
    {
        // Nastaví loop audio zdroj tak, aby bol pripravený na engine vrstvy
        if (!src) return;
        src.loop = true;
        src.playOnAwake = false;
        src.volume = 0f;
    }

    void ApplyPitch(float pitch)
    {
        // Rovnaký pitch aplikujeme na všetky motorové vrstvy
        if (idleSource) idleSource.pitch = pitch;
        if (lowRPMSource) lowRPMSource.pitch = pitch;
        if (medRPMSource) medRPMSource.pitch = pitch;
        if (highRPMSource) highRPMSource.pitch = pitch;
        if (maxRPMSource) maxRPMSource.pitch = pitch;
    }

    void SetAllVolumes(float v)
    {
        // Nastaví rovnakú hlasitosť na všetky motorové vrstvy
        if (idleSource) idleSource.volume = v;
        if (lowRPMSource) lowRPMSource.volume = v;
        if (medRPMSource) medRPMSource.volume = v;
        if (highRPMSource) highRPMSource.volume = v;
        if (maxRPMSource) maxRPMSource.volume = v;
    }

    void HandleSkidAudio()
    {
        if (skidSource == null || carPhysics == null) return;

        float targetVol = 0f;
        float targetPitch = 1f;

        // Ak hráč drží ručnú brzdu, pridáme skidding zvuk
        if (carPhysics.inputHandbrake)
        {
            float speedFactor = Mathf.Clamp01(carPhysics.GetSpeedKmh() / 30f);
            targetVol = skidVolume * speedFactor;
            targetPitch = Mathf.Lerp(0.9f, 1.3f, speedFactor);
        }

        // Plynulé doladenie hlasitosti a pitchu skid zvuku
        skidSource.volume = Mathf.Lerp(skidSource.volume, targetVol, Time.deltaTime * 10f);
        skidSource.pitch = Mathf.Lerp(skidSource.pitch, targetPitch, Time.deltaTime * 6f);
    }
}