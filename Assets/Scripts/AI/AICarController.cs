using UnityEngine;
using UnityEngine.AI;

public class AICarController : MonoBehaviour
{
    [Header("Starting Waypoint")]
    public GameObject startWaypoint;

    [Header("Movement")]
    public float moveSpeed = 12f;
    public float waypointReachDistance = 3f;
    public float approachDistance = 7f;

    [Header("Visuals")]
    public Transform[] wheelMeshes;
    public float wheelRotationSpeed = 300f;

    private NavMeshAgent agent;
    private GameObject currentWaypointObj;
    private IntersectionWaypoint currentWaypoint;
    private bool mustWait = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = moveSpeed;
        agent.angularSpeed = 200f;
        agent.acceleration = 8f;
        agent.autoBraking = false;
        agent.stoppingDistance = waypointReachDistance;

        SetWaypoint(startWaypoint);
    }

    void SetWaypoint(GameObject wp)
    {
        if (wp == null) return;
        currentWaypointObj = wp;
        currentWaypoint = wp.GetComponent<IntersectionWaypoint>();
        agent.SetDestination(wp.transform.position);
    }

    void Update()
    {
        if (agent == null || currentWaypoint == null) return;

        mustWait = false;

        // Give-way logic — check ALL intersections this waypoint belongs to
        if (currentWaypoint.intersections != null && currentWaypoint.intersections.Length > 0)
        {
            float distToWP = Vector3.Distance(transform.position, currentWaypointObj.transform.position);
            if (distToWP < approachDistance)
            {
                foreach (var intersectionObj in currentWaypoint.intersections)
                {
                    if (intersectionObj == null) continue;
                    IntersectionController ctrl = intersectionObj.GetComponent<IntersectionController>();
                    if (ctrl != null)
                    {
                        ctrl.RequestPass(this);
                        if (!ctrl.CanGo(this, transform.position))
                        {
                            mustWait = true;
                            break; // One intersection blocking is enough to stop
                        }
                    }
                }
            }
        }

        if (!mustWait)
        {
            agent.speed = moveSpeed;

            if (!agent.pathPending && agent.remainingDistance < waypointReachDistance)
            {
                GameObject next = currentWaypoint.GetNext();
                if (next != null) SetWaypoint(next);
            }
        }
        else
        {
            agent.speed = 0f;
        }

        if (wheelMeshes == null) return;
        float spinSpeed = mustWait ? 0f : wheelRotationSpeed;
        foreach (var wheel in wheelMeshes)
            if (wheel != null)
                wheel.Rotate(Vector3.right, spinSpeed * Time.deltaTime);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = mustWait ? Color.red : Color.green;
        Gizmos.DrawRay(transform.position + Vector3.up * 0.5f, transform.forward * approachDistance);
    }
}
