using UnityEngine;

public class CarLights : MonoBehaviour
{
    [System.Serializable]
    public class LightSet
    {
        public Light lightComponent;
        public MeshRenderer lightMesh; // Optional: For emissive material
        public Material lightOnMaterial;
        public Material lightOffMaterial;
    }

    [Header("Headlights")]
    public LightSet[] headlights = new LightSet[2]; // Left and Right
    public float headlightIntensity = 2f;
    public float headlightRange = 50f;
    public Color headlightColor = Color.white;
    public float spotAngle = 60f;

    [Header("Input Settings")]
    public KeyCode headlightToggleKey = KeyCode.L;

    private bool headlightsOn = false;

    void Start()
    {
        // Initialize headlights
        foreach (LightSet light in headlights)
        {
            if (light.lightComponent != null)
            {
                light.lightComponent.color = headlightColor;
                light.lightComponent.intensity = headlightIntensity;
                light.lightComponent.range = headlightRange;
                light.lightComponent.type = LightType.Spot;
                light.lightComponent.spotAngle = spotAngle;
                light.lightComponent.shadows = LightShadows.Soft;
                light.lightComponent.enabled = false;
            }
        }
    }

    void Update()
    {
        // Toggle headlights
        if (Input.GetKeyDown(headlightToggleKey))
        {
            headlightsOn = !headlightsOn;
            SetLights(headlightsOn);
        }
    }

    void SetLights(bool state)
    {
        foreach (LightSet light in headlights)
        {
            // Enable/disable light component
            if (light.lightComponent != null)
                light.lightComponent.enabled = state;

            // Switch emissive material (optional)
            if (light.lightMesh != null)
            {
                if (state && light.lightOnMaterial != null)
                    light.lightMesh.material = light.lightOnMaterial;
                else if (!state && light.lightOffMaterial != null)
                    light.lightMesh.material = light.lightOffMaterial;
            }
        }
    }

    // Public method for external control
    public void SetHeadlights(bool state)
    {
        headlightsOn = state;
        SetLights(state);
    }

    public bool AreHeadlightsOn()
    {
        return headlightsOn;
    }
}