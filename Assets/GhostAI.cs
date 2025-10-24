using UnityEngine;
using System.Collections.Generic;

public class GhostAI : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;       // Movement speed
    public float activationDistance = 5f; // Distance at which ghost starts chasing
    public bool debugMode = true;      // Enable debug logs

    private Transform ballTransform;    // Reference to the ball
    private Rigidbody rb;             // Reference to the Rigidbody
    private Vector3 moveDirection;
    private bool isActive = false;
    private Vector3 followOffset = Vector3.zero; // Per-ghost offset so multiple ghosts don't stack

    void Start()
    {
        // If a ball target wasn't assigned externally, try to find it
        if (ballTransform == null)
        {
            GameObject ball = GameObject.FindWithTag("Player");
            if (ball != null)
                ballTransform = ball.transform;
            else
                Debug.LogError("Ghost cannot find the ball! Make sure the ball has the 'Player' tag.");
        }

        // Get and configure the Rigidbody
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }

        // Configure Rigidbody for proper ground movement
        rb.constraints = RigidbodyConstraints.FreezeRotation;  // Prevent tipping over
        rb.mass = 1f;
        rb.drag = 2f;                                         // More drag to prevent sliding
        rb.angularDrag = 0.5f;                                // Prevent spinning
        rb.interpolation = RigidbodyInterpolation.Interpolate; // Smoother movement
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous; // Prevent going through floor
        
        // Ensure we have a collider
        Collider col = GetComponent<Collider>();
        if (col == null)
        {
            SphereCollider sphereCol = gameObject.AddComponent<SphereCollider>();
            sphereCol.radius = 0.5f;
            sphereCol.isTrigger = false;  // Must be non-trigger to prevent falling through
        }
        else
        {
            col.isTrigger = false;  // Must be non-trigger to prevent falling through
        }

        // Add another trigger collider for player detection
        SphereCollider triggerCol = gameObject.AddComponent<SphereCollider>();
        triggerCol.radius = 0.6f;  // Slightly larger than the physical collider
        triggerCol.isTrigger = true;
    }

    void FixedUpdate()
    {
        if (GameManager.Instance == null)
        {
            if (debugMode) Debug.LogWarning("GameManager is null");
            return;
        }

        if (!GameManager.Instance.IsGameActive())
        {
            if (debugMode) Debug.Log("Game is not active");
            return;
        }

        if (ballTransform == null)
        {
            if (debugMode) Debug.LogWarning("Ball transform is null");
            return;
        }

        float distToBall = Vector3.Distance(transform.position, ballTransform.position);
        if (!isActive && distToBall <= activationDistance)
        {
            isActive = true;
            if (debugMode) Debug.Log($"Ghost activated! Ball is within {activationDistance} units.");
        }
        else if (isActive && distToBall > activationDistance * 1.2f)
        {
            isActive = false;
            if (debugMode) Debug.Log($"Ghost deactivated. Ball is too far.");
        }

        if (debugMode)
        {
            Debug.DrawLine(transform.position, ballTransform.position, isActive ? Color.green : Color.yellow);
            Debug.DrawRay(transform.position, Vector3.down * 0.5f, Color.cyan);
            Debug.Log($"Distance to ball: {distToBall}, Active: {isActive}");
        }

        if (isActive)
        {
            UpdateMovementDirection();
            MoveGhost();
        }
        else
        {
            // Stay idle (stop movement)
            rb.velocity = Vector3.zero;
        }
    }

    void MoveGhost()
    {
        if (rb == null) return;

        // Get the current ground position
        RaycastHit hit;
        bool isGrounded = Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, out hit, 0.5f);
        
        // Calculate desired velocity
        Vector3 targetVelocity = moveDirection * moveSpeed;
        
        if (isGrounded)
        {
            // When on ground, maintain height and add some downward force to stay grounded
            targetVelocity.y = -2f;
        }
        else
        {
            // When in air, maintain current vertical velocity for gravity
            targetVelocity.y = rb.velocity.y;
        }

        // Apply the movement
        rb.velocity = targetVelocity;

        // Look at movement direction
        if (moveDirection != Vector3.zero)
        {
            Vector3 lookDir = moveDirection;
            lookDir.y = 0;
            transform.rotation = Quaternion.LookRotation(lookDir);
        }

        if (debugMode)
        {
            Debug.Log($"Grounded: {isGrounded}, Velocity: {rb.velocity}");
            Debug.DrawRay(transform.position, Vector3.down * 0.5f, isGrounded ? Color.green : Color.red);
        }
    }

    void UpdateMovementDirection()
    {
        if (ballTransform == null)
        {
            Debug.LogWarning("Ball transform is null!");
            return;
        }

        // Calculate direction to ball (apply per-ghost offset so ghosts can spread out)
        Vector3 targetPos = ballTransform.position + followOffset;
        Vector3 directionToBall = targetPos - transform.position;
        directionToBall.y = 0; // Keep movement on the ground plane
        moveDirection = directionToBall.normalized;

        if (debugMode)
        {
            Debug.DrawLine(transform.position, ballTransform.position, Color.red);
            Debug.DrawRay(transform.position, moveDirection * activationDistance, Color.magenta);
            Debug.Log($"Direction: {moveDirection}");
        }
    }

    // Called by a manager or externally to set the ball target
    public void SetBallTarget(Transform t)
    {
        ballTransform = t;
    }

    // Set a per-ghost offset so multiple ghosts don't stack on the same point
    public void SetFollowOffset(Vector3 offset)
    {
        followOffset = offset;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.GameOver();
        }
    }
}
