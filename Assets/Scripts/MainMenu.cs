using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        // Check if an old GameManager is surviving from a previous run
        if (GameManager.Instance != null)
        {
            // Force it to reset its memory (Score 0, Level 0, Lives 3)
            GameManager.Instance.ResetGame();
        }
        // Load the first level (Index 1 in Build Settings)
        SceneManager.LoadScene(1);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Game...");
        Application.Quit();
    }
}
