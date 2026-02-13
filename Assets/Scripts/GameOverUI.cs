using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI scoreText;

    void Start()
    {
        // Check if GameManager exists
        if (GameManager.Instance != null)
        {
            // Set the Score
            scoreText.text = "FINAL SCORE: " + GameManager.Instance.Score;

            // Check if we Won or Lost
            if (GameManager.Instance.PlayerWon)
            {
                titleText.text = "YOU WON!";
                titleText.color = Color.green;
            }
            else
            {
                titleText.text = "GAME OVER";
                titleText.color = Color.red;
            }
        }
    }

    // Button 1: Restart
    public void RestartGame()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetGame();
        }
        SceneManager.LoadScene(1); // Load Level 1
    }

    // Button 2: Main Menu
    public void LoadMainMenu()
    {
        // We don't reset the game here, 
        // because the "Start" button in MainMenu handles the reset logic
        SceneManager.LoadScene(0); // Load Main Menu
    }
}
