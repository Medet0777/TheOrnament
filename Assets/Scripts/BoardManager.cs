using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class BoardManager : MonoBehaviour
{
    public static BoardManager Instance { get; private set; }

    [Header("Card Setup")]
    [SerializeField] private Card cardPrefab;
    [SerializeField] private Sprite[] ornamentSprites;
    [SerializeField] private Sprite cardBackSprite;

    [Header("Grid Settings")]
    public int rows = 4;
    public int columns = 4;
    public float spacing = 1.5f;

    [HideInInspector] public bool canClick = true;

    private Card firstCard;
    private Card secondCard;
    private int matchCount;
    private int totalPairs;
    private Camera mainCam;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        mainCam = Camera.main;

        // Get grid size from GameManager based on current level
        if (GameManager.Instance != null)
        {
            rows = GameManager.Instance.GetRows();
            columns = GameManager.Instance.GetColumns();
        }

        GenerateBoard();
        AdjustCamera();
        GameManager.Instance.StartGame();
    }

    void AdjustCamera()
    {
        // Auto-fit camera so all cards are visible with padding
        float gridWidth = (columns - 1) * spacing + 1f;   // +1 for card size
        float gridHeight = (rows - 1) * spacing + 1f;

        float screenRatio = (float)Screen.width / Screen.height;
        float targetRatio = gridWidth / gridHeight;

        float camSize;
        if (screenRatio >= targetRatio)
        {
            // Screen is wider — fit by height
            camSize = gridHeight / 2f + 0.5f;
        }
        else
        {
            // Screen is taller — fit by width
            camSize = (gridWidth / 2f + 0.5f) / screenRatio;
        }

        mainCam.orthographicSize = camSize;
    }

    void Update()
    {
        bool clicked = false;

        #if ENABLE_INPUT_SYSTEM
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            clicked = true;
        #endif

        #if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetMouseButtonDown(0))
            clicked = true;
        #endif

        if (!clicked) return;
        if (!canClick) return;

        Vector2 mouseScreenPos;
        #if ENABLE_INPUT_SYSTEM
        mouseScreenPos = Mouse.current.position.ReadValue();
        #else
        mouseScreenPos = Input.mousePosition;
        #endif

        Vector2 worldPos = mainCam.ScreenToWorldPoint(mouseScreenPos);

        RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);
        if (hit.collider != null)
        {
            Card card = hit.collider.GetComponent<Card>();
            if (card != null && !card.isFlipped && !card.isMatched)
            {
                card.StartCoroutine(card.Flip());
                CardClicked(card);
            }
        }
    }

    void GenerateBoard()
    {
        totalPairs = (rows * columns) / 2;

        // Create list of card IDs (each ID appears twice)
        List<int> cardIDs = new List<int>();
        for (int i = 0; i < totalPairs; i++)
        {
            cardIDs.Add(i);
            cardIDs.Add(i);
        }

        // Fisher-Yates shuffle
        for (int i = cardIDs.Count - 1; i > 0; i--)
        {
            int rand = Random.Range(0, i + 1);
            int temp = cardIDs[i];
            cardIDs[i] = cardIDs[rand];
            cardIDs[rand] = temp;
        }

        // Calculate offset to center the grid
        float offsetX = (columns - 1) * spacing * 0.5f;
        float offsetY = (rows - 1) * spacing * 0.5f;

        int index = 0;
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                float x = c * spacing - offsetX;
                float y = r * spacing - offsetY;
                Vector3 pos = new Vector3(x, y, 0f);

                Card card = Instantiate(cardPrefab, pos, Quaternion.identity, transform);
                int id = cardIDs[index];
                card.SetCard(id, ornamentSprites[id], cardBackSprite);
                index++;
            }
        }
    }

    public void CardClicked(Card card)
    {
        if (!canClick) return;
        if (card == firstCard) return;

        if (firstCard == null)
        {
            firstCard = card;
        }
        else
        {
            secondCard = card;
            StartCoroutine(CheckMatch());
        }
    }

    IEnumerator CheckMatch()
    {
        canClick = false;
        yield return new WaitForSeconds(0.8f);

        if (firstCard.cardID == secondCard.cardID)
        {
            StartCoroutine(firstCard.SetMatched());
            StartCoroutine(secondCard.SetMatched());
            matchCount++;

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayMatch();
        }
        else
        {
            StartCoroutine(firstCard.FlipBack());
            StartCoroutine(secondCard.FlipBack());

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayMismatch();
        }

        GameManager.Instance.IncrementAttempts();

        firstCard = null;
        secondCard = null;
        canClick = true;

        if (matchCount == totalPairs)
        {
            GameManager.Instance.GameWon();
        }
    }
}
