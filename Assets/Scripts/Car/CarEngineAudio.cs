using UnityEngine;

[RequireComponent(typeof(CarPhysics))]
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
}
