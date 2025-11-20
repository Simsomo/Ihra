using UnityEngine;

public class CarSpawner : MonoBehaviour
{
    public GameObject carPrefab; // Assign your AI car prefab in Inspector
    public Transform[] spawnPoints; // Assign spawn points transforms
    public float spawnInterval = 5f; // Time between spawns in seconds

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnCar();
            timer = 0f;
        }
    }

    void SpawnCar()
    {
        if (spawnPoints.Length == 0 || carPrefab == null) return;

        // Choose a random spawn point or use index to spawn at different positions
        int index = Random.Range(0, spawnPoints.Length);

        // Instantiate car prefab at spawn point with spawn point rotation
        Instantiate(carPrefab, spawnPoints[index].position, spawnPoints[index].rotation);
    }
}
