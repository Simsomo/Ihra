using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarEngineAudio : MonoBehaviour
{
    public AudioSource idleSource;
    public AudioSource runningSource;
    public AudioSource reverseSource;
    public Rigidbody carRigidbody;

    void Update()
    {
        float speed = carRigidbody.velocity.magnitude;

        // Set idle sound lower volume when moving fast
        idleSource.volume = Mathf.Lerp(1f, 0f, speed / 10f);

        // Pitch engine sound up with speed (adjust multiplier to match sound!)
        runningSource.pitch = Mathf.Lerp(1f, 2f, speed / 50f);
        runningSource.volume = Mathf.Lerp(0f, 1f, speed / 5f);

        // Activate reverse sound if moving backward (negative velocity)
        if (Vector3.Dot(carRigidbody.velocity, transform.forward) < -0.1f)
            reverseSource.volume = 1f;
        else
            reverseSource.volume = 0f;
    }
}

