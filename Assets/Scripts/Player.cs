using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    Gun[] guns;

    public float jetpackForce;
    public float forwardMovementSpeed = 3.0f;
    public GameManager gm;

    private Rigidbody2D rb;

    bool moveUp;
    bool shoot;
    public void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        guns = transform.GetComponentsInChildren<Gun>();
    }
    private void Update()
    {
        moveUp = Input.GetKey(KeyCode.Space) || Input.GetMouseButton(0);
        shoot = Input.GetKey(KeyCode.Space) || Input.GetMouseButton(0);
        if (shoot)
        {
            foreach (Gun gun in guns)
            {
                gun.Shoot();
            }
        }
    }

    public void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(forwardMovementSpeed, rb.linearVelocity.y);
        if (moveUp)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jetpackForce);
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Coins"))
        {
            Destroy(other.gameObject);
            gm.AddCoins(1);
        }

        if (other.gameObject.CompareTag("Zapper"))
        {
            Debug.Log("Game Over");
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
