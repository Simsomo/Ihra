using UnityEngine;
using UnityEngine.AI;

public class AICarController : MonoBehaviour
{
    [Header("Poèiatoènı waypoint")]
    public GameObject startWaypoint;

    [Header("Pohyb")]
    public float moveSpeed = 12f;
    public float waypointReachDistance = 3f;

    [Header("Vizuál")]
    public Transform[] wheelMeshes;
    public float wheelRotationSpeed = 300f;

    private NavMeshAgent agent;
    private GameObject currentWaypointObj;
    private IntersectionWaypoint currentWaypoint;

    void Start()
    {
        // Získame NavMeshAgent komponent z auta
        agent = GetComponent<NavMeshAgent>();

        // Ak agent chıba, vypíšeme chybu a script ïalej nepokraèuje
        if (agent == null)
        {
            Debug.LogError(name + ": Missing NavMeshAgent!");
            return;
        }

        // Nastavenia pohybu agenta
        agent.speed = moveSpeed;
        agent.angularSpeed = 200f;
        agent.acceleration = 8f;
        agent.autoBraking = false;

        // stoppingDistance nastavíme na 0, aby auto neprestalo ís skôr,
        // ne sa reálne dostane k waypointu
        agent.stoppingDistance = 0f;

        // Ak nie je nastavenı poèiatoènı waypoint, vypíšeme chybu
        if (startWaypoint == null)
        {
            Debug.LogError(name + ": No start waypoint assigned!");
            return;
        }

        // Skontrolujeme, èi má štartovací waypoint správny script
        IntersectionWaypoint startWpScript = startWaypoint.GetComponent<IntersectionWaypoint>();

        if (startWpScript == null)
        {
            Debug.LogError(name + ": Start waypoint has no IntersectionWaypoint component!");
            return;
        }

        // Auto najprv pošleme na samotnı štartovací waypoint,
        // nie hneï na ïalší, aby nezostalo bez cie¾a
        SetWaypoint(startWaypoint);
    }

    void SetWaypoint(GameObject wp)
    {
        // Ochrana, ak waypoint neexistuje
        if (wp == null)
            return;

        // Uloíme si aktuálny waypoint objekt aj jeho script
        currentWaypointObj = wp;
        currentWaypoint = wp.GetComponent<IntersectionWaypoint>();

        // Ak waypoint nemá správny komponent, vypíšeme chybu
        if (currentWaypoint == null)
        {
            Debug.LogError(name + ": Waypoint " + wp.name + " has no IntersectionWaypoint component!");
            return;
        }

        // SetDestination môeme vola len vtedy, keï je agent na NavMeshi
        if (agent.isOnNavMesh)
            agent.SetDestination(wp.transform.position);
        else
            Debug.LogWarning(name + ": Agent is not on NavMesh! Check NavMesh bake and spawn position.");
    }

    void Update()
    {
        // Ak chıba agent alebo waypoint, niè nerobíme
        if (agent == null || currentWaypoint == null || currentWaypointObj == null)
            return;

        // Ak agent ešte nie je na NavMeshi, preskoèíme update logiku
        if (!agent.isOnNavMesh)
            return;

        // Keï sa cesta u nepoèíta a agent je dos blízko waypointu,
        // vyberieme ïalší waypoint
        if (!agent.pathPending && agent.remainingDistance <= waypointReachDistance)
        {
            GameObject next = currentWaypoint.GetNext();

            if (next != null)
            {
                // Ak existuje ïalší waypoint, nastavíme ho
                SetWaypoint(next);
            }
            else
            {
                // Ak ïalší waypoint neexistuje, vrátime sa na zaèiatok,
                // aby auto nezostalo stá navdy
                Debug.LogWarning(name + ": No next waypoint found. Looping back to start.");
                if (startWaypoint != null)
                    SetWaypoint(startWaypoint);
            }
        }

        // Otáèanie kolies pre vizuálny efekt jazdy
        if (wheelMeshes != null)
        {
            foreach (var wheel in wheelMeshes)
            {
                if (wheel != null)
                    wheel.Rotate(Vector3.right, wheelRotationSpeed * Time.deltaTime);
            }
        }
    }

    void OnDrawGizmos()
    {
        // Nakreslí zelenú èiaru dopredu od auta v Scene view,
        // len na debugovanie v editore
        Gizmos.color = Color.green;
        Gizmos.DrawRay(transform.position + Vector3.up * 0.5f, transform.forward * 5f);
    }
}