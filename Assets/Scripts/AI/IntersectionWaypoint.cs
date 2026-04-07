using UnityEngine;

public class IntersectionWaypoint : MonoBehaviour
{
    [Tooltip("Všetky možné ďalšie waypointy z tohto bodu")]
    public GameObject[] nextWaypoints;

    [Tooltip("Sem priraď všetky križovatky, do ktorých tento waypoint patrí")]
    public GameObject[] intersections;

    // Uloží si posledný vybraný waypoint,
    // aby sa ten istý neopakoval stále dokola
    private GameObject lastChosenWaypoint;

    public GameObject GetNext()
    {
        // Ak nie sú nastavené žiadne ďalšie waypointy, vrátime null
        if (nextWaypoints == null || nextWaypoints.Length == 0)
            return null;

        // Ak existuje len jeden ďalší waypoint,
        // rovno ho vrátime
        if (nextWaypoints.Length == 1)
        {
            lastChosenWaypoint = nextWaypoints[0];
            return nextWaypoints[0];
        }

        GameObject chosenWaypoint = null;
        int safety = 0;

        // Náhodne vyberáme ďalší waypoint
        // a snažíme sa nevybrať ten istý ako naposledy
        do
        {
            chosenWaypoint = nextWaypoints[Random.Range(0, nextWaypoints.Length)];
            safety++;
        }
        while (chosenWaypoint == lastChosenWaypoint && safety < 10);

        // Uložíme si naposledy vybraný waypoint
        lastChosenWaypoint = chosenWaypoint;

        return chosenWaypoint;
    }

    public bool BelongsToIntersection(GameObject intersection)
    {
        // Ak waypoint nemá priradené križovatky, nepatrí do žiadnej
        if (intersections == null)
            return false;

        // Prejdeme všetky križovatky a skontrolujeme,
        // či medzi nimi je aj tá zadaná
        foreach (var inter in intersections)
        {
            if (inter == intersection)
                return true;
        }

        return false;
    }

    void OnDrawGizmos()
    {
        // Ak nie sú ďalšie waypointy, nie je čo kresliť
        if (nextWaypoints == null)
            return;

        // Ak waypoint patrí do nejakej križovatky,
        // zobrazí sa červenou, inak cyan farbou
        Gizmos.color = (intersections != null && intersections.Length > 0)
            ? Color.red
            : Color.cyan;

        // Nakreslí bod waypointu v Scene view
        Gizmos.DrawSphere(transform.position, 0.4f);

        // Zelenými čiarami nakreslí prepojenia
        // na všetky ďalšie waypointy
        Gizmos.color = Color.green;
        foreach (var wp in nextWaypoints)
        {
            if (wp != null)
                Gizmos.DrawLine(transform.position, wp.transform.position);
        }
    }
}