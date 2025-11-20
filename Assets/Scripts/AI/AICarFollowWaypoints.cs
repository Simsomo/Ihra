using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class AICarFollowWaypoints : MonoBehaviour
{
    public Transform[] waypoints; // Assign waypoint Transforms in the Inspector
    public float speed = 10f; // Car movement speed
    public float turnSpeed = 5f; // How fast the car turns to face the waypoint
    public float waypointRadius = 2f; // Distance threshold to consider the waypoint reached

    private int currentWaypointIndex = 0;

    void Update()
    {
        if (waypoints.Length == 0) return;

        // Get the target waypoint position
        Vector3 targetPos = waypoints[currentWaypointIndex].position;
        targetPos.y = transform.position.y; // Keep car on its current y-level

        // Direction and rotation towards the waypoint
        Vector3 direction = (targetPos - transform.position).normalized;
        if (direction == Vector3.zero) return;
        Quaternion targetRotation = Quaternion.LookRotation(direction);

        // Smoothly rotate the car towards the target waypoint
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);

        // Move the car forward
        transform.Translate(Vector3.forward * speed * Time.deltaTime);

        // Check if close enough to waypoint to switch to next
        if (Vector3.Distance(transform.position, targetPos) < waypointRadius)
        {
            currentWaypointIndex++;
            if (currentWaypointIndex >= waypoints.Length)
            {
                currentWaypointIndex = 0; // Loop back to start
            }
        }
    }
}


