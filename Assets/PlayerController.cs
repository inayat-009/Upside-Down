using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f; // Player's movement speed
    public float gravityScale = 1f; // Gravity strength

    private Rigidbody2D rb;
    private bool isGravityFlipped = false; // Tracks gravity direction

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = gravityScale; // Initialize gravity
    }

    void Update()
    {
        HandleGravityFlip(); // Handles gravity toggle
    }

    void FixedUpdate()
    {
        // Move the player forward continuously
        rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
    }

    void HandleGravityFlip()
    {
        // Flip gravity when Spacebar is pressed
        if (Input.GetKeyDown(KeyCode.Space))
        {
            isGravityFlipped = !isGravityFlipped; // Toggle gravity direction
            rb.gravityScale = isGravityFlipped ? -gravityScale : gravityScale;
            FlipPlayer();
        }
    }

    void FlipPlayer()
    {
        // Flip the player's sprite vertically
        Vector3 localScale = transform.localScale;
        localScale.y *= -1;
        transform.localScale = localScale;
    }
    void OnCollisionEnter2D(Collision2D collision)
{
    if (collision.gameObject.CompareTag("Obstacle"))
    {
        EndGame();
    }
}

void EndGame()
{
    Time.timeScale = 0; // Stop all movement
    Debug.Log("Game Over! Final Score: " + FindFirstObjectByType<ScoreManager>().scoreText.text);
}

}
