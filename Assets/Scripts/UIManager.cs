using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    // References to the Text objects
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI livesText;
    [SerializeField] private TextMeshProUGUI levelText;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            UpdateScore(GameManager.Instance.Score);
            UpdateLives(GameManager.Instance.Lives);
            UpdateLevel(GameManager.Instance.CurrentLevelIndex);
        }
    }

    // Functions to update the screen
    public void UpdateScore(int newScore)
    {
        scoreText.text = "SCORE:\n" + newScore;
    }

    public void UpdateLives(int currentLives)
    {
        livesText.text = "LIVES: " + currentLives;
    }

    public void UpdateLevel(int levelIndex)
    {
        // levelIndex starts from 0, so we add 1 for the user
        levelText.text = "LEVEL " + (levelIndex + 1);
    }
}
