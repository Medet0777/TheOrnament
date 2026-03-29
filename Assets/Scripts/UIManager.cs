using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("HUD")]
    [SerializeField] private TextMeshProUGUI attemptsText;
    [SerializeField] private TextMeshProUGUI timerText;

    [Header("Win Panel")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private TextMeshProUGUI winStarsText;
    [SerializeField] private TextMeshProUGUI winAttemptsText;
    [SerializeField] private TextMeshProUGUI winTimeText;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button menuButton;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        if (winPanel != null)
            winPanel.SetActive(false);

        if (restartButton != null)
            restartButton.onClick.AddListener(() => GameManager.Instance.RestartGame());

        if (menuButton != null)
            menuButton.onClick.AddListener(() => GameManager.Instance.GoToMenu());
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.isPlaying)
        {
            if (timerText != null)
                timerText.text = FormatTime(GameManager.Instance.elapsedTime);
        }
    }

    public void UpdateAttempts(int attempts)
    {
        if (attemptsText != null)
            attemptsText.text = "Attempts: " + attempts;
    }

    string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void ShowWinPanel(int stars, int attempts, float time)
    {
        if (winPanel == null) return;

        winPanel.SetActive(true);

        if (winStarsText != null)
        {
            string starDisplay = "";
            for (int i = 0; i < stars; i++) starDisplay += "★";
            for (int i = stars; i < 3; i++) starDisplay += "☆";
            winStarsText.text = starDisplay;
        }

        if (winAttemptsText != null)
            winAttemptsText.text = "Attempts: " + attempts;

        if (winTimeText != null)
            winTimeText.text = "Time: " + FormatTime(time);
    }
}
