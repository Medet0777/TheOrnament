using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioClip flipSound;
    [SerializeField] private AudioClip matchSound;
    [SerializeField] private AudioClip mismatchSound;
    [SerializeField] private AudioClip winSound;

    private AudioSource audioSource;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    public void PlayFlip()
    {
        if (flipSound != null) audioSource.PlayOneShot(flipSound);
    }

    public void PlayMatch()
    {
        if (matchSound != null) audioSource.PlayOneShot(matchSound);
    }

    public void PlayMismatch()
    {
        if (mismatchSound != null) audioSource.PlayOneShot(mismatchSound);
    }

    public void PlayWin()
    {
        if (winSound != null) audioSource.PlayOneShot(winSound);
    }
}
