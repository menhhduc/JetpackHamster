using System.Diagnostics.Contracts;
using UnityEngine;

public class RocketSpawner : MonoBehaviour
{
    public Transform spawnPoint1;
    public Transform spawnPoint2;
    public Transform spawnPoint3;
    public Transform spawnPoint4;
    public Transform spawnPoint5;
    public GameObject rocketPrefab;
    public float spawnInterval = 6f;

    private void Start()
    {
        InvokeRepeating(nameof(SpawnRocket), spawnInterval, spawnInterval);
    }

    private void SpawnRocket()
    {
        Transform[] spawnPoints = { spawnPoint1, spawnPoint2, spawnPoint3, spawnPoint4, spawnPoint5 };
        int randomIndex = Random.Range(0, spawnPoints.Length);
        Transform spawnPoint = spawnPoints[randomIndex];
        Instantiate(rocketPrefab, spawnPoint.position, spawnPoint.rotation);
    }
}
