using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelSelectUI : MonoBehaviour
{
    [SerializeField] private Button level1Button;
    [SerializeField] private Button level2Button;
    [SerializeField] private Button level3Button;

    void Start()
    {
        if (level1Button != null)
            level1Button.onClick.AddListener(() => GameManager.Instance.LoadLevel(1));

        if (level2Button != null)
            level2Button.onClick.AddListener(() => GameManager.Instance.LoadLevel(2));

        if (level3Button != null)
            level3Button.onClick.AddListener(() => GameManager.Instance.LoadLevel(3));
    }
}
