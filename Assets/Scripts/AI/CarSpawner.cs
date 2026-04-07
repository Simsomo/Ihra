using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

public class CarSpawner : MonoBehaviour
{
    [Header("Spawnovanie ·ut")]
    public GameObject[] carPrefabs;
    public int carsToSpawn = 6;

    [Header("Parent objekty pruhov")]
    public Transform laneRightParent;
    public Transform laneLeftParent;

    private List<GameObject> laneRightWaypoints = new List<GameObject>();
    private List<GameObject> laneLeftWaypoints = new List<GameObject>();

    void Start()
    {
        // NaËÌtame waypointy z parent objektov
        LoadWaypointsFromParents();

        // Spawneme aut·
        SpawnCars();
    }

    void LoadWaypointsFromParents()
    {
        // VyËistÌme starÈ zoznamy waypointov
        laneRightWaypoints.Clear();
        laneLeftWaypoints.Clear();

        // Zoberieme vöetky child objekty z pravÈho pruhu
        if (laneRightParent != null)
        {
            foreach (Transform child in laneRightParent)
                laneRightWaypoints.Add(child.gameObject);
        }

        // Zoberieme vöetky child objekty z æavÈho pruhu
        if (laneLeftParent != null)
        {
            foreach (Transform child in laneLeftParent)
                laneLeftWaypoints.Add(child.gameObject);
        }
    }

    void SpawnCars()
    {
        // Kontrola, Ëi s˙ nastavenÈ prefaby ·ut
        if (carPrefabs == null || carPrefabs.Length == 0)
        {
            Debug.LogError("CarSpawner: No car prefabs assigned!");
            return;
        }

        // Spawnujeme poûadovan˝ poËet ·ut
        for (int i = 0; i < carsToSpawn; i++)
        {
            // P·rne indexy pÙjdu do pravÈho pruhu, nep·rne do æavÈho
            bool isRightLane = i % 2 == 0;

            // Vyberieme zoznam waypointov podæa pruhu
            List<GameObject> lane = isRightLane ? laneRightWaypoints : laneLeftWaypoints;

            // Ak pruh nem· waypointy, preskoËÌme spawn
            if (lane == null || lane.Count == 0)
                continue;

            // Vyberieme waypoint podæa indexu, aby sa aut· rozloûili po trase
            int wpIndex = (i / 2) % lane.Count;
            GameObject startWP = lane[wpIndex];

            // Ak waypoint neexistuje, preskoËÌme spawn
            if (startWP == null)
                continue;

            // Z·kladn· spawn pozÌcia je pozÌcia waypointu
            Vector3 spawnPos = startWP.transform.position;

            // Skontrolujeme, Ëi je pri waypointe NavMesh
            // Ak nie, auto nespawneme, aby nebolo mimo cesty
            if (!NavMesh.SamplePosition(spawnPos, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            {
                Debug.LogWarning("CarSpawner: No NavMesh near waypoint " + startWP.name + ". Skipping car " + i);
                continue;
            }

            // Pouûijeme najbliûöiu platn˙ pozÌciu na NavMeshi
            spawnPos = hit.position;

            // NastavÌme poËiatoËn˙ rot·ciu auta
            // Auto sa otoËÌ smerom k Ôalöiemu waypointu, aby nest·lo zle otoËenÈ
            IntersectionWaypoint wpScript = startWP.GetComponent<IntersectionWaypoint>();
            Quaternion spawnRot = Quaternion.identity;

            if (wpScript != null)
            {
                GameObject next = wpScript.GetNext();

                if (next != null)
                {
                    Vector3 dir = (next.transform.position - spawnPos).normalized;

                    // Ak smer nie je nulov˝, nastavÌme rot·ciu podæa smeru jazdy
                    if (dir != Vector3.zero)
                        spawnRot = Quaternion.LookRotation(dir);
                }
            }

            // N·hodne vyberieme prefab auta zo zoznamu
            GameObject prefab = carPrefabs[Random.Range(0, carPrefabs.Length)];

            // VytvorÌme auto v scÈne
            GameObject car = Instantiate(prefab, spawnPos, spawnRot);

            // Sk˙sime n·jsù AICarController na vytvorenom aute
            AICarController ai = car.GetComponent<AICarController>();

            if (ai != null)
            {
                // NastavÌme ötartovacÌ waypoint pre AI auto
                ai.startWaypoint = startWP;

                // Jemne upravÌme r˝chlosù auta, aby vöetky neöli ˙plne rovnako r˝chlo
                ai.moveSpeed += Random.Range(-2f, 2f);
            }
            else
            {
                // Upozornenie, ak prefab nem· AI controller
                Debug.LogWarning("CarSpawner: Prefab " + prefab.name + " has no AICarController!");
            }
        }
    }
}