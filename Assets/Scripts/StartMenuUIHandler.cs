using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuUIHandler : MonoBehaviour
{
    public TMP_InputField nameInput;
    public TMP_Text bestScoreText;

    private void Start()
    {
        UpdateBestScoreUI();
    }

    public void StartGame()
    {
        string playerName = string.IsNullOrEmpty(nameInput.text) ? "Player" : nameInput.text;
        MainManager.Instance.PlayerName = playerName;
        SceneManager.LoadScene(1); // Main scene
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }

    public void UpdateBestScoreUI()
    {
        bestScoreText.text = "Best Score: " +
            MainManager.Instance.HighScorePlayer + " : " +
            MainManager.Instance.HighScore;
    }
}