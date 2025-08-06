using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Bullets"))
        {
            Destroy(gameObject);
        }
    }
}
