using UnityEngine;

// Attach this to an empty GameObject (e.g., GameManager) to wire up all ghosts
public class GhostManager : MonoBehaviour
{
    public Transform ballTransform; // optional: assign in inspector, otherwise will find by tag "Player"
    public float offsetRadius = 1.5f; // how far ghosts spread around the ball
    public float baseSpeed = 5f;      // base speed applied to ghosts

    void Awake()
    {
        if (ballTransform == null)
        {
            GameObject ball = GameObject.FindWithTag("Player");
            if (ball != null) ballTransform = ball.transform;
            else Debug.LogWarning("GhostManager: Player-tagged ball not found. Assign ballTransform in inspector.");
        }

        // Find all ghosts (by component)
        GhostAI[] ghosts = FindObjectsOfType<GhostAI>();
        if (ghosts == null || ghosts.Length == 0)
        {
            Debug.Log("GhostManager: No GhostAI instances found in scene.");
            return;
        }

        for (int i = 0; i < ghosts.Length; i++)
        {
            GhostAI g = ghosts[i];
            if (ballTransform != null)
                g.SetBallTarget(ballTransform);

            // give them a unique circular offset so they don't stack
            float angle = (360f / ghosts.Length) * i;
            float rad = angle * Mathf.Deg2Rad;
            Vector3 offset = new Vector3(Mathf.Cos(rad), 0f, Mathf.Sin(rad)) * offsetRadius;
            g.SetFollowOffset(offset);

            // slightly vary speed for flavor
            g.moveSpeed = baseSpeed + i * 0.5f;
        }

        Debug.Log($"GhostManager: Assigned {ghosts.Length} ghosts to follow the ball.");
    }
}
