using UnityEngine;
using UnityEngine.AI;

public class CarSpawner : MonoBehaviour
{
    [Header("Spawning")]
    public GameObject[] carPrefabs;
    public int carsToSpawn = 6;

    [Header("Lanes")]
    public GameObject[] laneRightWaypoints;
    public GameObject[] laneLeftWaypoints;

    void Start() => SpawnCars();

    void SpawnCars()
    {
        if (carPrefabs == null || carPrefabs.Length == 0)
        {
            Debug.LogError("CarSpawner: No car prefabs assigned!");
            return;
        }

        for (int i = 0; i < carsToSpawn; i++)
        {
            bool isRightLane = i % 2 == 0;
            GameObject[] lane = isRightLane ? laneRightWaypoints : laneLeftWaypoints;
            if (lane == null || lane.Length == 0) continue;

            int wpIndex = (i / 2) % lane.Length;
            GameObject startWP = lane[wpIndex];

            Vector3 spawnPos = startWP.transform.position;
            if (NavMesh.SamplePosition(spawnPos, out NavMeshHit hit, 5f, NavMesh.AllAreas))
                spawnPos = hit.position;

            GameObject prefab = carPrefabs[Random.Range(0, carPrefabs.Length)];
            GameObject car = Instantiate(prefab, spawnPos, Quaternion.identity);
            AICarController ai = car.GetComponent<AICarController>();

            if (ai != null)
            {
                ai.startWaypoint = startWP;
                ai.moveSpeed += Random.Range(-2f, 2f);
            }
        }
    }
}
