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
    public float rpmSmoothing = 8f;

    [Header("Gear Shift Audio")]
    [Tooltip("How far RPM drops on upshift (0 = no drop, 1 = drops to idle).")]
    [Range(0f, 1f)]
    public float upshiftRPMDrop = 0.40f;
    [Tooltip("How much RPM blips up on downshift.")]
    [Range(1f, 2f)]
    public float downshiftRPMBlip = 1.25f;
    [Tooltip("How quickly the RPM offset fades back to zero after a shift.")]
    public float shiftRPMRecovery = 5f;

    [Header("Tyre & Crash Audio")]
    public AudioSource skidSource;
    public float skidVolume = 0.8f;
    public AudioSource crashSource;
    public AudioClip[] crashClips;
    public float crashMinImpact = 5f;
    public float crashMaxImpact = 20f;

    private CarPhysics carPhysics;
    private Rigidbody rb;
    private bool startupPlayed = false;

    private float rpmSmoothed = 0f;
    private float rpmAtShiftStart = 0f;
    private float shiftRPMOffset = 0f;
    private bool wasShifting = false;
    private int lastGear = 1;

    void Start()
    {
        carPhysics = GetComponent<CarPhysics>();
        rb = GetComponent<Rigidbody>();

        SetupLoop(idleSource);
        SetupLoop(lowRPMSource);
        SetupLoop(medRPMSource);
        SetupLoop(highRPMSource);
        SetupLoop(maxRPMSource);

        if (idleSource) idleSource.Play();
        if (lowRPMSource) lowRPMSource.Play();
        if (medRPMSource) medRPMSource.Play();
        if (highRPMSource) highRPMSource.Play();
        if (maxRPMSource) maxRPMSource.Play();

        SetAllVolumes(0f);

        if (skidSource != null)
        {
            skidSource.loop = true;
            skidSource.playOnAwake = false;
            skidSource.volume = 0f;
            skidSource.Play();
        }

        lastGear = carPhysics != null ? carPhysics.currentGear : 1;

        // FIX (minor): initialize rpmSmoothed to idleRPM instead of 0.
        // Was causing pitch to snap up from minimum on the first few frames
        // before the engine starts, producing an audible startup glitch.
        rpmSmoothed = carPhysics != null ? carPhysics.idleRPM : 850f;
    }

    void Update()
    {
        if (carPhysics == null) return;

        if (carPhysics.IsEngineStarted() && !startupPlayed)
        {
            startupPlayed = true;
            if (startupSource) startupSource.Play();
        }

        bool isShifting = carPhysics.IsShifting();
        int currentGear = carPhysics.currentGear;

        // Snapshot RPM at the START of each shift so the offset is calculated
        // from a reliable base before rpmSmoothed has moved toward the new value
        if (!wasShifting && isShifting)
        {
            rpmAtShiftStart = rpmSmoothed;
            int delta = currentGear - lastGear;

            if (delta > 0)
                shiftRPMOffset = -(rpmAtShiftStart * upshiftRPMDrop);
            else if (delta < 0)
                shiftRPMOffset = rpmAtShiftStart * (downshiftRPMBlip - 1f);

            lastGear = currentGear;
        }

        wasShifting = isShifting;

        // Fade offset back to zero — starts immediately so dip plays DURING the shift
        shiftRPMOffset = Mathf.Lerp(shiftRPMOffset, 0f, Time.deltaTime * shiftRPMRecovery);

        float rawRPM = carPhysics.GetRPM();
        rpmSmoothed = Mathf.Lerp(rpmSmoothed, rawRPM, Time.deltaTime * rpmSmoothing);

        float audioRPM = Mathf.Max(rpmSmoothed + shiftRPMOffset, carPhysics.idleRPM);
        float rpmPercent = Mathf.Clamp01(audioRPM / maxRPM);

        if (idleSource) idleSource.volume = Mathf.Clamp01(1f - rpmPercent * 2.2f);
        if (lowRPMSource) lowRPMSource.volume = Mathf.Clamp01(1f - Mathf.Abs(rpmPercent - 0.25f) * 4f);
        if (medRPMSource) medRPMSource.volume = Mathf.Clamp01(1f - Mathf.Abs(rpmPercent - 0.50f) * 4f);
        if (highRPMSource) highRPMSource.volume = Mathf.Clamp01(1f - Mathf.Abs(rpmPercent - 0.75f) * 4f);
        if (maxRPMSource) maxRPMSource.volume = Mathf.Clamp01((rpmPercent - 0.85f) * 6f);

        float pitch = Mathf.Lerp(minPitch, maxPitch, rpmPercent);
        ApplyPitch(pitch);

        HandleSkidAudio();
    }

    void SetupLoop(AudioSource src)
    {
        if (!src) return;
        src.loop = true; src.playOnAwake = false; src.volume = 0f;
    }

    void ApplyPitch(float pitch)
    {
        if (idleSource) idleSource.pitch = pitch;
        if (lowRPMSource) lowRPMSource.pitch = pitch;
        if (medRPMSource) medRPMSource.pitch = pitch;
        if (highRPMSource) highRPMSource.pitch = pitch;
        if (maxRPMSource) maxRPMSource.pitch = pitch;
    }

    void SetAllVolumes(float v)
    {
        if (idleSource) idleSource.volume = v;
        if (lowRPMSource) lowRPMSource.volume = v;
        if (medRPMSource) medRPMSource.volume = v;
        if (highRPMSource) highRPMSource.volume = v;
        if (maxRPMSource) maxRPMSource.volume = v;
    }

    void HandleSkidAudio()
    {
        if (skidSource == null || carPhysics == null) return;
        if (carPhysics.inputHandbrake)
        {
            skidSource.volume = skidVolume;
            skidSource.pitch = 1.2f;
        }
        else skidSource.volume = 0f;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (crashSource == null || crashClips == null || crashClips.Length == 0) return;
        float impact = collision.relativeVelocity.magnitude;
        if (impact < crashMinImpact) return;

        float vol = Mathf.Clamp01(Mathf.InverseLerp(crashMinImpact, crashMaxImpact, impact));
        crashSource.clip = crashClips[Random.Range(0, crashClips.Length)];
        crashSource.volume = vol;
        crashSource.pitch = Random.Range(0.9f, 1.1f);
        crashSource.Play();
    }
}