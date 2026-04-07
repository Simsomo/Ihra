using UnityEngine;

[RequireComponent(typeof(CarPhysics))]
[RequireComponent(typeof(Rigidbody))]
public class CarSlideParticles : MonoBehaviour
{
    [Header("Prefab dymu")]
    public ParticleSystem smokePrefab;

    [Header("Nastavenia")]
    public float maxSmokeRate = 50f;

    private ParticleSystem[] wheelSmokeInstances;
    private CarPhysics carPhysics;
    private Rigidbody rb;

    void Start()
    {
        // Získame potrebné komponenty z auta
        carPhysics = GetComponent<CarPhysics>();
        rb = GetComponent<Rigidbody>();

        // Vytvoríme pole particle systémov pod¾a poètu kolies
        wheelSmokeInstances = new ParticleSystem[carPhysics.wheels.Length];

        // Pre každé koleso vytvoríme jednu inštanciu dymu
        for (int i = 0; i < carPhysics.wheels.Length; i++)
        {
            var wheel = carPhysics.wheels[i];

            // Spawn particle systému na pozícii kolesa
            // localPosition prevedieme do world pozície
            ParticleSystem ps = Instantiate(
                smokePrefab,
                transform.TransformPoint(wheel.localPosition),
                Quaternion.identity,
                transform
            );

            // Na zaèiatku bude dym vypnutý
            ps.Stop();

            // Nastavíme emission rate na 0, aby niè nevychádzalo
            var em = ps.emission;
            em.rateOverTime = 0f;

            // Uložíme si referenciu na particle systém daného kolesa
            wheelSmokeInstances[i] = ps;
        }
    }

    void FixedUpdate()
    {
        // Prejdeme všetky kolesá
        for (int i = 0; i < carPhysics.wheels.Length; i++)
        {
            var ps = wheelSmokeInstances[i];

            // Ak particle systém neexistuje, preskoèíme ho
            if (ps == null) continue;

            var wheel = carPhysics.wheels[i];

            // Aktualizujeme pozíciu particle systému,
            // aby sa stále držal pri kolese
            ps.transform.position = transform.TransformPoint(wheel.localPosition);

            var em = ps.emission;

            // Dym budú robi len zadné kolesá (index 2 a 3)
            bool isRearWheel = (i == 2 || i == 3);

            // Handbrake je teraz bool, takže len kontrolujeme true/false
            bool handbrakePressed = carPhysics.inputHandbrake;

            // Ak je to zadné koleso a hráè drží ruènú brzdu,
            // zapneme dym
            if (isRearWheel && handbrakePressed)
            {
                if (!ps.isPlaying)
                    ps.Play();

                em.rateOverTime = maxSmokeRate;
            }
            else
            {
                // Inak vypneme emission
                em.rateOverTime = 0f;

                // A ak particle systém hrá, zastavíme ho
                if (ps.isPlaying)
                    ps.Stop();
            }
        }
    }
}