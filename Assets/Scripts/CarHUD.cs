using UnityEngine;
using TMPro;  // Add this for TextMeshPro

public class CarHUD : MonoBehaviour
{
    public Rigidbody carRigidbody;                  // Assign your car's Rigidbody
    public TextMeshProUGUI speedText;               // TextMeshPro UI component for speed
    public TextMeshProUGUI rpmText;                 // TextMeshPro UI component for RPM
    public TextMeshProUGUI gearText;                // TextMeshPro UI component for gear

    public CarPhysics carPhysicsScript;             // Reference to your car physics script to get gear info

    void Update()
    {
        if (carRigidbody != null)
        {
            float speedKmh = carRigidbody.velocity.magnitude * 3.6f;
            float rpmEstimate = (speedKmh / carPhysicsScript.gearRatios[carPhysicsScript.currentGear]) * 50f;
            rpmText.text = $"RPM: {rpmEstimate:F0}";


            // Estimate RPM from average wheel rotation speed (simplified)
            float avgWheelRpm = 0f;
            if (carPhysicsScript != null)
            {
                float sumRpm = 0f;
                int count = 0;
                foreach (var wheel in carPhysicsScript.wheels)
                {
                    if(wheel.wheelVisual != null)
{
                        var rb = wheel.wheelVisual.GetComponent<Rigidbody>();
                        float angularSpeed = rb ? rb.angularVelocity.magnitude : 0f;
                        float rpm = angularSpeed * (60f / 360f);
                        sumRpm += rpm;
                        count++;
                    }
                }
                avgWheelRpm = (count > 0) ? sumRpm / count : 0f;
            }

            rpmText.text = $"RPM: {avgWheelRpm:F0}";

        }
    }
}
