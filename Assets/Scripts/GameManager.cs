using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;

public class GameManager : MonoBehaviour
{
    // THE SINGLETON PATTERN
    // 'static' means this variable belongs to the class, not a specific object.
    // We can access it from anywhere using GameManager.Instance
    public static GameManager Instance { get; private set; }

    private int score = 0;
    private int lives;
    private int currentLevelIndex = 0; //Starts at 0 (Level 1)
    public int Score => score; 
    public int Lives => lives;
    public int CurrentLevelIndex => currentLevelIndex;

    private int blocksRemaining = 0;

    private bool isLevelLoading = false;

    private bool playerWon = false;

    public bool PlayerWon => playerWon;

    [SerializeField] private GameObject ballPrefab;

    // List of levels
    [Header("Level Settings")]
    [SerializeField] private List<LevelData> levels;

    public List<LevelData> Levels => levels;
    
    [Header("Game Settings")]
    [SerializeField] private int startingLives = 3;
    
    [Header("Power Ups")]
    [Range(0f, 1f)] [SerializeField] private float globalDropChance = 0.2f; // 20% General Chance
    [SerializeField] private List<PowerUpDrop> powerUpDrops;
    [SerializeField] private bool isPowerUpFalling = false;

    public bool IsPowerUpFalling 
    { 
        get { return isPowerUpFalling; } 
        set { isPowerUpFalling = value; } 
    }

    [Header("Visuals")]
    [SerializeField] private SpriteRenderer backgroundRenderer; // The Object in the scene
    [SerializeField] private List<Sprite> backgroundSprites;

    private bool isPaused = false;

