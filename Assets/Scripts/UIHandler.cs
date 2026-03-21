using TMPro;
using UnityEngine;

public class UIHandler : MonoBehaviour
{
    public TextMeshProUGUI bestScoreText;

    void Start()
    {
        if (MainManager.Instance != null)
            bestScoreText.text = "Best Score : " +
                MainManager.Instance.HighScorePlayer + " : " +
                MainManager.Instance.HighScore;
    }
}