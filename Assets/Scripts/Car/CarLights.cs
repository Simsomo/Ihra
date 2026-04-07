using UnityEngine;

public class CarLights : MonoBehaviour
{
    [System.Serializable]
    public class LightSet
    {
        public Light lightComponent;
        public MeshRenderer lightMesh; // VoliteænÈ: mesh pre svietiaci materi·l
        public Material lightOnMaterial;
        public Material lightOffMaterial;
    }

    [Header("PrednÈ svetl·")]
    public LightSet[] headlights = new LightSet[2]; // ºavÈ a pravÈ svetlo
    public float headlightIntensity = 2f;
    public float headlightRange = 50f;
    public Color headlightColor = Color.white;
    public float spotAngle = 60f;

    [Header("Nastavenia inputu")]
    public KeyCode headlightToggleKey = KeyCode.L;

    private bool headlightsOn = false;

    void Start()
    {
        // Inicializ·cia predn˝ch svetiel
        foreach (LightSet light in headlights)
        {
            if (light.lightComponent != null)
            {
                // NastavÌme z·kladnÈ parametre svetla
                light.lightComponent.color = headlightColor;
                light.lightComponent.intensity = headlightIntensity;
                light.lightComponent.range = headlightRange;
                light.lightComponent.type = LightType.Spot;
                light.lightComponent.spotAngle = spotAngle;
                light.lightComponent.shadows = LightShadows.Soft;

                // Na zaËiatku bud˙ svetl· vypnutÈ
                light.lightComponent.enabled = false;
            }
        }
    }

    void Update()
    {
        // Prepnutie svetiel po stlaËenÌ kl·vesy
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
            // Zapnutie alebo vypnutie Light komponentu
            if (light.lightComponent != null)
                light.lightComponent.enabled = state;

            // Prepnutie emissive materi·lu na svetle (voliteænÈ)
            if (light.lightMesh != null)
            {
                if (state && light.lightOnMaterial != null)
                    light.lightMesh.material = light.lightOnMaterial;
                else if (!state && light.lightOffMaterial != null)
                    light.lightMesh.material = light.lightOffMaterial;
            }
        }
    }

    // Verejn· metÛda, ak chceö svetl· ovl·daù z inÈho scriptu
    public void SetHeadlights(bool state)
    {
        headlightsOn = state;
        SetLights(state);
    }

    // Vr·ti inform·ciu, Ëi s˙ svetl· zapnutÈ
    public bool AreHeadlightsOn()
    {
        return headlightsOn;
    }
}