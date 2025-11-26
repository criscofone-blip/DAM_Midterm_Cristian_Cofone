using UnityEngine;

public class GameManager : MonoBehaviour
{
    public ScoreUI scoreUI;

    int leftScore = 0;
    int rightScore = 0;

    public void LeftPlayerScored()
    {
        leftScore++;
        scoreUI.UpdateLeftScore(leftScore);
    }

    public void RightPlayerScored()
    {
        rightScore++;
        scoreUI.UpdateRightScore(rightScore);
    }
}

