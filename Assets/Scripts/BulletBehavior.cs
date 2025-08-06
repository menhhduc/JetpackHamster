using UnityEngine;

public class BulletBehavior : MonoBehaviour
{
    public Vector2 direction = new Vector2(1, 0);
    public float speed = 2f;
    public Vector2 velocity;

    private Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, 0.75f);
    }
    void Update()
    {
        velocity = direction * speed;
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = velocity;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Enemies"))
        {
            Debug.Log("Enemy Hit");
            Destroy(gameObject);
        }
    }
}
