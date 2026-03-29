using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int attempts = 0;
    public float elapsedTime = 0f;
    public bool isPlaying = false;
    public int currentLevel = 1;

    // Grid config per level
    public int GetRows()
    {
        switch (currentLevel)
        {
            case 1: return 4;
            case 2: return 4;
            case 3: return 5;
            default: return 4;
        }
    }

    public int GetColumns()
    {
        switch (currentLevel)
        {
            case 1: return 4;
            case 2: return 5;
            case 3: return 6;
            default: return 4;
        }
    }

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        if (isPlaying)
        {
            elapsedTime += Time.deltaTime;
        }
    }

    public void StartGame()
    {
        attempts = 0;
        elapsedTime = 0f;
        isPlaying = true;
    }

    public void IncrementAttempts()
    {
        attempts++;

        if (UIManager.Instance != null)
            UIManager.Instance.UpdateAttempts(attempts);
    }

    public void GameWon()
    {
        isPlaying = false;

        int stars = CalculateStars();

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayWin();

        if (UIManager.Instance != null)
            UIManager.Instance.ShowWinPanel(stars, attempts, elapsedTime);

        Debug.Log($"YOU WIN! Level: {currentLevel}, Stars: {stars}, Attempts: {attempts}, Time: {elapsedTime:F1}s");
    }

    int CalculateStars()
    {
        int totalCards = GetRows() * GetColumns();

        switch (totalCards)
        {
            case 16: // 4x4 Level 1
                if (attempts <= 10) return 3;
                if (attempts <= 15) return 2;
                return 1;
            case 20: // 4x5 Level 2
                if (attempts <= 14) return 3;
                if (attempts <= 20) return 2;
                return 1;
            case 30: // 6x5 Level 3
                if (attempts <= 20) return 3;
                if (attempts <= 30) return 2;
                return 1;
            default:
                return 1;
        }
    }

    public void LoadLevel(int level)
    {
        currentLevel = level;
        SceneManager.LoadScene("Game");
    }

    public void RestartGame()
    {
        SceneManager.LoadScene("Game");
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void LoadGame()
    {
        currentLevel = 1;
        SceneManager.LoadScene("Game");
    }
}
