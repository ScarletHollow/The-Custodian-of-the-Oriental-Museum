using System;
using UnityEngine;

public class GameModel : MonoBehaviour
{
    // Singleton: Allows other scripts to access this easily
    public static GameModel Instance { get; private set; }

    [Header("GAME SETTINGS")]
    public float gameDuration = 60.0f; 
    public int targetScore = 40;       

    [Header("DYNAMIC GAME DATA")]
    // Read-only properties so other scripts can't break them
    public int Score { get; private set; } = 0;
    public float CurrentTime { get; private set; }
    
    // Controls how fast the agents move (1.0 = Normal)
    public float DifficultyMultiplier { get; private set; } = 1.0f;
    
    public bool IsGameOver { get; private set; } = false;

    // Events to update UI and Agents
    public event Action<int> OnScoreChanged;
    public event Action<float> OnDifficultyChanged;
    public event Action<float> OnTimeChanged; 
    public event Action<bool> OnGameEnd;      

    private void Awake()
    {
        // Standard Singleton setup
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // Reset everything on start
        CurrentTime = gameDuration;
        Time.timeScale = 1.0f;
        DifficultyMultiplier = 1.0f; 
    }

    private void Update()
    {
        if (IsGameOver) return;

        // Countdown timer
        CurrentTime -= Time.deltaTime;
        OnTimeChanged?.Invoke(CurrentTime); 

        // Check for timeout
        if (CurrentTime <= 0)
        {
            CurrentTime = 0;
            EndGame(false); // Lose
        }
    }

    public void AddScore(int amount)
    {
        if (IsGameOver) return;

        Score += amount;
        OnScoreChanged?.Invoke(Score);
        
        // Check if we need to make the game harder
        UpdateDifficulty();

        // Check for win condition
        if (Score >= targetScore)
        {
            EndGame(true); // Win
        }
    }

    private void UpdateDifficulty()
    {
        // Formula: Increase difficulty by 10% every 5 points
        float newDifficulty = 1.0f + (Score / 5.0f) * 0.1f;
        
        // Only update if the value actually changed
        if (Math.Abs(newDifficulty - DifficultyMultiplier) > 0.01f)
        {
            DifficultyMultiplier = newDifficulty;
            OnDifficultyChanged?.Invoke(DifficultyMultiplier);
        }
    }

    private void EndGame(bool isWin)
    {
        IsGameOver = true;
        Time.timeScale = 0f; // Pause the game
        OnGameEnd?.Invoke(isWin);
    }
}