using UnityEngine;

[RequireComponent(typeof(CarPhysics))]
[RequireComponent(typeof(Rigidbody))]
public class CarSlideParticles : MonoBehaviour
{
    [Header("Smoke Prefab")]
    public ParticleSystem smokePrefab;

    [Header("Settings")]
    public float maxSmokeRate = 50f;

    private ParticleSystem[] wheelSmokeInstances;
    private CarPhysics carPhysics;
    private Rigidbody rb;

    void Start()
    {
        carPhysics = GetComponent<CarPhysics>();
        rb = GetComponent<Rigidbody>();

        wheelSmokeInstances = new ParticleSystem[carPhysics.wheels.Length];

        for (int i = 0; i < carPhysics.wheels.Length; i++)
        {
            var wheel = carPhysics.wheels[i];
            ParticleSystem ps = Instantiate(
                smokePrefab,
                transform.TransformPoint(wheel.localPosition),
                Quaternion.identity,
                transform
            );
            ps.Stop();
            var em = ps.emission;
            em.rateOverTime = 0f;
            wheelSmokeInstances[i] = ps;
        }
    }

    void FixedUpdate()
    {
        for (int i = 0; i < carPhysics.wheels.Length; i++)
        {
            var ps = wheelSmokeInstances[i];
            if (ps == null) continue;

            var wheel = carPhysics.wheels[i];

            // Update position to follow wheel
            ps.transform.position = transform.TransformPoint(wheel.localPosition);

            var em = ps.emission;

            // Only rear wheels (index 2 and 3) and only when handbrake pressed
            bool isRearWheel = (i == 2 || i == 3);
            bool handbrakePressed = carPhysics.inputHandbrake; // FIX: was > 0.1f, inputHandbrake is now bool

            if (isRearWheel && handbrakePressed)
            {
                if (!ps.isPlaying)
                    ps.Play();
                em.rateOverTime = maxSmokeRate;
            }
            else
            {
                em.rateOverTime = 0f;
                if (ps.isPlaying)
                    ps.Stop();
            }
        }
    }
}