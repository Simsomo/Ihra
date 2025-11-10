using UnityEngine;

public class AsphaltPhysicMaterialCreator : MonoBehaviour
{
    void Start()
    {
        // Create a new PhysicMaterial
        PhysicMaterial asphaltPhysicMat = new PhysicMaterial("AsphaltPhysicMaterial");

        // Asphalt should have decent friction and low bounciness:
        asphaltPhysicMat.dynamicFriction = 0.85f;    // Reasonable grip when moving
        asphaltPhysicMat.staticFriction = 0.95f;     // Good grip when stationary
        asphaltPhysicMat.frictionCombine = PhysicMaterialCombine.Average; // Standard combine mode

        asphaltPhysicMat.bounciness = 0.02f;         // Asphalt is not bouncy
        asphaltPhysicMat.bounceCombine = PhysicMaterialCombine.Minimum;

        // Assign this to the TerrainCollider (make sure you have TerrainCollider component on your terrain)
        TerrainCollider terrainCollider = GetComponent<TerrainCollider>();
        if (terrainCollider != null)
        {
            terrainCollider.material = asphaltPhysicMat;
            Debug.Log("Assigned asphalt physics material to terrain.");
        }
        else
        {
            Debug.LogWarning("No TerrainCollider found on this GameObject.");
        }
    }
}
