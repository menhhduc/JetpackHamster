using UnityEngine;

public class ZapperSpawner : MonoBehaviour
{
    public GameObject[] zapperShapeAvail;
    public Transform[] zapperSpawnPosition;

    void Start()
    {
        SpawnZappers();
    }

    void Update()
    {

    }

    private void SpawnZappers()
    {
        for (int i = 0; i < zapperSpawnPosition.Length; i++)
        {
            int randomIndex = Random.Range(0, zapperShapeAvail.Length);
            GameObject selectedZappersShape = zapperShapeAvail[randomIndex];
            Quaternion finalRotation = zapperSpawnPosition[i].rotation * selectedZappersShape.transform.rotation;
            Instantiate(selectedZappersShape, zapperSpawnPosition[i].position, finalRotation);
        }
    }
}
