using UnityEngine;

public class IntersectionWaypoint : MonoBehaviour
{
    [Tooltip("All possible next waypoints from this point")]
    public GameObject[] nextWaypoints;

    [Tooltip("Leave empty for equal probability")]
    public float[] weights;

    [Tooltip("Assign all intersections this waypoint belongs to")]
    public GameObject[] intersections;  // ← changed from single to array

    public GameObject GetNext()
    {
        if (nextWaypoints == null || nextWaypoints.Length == 0) return null;
        if (nextWaypoints.Length == 1) return nextWaypoints[0];

        float totalWeight = 0f;
        float[] w = (weights != null && weights.Length == nextWaypoints.Length)
            ? weights : null;

        for (int i = 0; i < nextWaypoints.Length; i++)
            totalWeight += w != null ? w[i] : 1f;

        float roll = Random.Range(0f, totalWeight);
        float cumulative = 0f;
        for (int i = 0; i < nextWaypoints.Length; i++)
        {
            cumulative += w != null ? w[i] : 1f;
            if (roll <= cumulative) return nextWaypoints[i];
        }

        return nextWaypoints[0];
    }

    // Optional helper: check if this waypoint belongs to a specific intersection
    public bool BelongsToIntersection(GameObject intersection)
    {
        if (intersections == null) return false;
        foreach (var inter in intersections)
            if (inter == intersection) return true;
        return false;
    }

    void OnDrawGizmos()
    {
        if (nextWaypoints == null) return;

        // Red if belongs to ANY intersection, cyan otherwise
        Gizmos.color = (intersections != null && intersections.Length > 0)
            ? Color.red : Color.cyan;

        Gizmos.DrawSphere(transform.position, 0.4f);
        Gizmos.color = Color.green;
        foreach (var wp in nextWaypoints)
            if (wp != null) Gizmos.DrawLine(transform.position, wp.transform.position);
    }
}