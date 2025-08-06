using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    public GameObject[] coinShapeAvail;
    public Transform[] coinSpawnPosition;

    void Start()
    {
        SpawnCoins();
    }

    void Update()
    {

    }

    private void SpawnCoins()
    {
        for (int i = 0; i < coinSpawnPosition.Length; i++)
        {
            int randomIndex = Random.Range(0, coinShapeAvail.Length);
            GameObject selectedZapperShape = coinShapeAvail[randomIndex];

            Instantiate(selectedZapperShape, coinSpawnPosition[i].position, Quaternion.identity);
        }
    }
}
