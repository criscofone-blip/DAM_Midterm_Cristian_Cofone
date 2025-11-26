using UnityEngine;
using TMPro;

public class ScoreUI : MonoBehaviour
{
    public TextMeshProUGUI leftScoreText;
    public TextMeshProUGUI rightScoreText;

    public void UpdateLeftScore(int score)
    {
        leftScoreText.text = score.ToString();
    }

    public void UpdateRightScore(int score)
    {
        rightScoreText.text = score.ToString();
    }
}
