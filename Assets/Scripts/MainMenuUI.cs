using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private Button playButton;

    void Start()
    {
        if (playButton != null)
            playButton.onClick.AddListener(() => GameManager.Instance.LoadGame());
    }
}
