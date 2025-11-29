using UnityEngine;

public class SpeedUISpawner : MonoBehaviour
{
    public GameObject speedMeterPrefab; // Assign your prefab in Inspector
    public GameObject canvas;           // Assign your Canvas in Inspector
    public Rigidbody carRigidbody;      // Assign your car’s Rigidbody here

    void Start()
    {
        if (speedMeterPrefab != null && canvas != null)
        {
            GameObject meter = Instantiate(speedMeterPrefab, canvas.transform);
            meter.transform.localPosition = Vector3.zero;
            meter.transform.localRotation = Quaternion.identity;
            meter.transform.localScale = Vector3.one;

            // Get the UISpeedometer script from instantiated prefab
            UISpeedometer uiSpeedo = meter.GetComponent<UISpeedometer>();
            if (uiSpeedo != null)
            {
                uiSpeedo.carRigidbody = carRigidbody;
            }
            else
            {
                Debug.LogWarning("UISpeedometer script not found on prefab");
            }
        }
    }
}
