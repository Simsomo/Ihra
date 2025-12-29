using UnityEngine;

[RequireComponent(typeof(CarPhysics))]
[RequireComponent(typeof(Rigidbody))]
public class CarSlideParticles : MonoBehaviour
{
    [Header("Smoke Prefab")]
    public ParticleSystem smokePrefab;

    private ParticleSystem[] wheelSmokeInstances;
    private CarPhysics carPhysics;
    private Rigidbody rb;

    void Start()
    {
        carPhysics = GetComponent<CarPhysics>();
        rb = GetComponent<Rigidbody>();

        wheelSmokeInstances = new ParticleSystem[carPhysics.wheels.Length];

        // Instantiate one smoke system per wheel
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

            // Emission OFF initially
            var em = ps.emission;
            ParticleSystem.MinMaxCurve rate = em.rateOverTime;
            rate.constant = 0f;
            em.rateOverTime = rate;

            wheelSmokeInstances[i] = ps;
        }
    }

    void FixedUpdate()
    {
        for (int i = 0; i < carPhysics.wheels.Length; i++)
        {
            var ps = wheelSmokeInstances[i];
            if (ps == null) continue;

            // Update position to follow wheel
            ps.transform.position =
                transform.TransformPoint(carPhysics.wheels[i].localPosition);

            var em = ps.emission;
            ParticleSystem.MinMaxCurve rate = em.rateOverTime;

            bool handbrake =
                carPhysics.inputHandbrake > 0.1f &&
                (i == 2 || i == 3);

            if (handbrake)
            {
                if (!ps.isPlaying)
                    ps.Play();

                rate.constant = 50f;
            }
            else
            {
                rate.constant = 0f;
                ps.Stop();
            }

            em.rateOverTime = rate;
        }
    }
}
