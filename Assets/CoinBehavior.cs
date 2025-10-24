using UnityEngine;

public class CoinBehavior : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float rotationSpeed = 100f;
    public Vector3 rotationAxis = Vector3.up;

    [Header("Hover Settings")]
    public float hoverHeight = 0.2f;   // how high it moves up/down
    public float hoverSpeed = 2f;      // how fast it hovers

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // rotation
        transform.Rotate(rotationAxis * rotationSpeed * Time.deltaTime);

        // hovering
        float newY = startPos.y + Mathf.Sin(Time.time * hoverSpeed) * hoverHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
}
