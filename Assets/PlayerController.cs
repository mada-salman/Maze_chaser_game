using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 movement;

    // Called once at start
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Get input from keyboard
    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal"); // Left/Right or A/D
        movement.y = Input.GetAxisRaw("Vertical");   // Up/Down or W/S
    }

    // Apply movement using physics
    void FixedUpdate()
    {
        rb.linearVelocity = movement.normalized * moveSpeed;
    }
}