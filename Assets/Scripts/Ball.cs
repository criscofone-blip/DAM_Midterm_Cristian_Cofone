using UnityEngine;

public class Ball : MonoBehaviour
{
    public float speed = 5;
    public float bounceMultiplier = 2;
    public Rigidbody2D body2D;

    private void Start()
    {
        ResetBall();
    }

    public void ResetBall()
    {
        transform.position = Vector3.zero;

        float directionX = 1;
        if (Random.value > 0.5f)
        {
            directionX = -1;
        }

        float directionY = 1;
        if (Random.value > 0.5f)
        {
            directionY = -1;
        }

        Vector2 startingSpeed = new Vector2(speed * directionX, speed * directionY);
        body2D.linearVelocity = startingSpeed;
    }

    public void Bounce(float hitOffset)
    {
        Vector2 currentVelocity = body2D.linearVelocity;
        float currentSpeed = currentVelocity.magnitude;

        if (currentSpeed == 0)
        {
            currentSpeed = speed;
        }

        Vector2 direction = currentVelocity / currentSpeed;

        direction.y = direction.y + hitOffset * bounceMultiplier;

        if (direction.y > 1)
        {
            direction.y = 1;
        }
        else if (direction.y < -1)
        {
            direction.y = -1;
        }

        if (direction.x == 0 && direction.y == 0)
        {
            direction.x = 1;
            direction.y = 0.1f;
        }

        direction = direction.normalized;
        body2D.linearVelocity = direction * currentSpeed;
    }


}