using UnityEngine;

public class GoalZone : MonoBehaviour
{
    public bool isLeftGoal;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null && collision.gameObject.tag == "Ball")
        {
            Ball ball = FindFirstObjectByType<Ball>();
            ball.ResetBall();

            GameManager gameManager = FindFirstObjectByType<GameManager>();

            if (isLeftGoal)
            {
                gameManager.RightPlayerScored();
            }
            else
            {
                gameManager.LeftPlayerScored();
            }
        }
    }
}

