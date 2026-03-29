using System.Collections;
using UnityEngine;

public class Card : MonoBehaviour
{
    public int cardID;
    public Sprite frontSprite;
    public Sprite backSprite;
    public bool isFlipped = false;
    public bool isMatched = false;

    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    /// <summary>
    /// Called by BoardManager during grid setup.
    /// </summary>
    public void SetCard(int id, Sprite front, Sprite back)
    {
        cardID = id;
        frontSprite = front;
        backSprite = back;
        spriteRenderer.sprite = backSprite;
    }

    // Click handling moved to BoardManager (works with New Input System)

    /// <summary>
    /// Flip card to show the front sprite with a scale animation.
    /// </summary>
    public IEnumerator Flip()
    {
        // Scale X from 1 to 0
        float duration = 0.15f;
        float elapsed = 0f;
        Vector3 scale = transform.localScale;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            scale.x = Mathf.Lerp(1f, 0f, t);
            transform.localScale = scale;
            yield return null;
        }

        // Swap to front sprite
        spriteRenderer.sprite = frontSprite;

        // Scale X from 0 to 1
        elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            scale.x = Mathf.Lerp(0f, 1f, t);
            transform.localScale = scale;
            yield return null;
        }

        scale.x = 1f;
        transform.localScale = scale;
        isFlipped = true;
    }

    /// <summary>
    /// Flip card back to show the back sprite.
    /// </summary>
    public IEnumerator FlipBack()
    {
        float duration = 0.15f;
        float elapsed = 0f;
        Vector3 scale = transform.localScale;

        // Scale X from 1 to 0
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            scale.x = Mathf.Lerp(1f, 0f, t);
            transform.localScale = scale;
            yield return null;
        }

        // Swap to back sprite
        spriteRenderer.sprite = backSprite;

        // Scale X from 0 to 1
        elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            scale.x = Mathf.Lerp(0f, 1f, t);
            transform.localScale = scale;
            yield return null;
        }

        scale.x = 1f;
        transform.localScale = scale;
        isFlipped = false;
    }

    /// <summary>
    /// Scale punch animation, then mark as matched.
    /// </summary>
    public IEnumerator SetMatched()
    {
        float duration = 0.2f;
        float elapsed = 0f;
        Vector3 originalScale = transform.localScale;

        // Scale up to 1.2
        while (elapsed < duration / 2f)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / (duration / 2f));
            float s = Mathf.Lerp(1f, 1.2f, t);
            transform.localScale = originalScale * s;
            yield return null;
        }

        // Scale back to 1
        elapsed = 0f;
        while (elapsed < duration / 2f)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / (duration / 2f));
            float s = Mathf.Lerp(1.2f, 1f, t);
            transform.localScale = originalScale * s;
            yield return null;
        }

        transform.localScale = originalScale;
        isMatched = true;
    }
}