    private void Awake()
    {
        // Ensure there is only ever one GameManager
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Keep this object when loading new levels
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        isLevelLoading = false;

        lives = startingLives; // Initialize lives
        // Ensure Score is 0 if we just started the app or restarted
        // Only do this if we are on the first level to avoid resetting score between Level 1 and 2
        if (currentLevelIndex == 0)
        {
           score = 0; 
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateLevel(currentLevelIndex);
            UIManager.Instance.UpdateScore(score);
            UIManager.Instance.UpdateLives(lives);
        }
        SetLevelBackground();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P) || Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            Time.timeScale = 0f; // The time stops
        }
        else
        {
            Time.timeScale = 1f; // The time restarts
        }
    }

    // Subscribe to the event when the object wakes up
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // Unsubscribe when destroyed
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // This runs automatically every time a scene finishes loading
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Unlock the level loading logic so we can win again
        isLevelLoading = false; 

        // Reset the block count to be safe
        blocksRemaining = 0;

        // Find the new Background object by its tag
        GameObject bgObject = GameObject.FindGameObjectWithTag("Background");
        
        if (bgObject != null)
        {
            backgroundRenderer = bgObject.GetComponent<SpriteRenderer>();
            SetLevelBackground();
        }
    }

    private void SetLevelBackground()
    {
        // Safety Check
        if (backgroundRenderer == null || backgroundSprites.Count == 0) return;

        // Use the internal Level Index (0, 1, 2, 3...)
        int levelIndex = currentLevelIndex;

        // This ensures that if we have 7 backgrounds but reach Level 8,
        // it loops back to the first background safely.
        int bgIndex = levelIndex % backgroundSprites.Count;

        // Apply the Sprite
        backgroundRenderer.sprite = backgroundSprites[bgIndex];
    }

    public void LoseLife()
    {
        lives--;
        ClearActivePowerUps();

        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateLives(lives);
        }

        if (lives > 0)
        {
            RespawnBall();
        }
        else
        {
            GameOver();
        }
    }

    private void RespawnBall()
    {
        Paddle paddle = FindObjectOfType<Paddle>();
        
        if (paddle != null)
        {
            paddle.ResetForNewLife();

            // Check for any existing "Ghost" balls
            Ball existingBall = FindObjectOfType<Ball>();

            if (existingBall != null)
            {
                // Force destroy it.
                // We assume if we are respawning, the old ball is "dead" or invalid.
                Destroy(existingBall.gameObject);
            }

            // Always Instantiate a fresh ball
            if (ballPrefab != null)
            {
                Instantiate(ballPrefab, paddle.transform.position, Quaternion.identity);
            }
            else
            {
                Debug.LogError("GM: Ball Prefab is missing!");
            }
        }
    }

    private void GameOver()
    {
        playerWon = false;
        SceneManager.LoadScene(2);
    }

    // Generator calls this to know which level build
    public LevelData GetCurrentLevel()
    {
        if (currentLevelIndex < levels.Count)
        {
            return levels[currentLevelIndex];
        }
        return null; // No more levels
    }

    public void AddScore(int amount)
    {
        score += amount;
        
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateScore(score);
        }
    }

    // Called when a block is created
    public void RegisterBlock()
    {
        blocksRemaining++;
    }

    // Called when a block is destroyed
    public void BlockDestroyed()
    {
        blocksRemaining--;

        if (blocksRemaining <= 0)
        {
            LevelComplete();
        }
    }

    public void LevelComplete()
    {
        // If we are already loading, stop here.
        if (isLevelLoading) return;

        isLevelLoading = true;

        currentLevelIndex++; // Increase index (0 -> 1)

        if (currentLevelIndex >= levels.Count)
        {
            playerWon = true;
            SceneManager.LoadScene(2);
        }
        else
        {
            SceneManager.LoadScene(1);
        }
    }

    // Call this to reset the entire game state
    public void ResetGame()
    {
        score = 0;
        lives = startingLives;
        
        // Reset the level index back to the beginning!
        currentLevelIndex = 0; 
        // Forget the blocks from the previous run
        blocksRemaining = 0;
        playerWon = false;
        
        // Safety check for UI
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateScore(score);
            UIManager.Instance.UpdateLives(lives);
            UIManager.Instance.UpdateLevel(currentLevelIndex);
        }
    }

    public void TrySpawnPowerUp(Vector2 position)
    {
        // Only one falls at a time
        if (isPowerUpFalling) return;

        // Multi-Ball Check
        if (FindObjectsOfType<Ball>().Length > 1) return;

        // Global Drop Chance
        // If random number is greater than 20% (0.2), we stop.
        if (Random.value > globalDropChance) return; 
        
        Paddle paddle = FindObjectOfType<Paddle>();
        PowerUpType currentType = PowerUpType.None;
        
        if (paddle != null) currentType = paddle.CurrentPowerUp;

        // Filter the list: Create a "Valid Candidates" list
        // We ignore any power-up that the player already has.
        List<PowerUpDrop> validCandidates = new List<PowerUpDrop>();

        foreach (PowerUpDrop drop in powerUpDrops)
        {
            PowerUp pScript = drop.Prefab.GetComponent<PowerUp>();
            
            // If we don't have this power-up active, it's a valid candidate
            if (pScript != null && pScript.Type != currentType)
            {
                validCandidates.Add(drop);
            }
        }

        // If list is empty, return
        if (validCandidates.Count == 0) return;


        // Calculate Total Weight
        int totalWeight = 0;
        foreach (PowerUpDrop drop in validCandidates)
        {
            totalWeight += drop.Weight;
        }


        // Spin the Wheel
        int randomTicket = Random.Range(0, totalWeight);


        // Find the Winner
        GameObject prefabToSpawn = null;

        foreach (PowerUpDrop drop in validCandidates)
        {
            // Subtract this item's weight from the random ticket
            randomTicket -= drop.Weight;

            // If the ticket goes below zero, this is the winner
            if (randomTicket < 0)
            {
                prefabToSpawn = drop.Prefab;
                break;
            }
        }

        // Spawn
        if (prefabToSpawn != null)
        {
            Instantiate(prefabToSpawn, position, Quaternion.identity);
            isPowerUpFalling = true;
        }
    }

    private void ClearActivePowerUps()
    {
        // Find every script in the scene that inherits from 'PowerUp'
        PowerUp[] activePowerUps = FindObjectsOfType<PowerUp>();

        // Loop through and destroy them
        foreach (PowerUp item in activePowerUps)
        {
            Destroy(item.gameObject);
        }
    }

    public void OnBallMissed(GameObject ball)
    {
        // Destroy the specific ball that fell
        Destroy(ball);

        // we check if there is more than 1 ball currently.
        int ballsRemaining = FindObjectsOfType<Ball>().Length;

        if (ballsRemaining <= 1)
        {
            // This was the last ball
            LoseLife();
        }
    }

    public void AddLife()
    {
        lives++;
        
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateLives(lives);
        }
    }
}
