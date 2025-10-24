using UnityEngine;

public class BallController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 10f;
    public float maxSpeed = 15f;
    [Header("Audio")]
    public AudioClip coinClip;
    
    private Rigidbody rb;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        // Make sure Rigidbody is set up correctly
        if (rb != null)
        {
            rb.freezeRotation = false; // Allow rotation for realistic ball physics
        }
    }
    
    void Update()
    {
        // Only allow movement if game is active
        if (GameManager.Instance != null && !GameManager.Instance.IsGameActive())
            return;
        
        HandleMovement();

        // Check if ball fell off the maze
        if (transform.position.y < -5f) // adjust -5f to just below your maze floor
        {
            GameManager.Instance.GameOver();
        }
    }

    
   void HandleMovement()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // invert the axes
        horizontal = -horizontal; // swap left/right
        vertical = -vertical;     // swap forward/back

        // get camera forward/right
        Vector3 forward = Camera.main.transform.forward;
        Vector3 right = Camera.main.transform.right;

        // ignore y axis
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        // combine input with camera axes
        Vector3 movement = forward * vertical + right * horizontal;

        // apply force
        rb.AddForce(movement * moveSpeed);

        // limit max speed
        if (rb.velocity.magnitude > maxSpeed)
            rb.velocity = rb.velocity.normalized * maxSpeed;
    }


    
    void OnTriggerEnter(Collider other)
    {
        // Collect coins
        if (other.CompareTag("Coin"))
        {
            GameManager.Instance.AddScore(1);
            // play coin pickup sound if assigned
            if (coinClip != null)
                AudioSource.PlayClipAtPoint(coinClip, transform.position);
            Destroy(other.gameObject);
        }
        
        // Hit by ghost
        if (other.CompareTag("Ghost"))
        {
            GameManager.Instance.GameOver();
        }
    }
}