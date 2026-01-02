using UnityEngine;

[RequireComponent(typeof(CarPhysics))]
[RequireComponent(typeof(Rigidbody))]
public class CarEngineAudio : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource startupSource;
    public AudioSource idleSource;
    public AudioSource lowRPMSource;
    public AudioSource medRPMSource;
    public AudioSource highRPMSource;
    public AudioSource maxRPMSource;

    [Header("Pitch Settings")]
    public float minPitch = 0.8f;
    public float maxPitch = 1.6f;

    [Header("RPM Settings")]
    public float maxRPM = 7000f;

    [Header("Tyre & Crash Audio")]
    public AudioSource skidSource;
    public float skidVolume = 0.8f;

    public AudioSource crashSource;
    public AudioClip[] crashClips;
    public float crashMinImpact = 5f;
    public float crashMaxImpact = 20f;

    private CarPhysics carPhysics;
    private bool startupPlayed = false;

    void Start()
    {
        carPhysics = GetComponent<CarPhysics>();

        // Setup looping sources
        SetupLoop(idleSource);
        SetupLoop(lowRPMSource);
        SetupLoop(medRPMSource);
        SetupLoop(highRPMSource);
        SetupLoop(maxRPMSource);

        // Setup skid source
        if (skidSource != null)
        {
            skidSource.loop = true;
            skidSource.playOnAwake = false;
            skidSource.volume = 0f;
            skidSource.Play();
        }

        // Start loops silent
        idleSource.Play();
        lowRPMSource.Play();
        medRPMSource.Play();
        highRPMSource.Play();
        maxRPMSource.Play();

        SetAllVolumes(0f);
    }

    void Update()
    {
        // === ENGINE STARTUP ===
        if (carPhysics.IsEngineStarted() && !startupPlayed)
        {
            startupPlayed = true;
            startupSource.Play();
        }

        float rpm = Mathf.Max(carPhysics.GetEngineRPM(), carPhysics.idleRPM);
        float rpmPercent = Mathf.Clamp01(rpm / maxRPM);

        // === SHIFT RPM DIP ===
        if (carPhysics.IsShifting())
        {
            float shiftProgress = carPhysics.GetShiftProgress();
            rpmPercent *= Mathf.Lerp(1f, 0.6f, Mathf.Sin(shiftProgress * Mathf.PI));
        }

        // === VOLUME BLENDING ===
        idleSource.volume = Mathf.Clamp01(1f - rpmPercent * 2.2f);
        lowRPMSource.volume = Mathf.Clamp01(1f - Mathf.Abs(rpmPercent - 0.25f) * 4f);
        medRPMSource.volume = Mathf.Clamp01(1f - Mathf.Abs(rpmPercent - 0.5f) * 4f);
        highRPMSource.volume = Mathf.Clamp01(1f - Mathf.Abs(rpmPercent - 0.75f) * 4f);
        maxRPMSource.volume = Mathf.Clamp01((rpmPercent - 0.85f) * 6f);

        // === PITCH ===
        float pitch = Mathf.Lerp(minPitch, maxPitch, rpmPercent);
        ApplyPitch(pitch);

        // === SKID AUDIO ===
        HandleSkidAudio();
    }

    void SetupLoop(AudioSource source)
    {
        source.loop = true;
        source.playOnAwake = false;
        source.volume = 0f;
    }

    void ApplyPitch(float pitch)
    {
        idleSource.pitch = pitch;
        lowRPMSource.pitch = pitch;
        medRPMSource.pitch = pitch;
        highRPMSource.pitch = pitch;
        maxRPMSource.pitch = pitch;
    }

    void SetAllVolumes(float value)
    {
        idleSource.volume = value;
        lowRPMSource.volume = value;
        medRPMSource.volume = value;
        highRPMSource.volume = value;
        maxRPMSource.volume = value;
    }

    void HandleSkidAudio()
    {
        if (skidSource == null || carPhysics == null) return;

        // Same condition as particles: rear wheels + handbrake
        bool rearHandbrake = carPhysics.inputHandbrake > 0.1f;

        if (rearHandbrake)
        {
            skidSource.volume = skidVolume;
            skidSource.pitch = 0.9f + carPhysics.inputHandbrake * 0.3f;
        }
        else
        {
            skidSource.volume = 0f;
        }
    }

    // Crash sounds based on impact strength
    void OnCollisionEnter(Collision collision)
    {
        if (crashSource == null || crashClips == null || crashClips.Length == 0)
            return;

        float impact = collision.relativeVelocity.magnitude;
        if (impact < crashMinImpact) return;

        float vol = Mathf.InverseLerp(crashMinImpact, crashMaxImpact, impact);
        vol = Mathf.Clamp01(vol);

        crashSource.clip = crashClips[Random.Range(0, crashClips.Length)];
        crashSource.volume = vol;
        crashSource.pitch = Random.Range(0.9f, 1.1f);
        crashSource.Play();
    }
}
