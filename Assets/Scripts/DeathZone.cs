using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DeathZone : MonoBehaviour
{
    public GameObject gameOverPanel; 

    private bool isGameOver = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            Destroy(other.gameObject);

            ScoreManager manager = FindObjectOfType<ScoreManager>();
            if (manager != null)
                manager.CheckHighScore();

            ShowGameOver();
        }
    }

    void ShowGameOver()
    {
        isGameOver = true;
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    void Update()
    {
        if (isGameOver && Input.GetKeyDown(KeyCode.Space))
        {
            SceneManager.LoadScene(0); 
        }
    }
}