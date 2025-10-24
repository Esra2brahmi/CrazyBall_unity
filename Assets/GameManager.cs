using UnityEngine;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    
    [Header("Game Settings")]
    public int currentLevel = 1;
    public int score = 0;
    public int coinsToWin = 10;
    public float levelTimer = 30f;
    
    [Header("UI References")]
    public TMP_Text levelText;
    public TMP_Text scoreText;
    public TMP_Text timerText;
    public TMP_Text gameOverText;
    public TMP_Text winText;

    [Header("Maze")]
    public GameObject stageGroundPlace; // drag your Stage_GroundPlace here


    
    [Header("Game Objects")]
    public GameObject ball;
    // Single legacy ghost reference (kept for inspector compatibility)
    public GameObject ghost;
    // New: allow multiple ghosts in the scene
    public GameObject[] ghosts;
    public GameObject coinPrefab;
    public Transform[] coinSpawnPoints; // Set spawn positions in Inspector

    [Header("Audio")]
    public AudioClip level1Clip;
    public AudioClip level2Clip;
    public AudioClip gameOverClip;
    public AudioClip winClip;

    private AudioSource audioSource;
    
    [Header("Spawn Settings")]
    public float coinSpawnInterval = 5f;
    public int maxCoinsOnScreen = 3;
    
    private float currentTimer;
    private bool gameActive = false;
    private Coroutine coinSpawnCoroutine;
    
    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        // If no ghosts assigned in inspector, try to find objects tagged "Ghost" so we can manage them automatically
        if ((ghosts == null || ghosts.Length == 0))
        {
            GameObject[] found = GameObject.FindGameObjectsWithTag("Ghost");
            if (found != null && found.Length > 0)
            {
                ghosts = found;
            }
            else if (ghost != null && (ghosts == null || ghosts.Length == 0))
            {
                // fallback to legacy single ghost
                ghosts = new GameObject[] { ghost };
            }
        }

        // AudioSource for playing game sounds
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }
    
    void Start()
    {
        InitializeGame();
    }
    
    void Update()
    {
        if (gameActive)
        {
            UpdateTimer();
        }
    }
    
    void InitializeGame()
    {
        score = 0;
        currentLevel = 1;
        currentTimer = levelTimer;
        
        // Hide all UI texts initially
        gameOverText.gameObject.SetActive(false);
        winText.gameObject.SetActive(false);
        
        // Deactivate ghost in level 1
        // Deactivate any ghosts in level 1. Support either the new `ghosts` array or the legacy `ghost` field.
        if (ghosts != null && ghosts.Length > 0)
        {
            foreach (GameObject g in ghosts)
                if (g != null) g.SetActive(false);
        }
        else if (ghost != null)
        {
            ghost.SetActive(false);
        }
        
        StartLevel(1);
    }
    
    public void StartLevel(int level)
    {
        currentLevel = level;
        score = 0;
        currentTimer = levelTimer;
        gameActive = true;
        
        UpdateScoreUI();
        
        // Show level text
        StartCoroutine(ShowLevelText(level));
        
        // Start spawning coins
        if (coinSpawnCoroutine != null)
            StopCoroutine(coinSpawnCoroutine);
        coinSpawnCoroutine = StartCoroutine(SpawnCoins());
        
        // Activate ghost in level 2
        if (level == 2)
        {
            if (ghosts != null && ghosts.Length > 0)
            {
                foreach (GameObject g in ghosts)
                    if (g != null) g.SetActive(true);
            }
            else if (ghost != null)
            {
                ghost.SetActive(true);
            }
        }
    }
    
    IEnumerator ShowLevelText(int level)
    {
        levelText.text = "Level " + level;
        levelText.gameObject.SetActive(true);
        // play level start sound if available
        if (audioSource != null)
        {
            if (level == 1 && level1Clip != null) audioSource.PlayOneShot(level1Clip);
            else if (level == 2 && level2Clip != null) audioSource.PlayOneShot(level2Clip);
        }

        yield return new WaitForSeconds(2f);
        levelText.gameObject.SetActive(false);
    }
    
        IEnumerator SpawnCoins()
    {
        while (gameActive)
        {
            int currentCoins = GameObject.FindGameObjectsWithTag("Coin").Length;

            if (currentCoins < maxCoinsOnScreen && coinSpawnPoints.Length > 0)
            {
                // pick a random dot
                Transform spawnPoint = coinSpawnPoints[Random.Range(0, coinSpawnPoints.Length)];

                // spawn coin at that dot
                Instantiate(coinPrefab, spawnPoint.position, Quaternion.Euler(90f, 0f, 0f)); // vertical coin
            }

            yield return new WaitForSeconds(coinSpawnInterval);
        }
    }


    
    public void AddScore(int points)
    {
        score += points;
        UpdateScoreUI();
        
        // Check if level is complete
        if (score >= coinsToWin)
        {
            if (currentLevel == 1)
            {
                // Move to level 2
                StartLevel(2);
            }
            else if (currentLevel == 2)
            {
                // Win the game
                WinGame();
            }
        }
    }
    
    void UpdateTimer()
    {
        currentTimer -= Time.deltaTime;
        timerText.text = "Time: " + Mathf.CeilToInt(currentTimer).ToString();
        
        if (currentTimer <= 0)
        {
            GameOver();
        }
    }
    
    void UpdateScoreUI()
    {
        scoreText.text = "Score: " + score + "/" + coinsToWin;
    }
    
    public void GameOver()
    {
        gameActive = false;
        gameOverText.text = "GAME OVER";
        gameOverText.gameObject.SetActive(true);
        if (audioSource != null && gameOverClip != null)
            audioSource.PlayOneShot(gameOverClip);
        
        if (coinSpawnCoroutine != null)
            StopCoroutine(coinSpawnCoroutine);
        
        // Stop ball movement
        if (ball != null)
        {
            Rigidbody rb = ball.GetComponent<Rigidbody>();
            if (rb != null)
                rb.velocity = Vector3.zero;
        }
    }
    
    void WinGame()
    {
        gameActive = false;
        winText.text = "YOU WIN!";
        winText.gameObject.SetActive(true);
        if (audioSource != null && winClip != null)
            audioSource.PlayOneShot(winClip);
        
        if (coinSpawnCoroutine != null)
            StopCoroutine(coinSpawnCoroutine);
        
        // Stop ball movement
        if (ball != null)
        {
            Rigidbody rb = ball.GetComponent<Rigidbody>();
            if (rb != null)
                rb.velocity = Vector3.zero;
        }
    }
    
    public bool IsGameActive()
    {
        return gameActive;
    }
}