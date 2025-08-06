using UnityEngine;

public class RocketBehavior : MonoBehaviour
{
    public Vector2 direction = new Vector2(1, 0);
    public float speed = 2f;
    public float homingDuration = 3f;
    public float homingTimer;
    public Vector2 velocity;

    private Rigidbody2D rb;
    private bool isHoming = true;
    private Transform playerTransform;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        homingTimer = homingDuration;
        //Destroy(gameObject, 1.5f);
        playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    void Update()
    {
        if (playerTransform == null)
        {
            velocity = direction * speed;
            return;
        }

        if (isHoming)
        {
            homingTimer -= Time.deltaTime;

            if (homingTimer < 0)
            {
                isHoming = false;
            }
            Vector2 targetDirection = (Vector2)playerTransform.position - (Vector2)transform.position;
            targetDirection.Normalize();
            direction = targetDirection;
        }

        velocity = direction * speed;
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = velocity;
    }
}
