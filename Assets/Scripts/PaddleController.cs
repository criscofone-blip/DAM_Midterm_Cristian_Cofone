using UnityEngine;
using UnityEngine.InputSystem;

public class PaddleController : MonoBehaviour
{
    public InputAction moveUp;
    public InputAction moveDown;
    public Rigidbody2D body2D;

    public float moveSpeed = 5;
    public float slowDownMultiplier = 0.9f;

    public float minYLimit = -3;
    public float maxYLimit = 3;

    private void OnEnable()
    {
        moveUp.Enable();
        moveDown.Enable();
    }

    private void OnDisable()
    {
        moveUp.Disable();
        moveDown.Disable();
    }

    private void Update()
    {
        if (moveUp.IsPressed() && transform.position.y < maxYLimit)
        {
            Vector2 velocity = body2D.linearVelocity;
            velocity.y = moveSpeed;
            velocity.x = 0;
            body2D.linearVelocity = velocity;
        }
        else if (moveDown.IsPressed() && transform.position.y > minYLimit)
        {
            Vector2 velocity = body2D.linearVelocity;
            velocity.y = -moveSpeed;
            velocity.x = 0;
            body2D.linearVelocity = velocity;
        }
        else
        {
            Vector2 velocity = body2D.linearVelocity;
            velocity.y = velocity.y * slowDownMultiplier;
            velocity.x = 0;
            body2D.linearVelocity = velocity;
        }

        if (transform.position.y < minYLimit)
        {
            Vector3 position = transform.position;
            position.y = minYLimit;
            transform.position = position;
        }
        else if (transform.position.y > maxYLimit)
        {
            Vector3 position = transform.position;
            position.y = maxYLimit;
            transform.position = position;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ball")
        {
            Ball ball = FindFirstObjectByType<Ball>();

            float hitOffset = ball.transform.position.y - transform.position.y;

            ball.Bounce(hitOffset);
        }
    }
}