using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public int Score;
    public TMP_Text scoreText;
    public TMP_Text highScoreText;

    void Start()
    {
        UpdateScoreUI();
        UpdateHighScoreUI();
    }

    public void AddScore(int value)
    {
        Score += value;
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + Score;
    }

    void UpdateHighScoreUI()
    {
        if (highScoreText != null)
            highScoreText.text = "Best Score: " +
                MainManager.Instance.HighScorePlayer + " : " +
                MainManager.Instance.HighScore;
    }

    public void CheckHighScore()
    {
        if (Score > MainManager.Instance.HighScore)
        {
            MainManager.Instance.HighScore = Score;
            MainManager.Instance.HighScorePlayer = MainManager.Instance.PlayerName;
            MainManager.Instance.SaveGame();
            UpdateHighScoreUI();
        }
    }
}