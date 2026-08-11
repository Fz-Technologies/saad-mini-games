using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

/// <summary>
/// Represents a single player piece on the Ludo board
/// Handles movement, state tracking, and visual feedback
/// </summary>
[RequireComponent(typeof(Button))]
public class LudoPlayerPiece : MonoBehaviour
{
    [Header("Piece Configuration")]
    public PlayerColor color;
    [Range(0, 3)]
    [Tooltip("Which piece this is (0-3). First piece = 0, Second = 1, Third = 2, Fourth = 3")]
    public int pieceIndex; // 0-3, which piece of the player's 4 pieces
    
    [Header("State")]
    public bool isInHomeBase = true;
    public bool isOnCommonPath = false;
    public bool isOnHomePath = false;
    public bool isFinished = false;
    public int currentPathIndex = -1; // Index on common path
    public int currentHomePathIndex = -1; // Index on home stretch path
    public int stepsFromStart = 0; // Total steps moved (for home entry check)

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpHeight = 20f;
    [SerializeField] private AnimationCurve jumpCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private Button button;
    private RectTransform rectTransform;
    private Vector2 homeBasePosition;
    private bool isMoving = false;
    private LudoGameManager gameManager;

    private void Awake()
    {
        button = GetComponent<Button>();
        rectTransform = GetComponent<RectTransform>();
        
        // Add click listener
        button.onClick.AddListener(OnPieceClicked);
        
        // Keep pieces always interactable
        SetInteractable(true);
    }

    private void Update()
    {
        // FIX: Button onClick doesn't fire properly on some UI elements, manually handle clicks
        if (Input.GetMouseButtonDown(0) && button.interactable && !isMoving)
        {
            PointerEventData pointerData = new PointerEventData(EventSystem.current)
            {
                position = Input.mousePosition
            };
            
            var results = new System.Collections.Generic.List<RaycastResult>();
            EventSystem.current.RaycastAll(pointerData, results);
            
            foreach (var result in results)
            {
                if (result.gameObject == gameObject)
                {
                    OnPieceClicked();
                    break;
                }
            }
        }
    }

    private void Start()
    {
        gameManager = LudoGameManager.Instance;
        
        // Store home base position
        if (isInHomeBase)
        {
            homeBasePosition = rectTransform.anchoredPosition;
        }
    }

    /// <summary>
    /// Initialize the piece with its home base position
    /// </summary>
    public void Initialize(PlayerColor playerColor, int index, Vector2 homePosition)
    {
        color = playerColor;
        pieceIndex = index;
        
        // Use CURRENT position as home base (where piece is visually placed in scene)
        // NOT the calculated homePosition from PathManager
        homeBasePosition = rectTransform.anchoredPosition;
        
        // Make sure we start in home base state
        isInHomeBase = true;
        isOnCommonPath = false;
        isOnHomePath = false;
        isFinished = false;
        currentPathIndex = -1;
        currentHomePathIndex = -1;
        stepsFromStart = 0;
        
        Debug.Log($"[Ludo] {color} Piece {index} initialized at position {homeBasePosition}");
    }

    /// <summary>
    /// Check if this piece can move with the given dice value
    /// </summary>
    public bool CanMove(int diceValue)
    {
        // Finished pieces can't move
        if (isFinished) return false;

        // In home base - need exactly 6 to start
        if (isInHomeBase)
        {
            return diceValue == 6;
        }

        // On home path - need exact roll to finish
        if (isOnHomePath)
        {
            int remainingSteps = LudoPathManager.Instance.yellowHomePath.Count - currentHomePathIndex;
            return diceValue <= remainingSteps;
        }

        // On common path - can always move
        return true;
    }

    /// <summary>
    /// Move the piece by the given number of steps
    /// </summary>
    public void Move(int steps)
    {
        if (isMoving) return;
        
        StartCoroutine(MoveCoroutine(steps));
    }

    private IEnumerator MoveCoroutine(int steps)
    {
        isMoving = true;
        // Don't disable interactability

        // If in home base, only unlock (don't move the dice value steps)
        if (isInHomeBase)
        {
            isInHomeBase = false;
            isOnCommonPath = true;
            
            // Set current path index to the entry index (where this color starts on common path)
            // This is where the piece actually IS after unlocking
            currentPathIndex = LudoPathManager.Instance.GetEntryIndex(color);
            stepsFromStart = 0;

            // Get the starting position from common path at the entry index
            Vector2 startPos = LudoPathManager.Instance.GetCommonPathPosition(currentPathIndex);
            
            yield return StartCoroutine(AnimateMovement(homeBasePosition, startPos));
            
            // Piece is now at currentPathIndex on the common path
            // Next move will increment currentPathIndex and continue from there
        }
        else
        {
            // Move step by step
            for (int i = 0; i < steps; i++)
            {
                Vector2 currentPos = rectTransform.anchoredPosition;
                Vector2 targetPos = Vector2.zero;

                if (isOnCommonPath)
                {
                    // Move to next position on path
                    currentPathIndex = (currentPathIndex + 1) % LudoPathManager.Instance.commonPath.Count;
                    stepsFromStart++;
                    
                    // Check if we should enter home stretch
                    int homeEntryIndex = LudoPathManager.Instance.GetEntryIndex(color);
                    int stepsToHomeEntry = 51; // Full lap around board
                    
                    if (stepsFromStart >= stepsToHomeEntry && currentPathIndex == homeEntryIndex)
                    {
                        // Enter home stretch
                        isOnCommonPath = false;
                        isOnHomePath = true;
                        currentHomePathIndex = 0;
                        targetPos = LudoPathManager.Instance.GetHomePathPosition(color, currentHomePathIndex);
                    }
                    else
                    {
                        // Get position from common path
                        targetPos = LudoPathManager.Instance.GetCommonPathPosition(currentPathIndex);
                    }
                }
                else if (isOnHomePath)
                {
                    // Move along home stretch
                    currentHomePathIndex++;
                    
                    if (currentHomePathIndex >= LudoPathManager.Instance.yellowHomePath.Count)
                    {
                        // Reached finish!
                        isOnHomePath = false;
                        isFinished = true;
                        
                        // Play finish sound
                        LudoAudioManager.Instance?.PlayPieceFinish();
                        
                        // Play confetti effect
                        Vector3 worldPos = rectTransform.position;
                        LudoVFXManager.Instance?.PlayFinishConfetti(worldPos);
                        
                        gameManager?.OnPieceFinished(this);
                        yield break;
                    }
                    
                    targetPos = LudoPathManager.Instance.GetHomePathPosition(color, currentHomePathIndex);
                }

                yield return StartCoroutine(AnimateMovement(currentPos, targetPos));
                yield return new WaitForSeconds(0.1f); // Small pause between steps
            }
        }

        // Check for collision/capture after movement
        if (!isFinished)
        {
            gameManager?.CheckForCapture(this);
        }

        isMoving = false;
        gameManager?.OnPieceMoveComplete(this);
    }

    private IEnumerator AnimateMovement(Vector2 startPos, Vector2 endPos)
    {
        // Play piece move sound
        LudoAudioManager.Instance?.PlayPieceMove();
        
        float elapsed = 0f;
        float duration = 1f / moveSpeed;

        // Add rotation during movement
        float startRotation = rectTransform.eulerAngles.z;
        float targetRotation = startRotation + 360f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            // Horizontal movement
            rectTransform.anchoredPosition = Vector2.Lerp(startPos, endPos, t);

            // Vertical jump arc
            float jumpOffset = jumpCurve.Evaluate(t) * jumpHeight;
            rectTransform.anchoredPosition += Vector2.up * jumpOffset;

            // Smooth rotation
            rectTransform.eulerAngles = new Vector3(0, 0, Mathf.Lerp(startRotation, targetRotation, t));

            // Scale squash and stretch
            float scale = 1f + Mathf.Sin(t * Mathf.PI) * 0.1f;
            rectTransform.localScale = Vector3.one * scale;

            yield return null;
        }

        rectTransform.anchoredPosition = endPos;
        rectTransform.eulerAngles = new Vector3(0, 0, startRotation); // Reset rotation
        rectTransform.localScale = Vector3.one; // Reset scale
        
        // Play piece place sound
        LudoAudioManager.Instance?.PlayPiecePlace();
        
        // Play dust particle effect at landing position
        Vector3 worldPos = rectTransform.position;
        LudoVFXManager.Instance?.PlayPieceLandDust(worldPos);
        
        // Small pop animation on land
        StartCoroutine(LandPopAnimation());
    }

    /// <summary>
    /// Small pop animation when piece lands
    /// </summary>
    private IEnumerator LandPopAnimation()
    {
        float elapsed = 0f;
        float duration = 0.2f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float scale = 1f + (Mathf.Sin(t * Mathf.PI) * 0.15f);
            rectTransform.localScale = Vector3.one * scale;
            yield return null;
        }

        rectTransform.localScale = Vector3.one;
    }

    /// <summary>
    /// Return piece to home base (when captured)
    /// </summary>
    public void ReturnToHomeBase(bool instant = false)
    {
        isInHomeBase = true;
        isOnCommonPath = false;
        isOnHomePath = false;
        currentPathIndex = -1;
        currentHomePathIndex = -1;
        stepsFromStart = 0;

        if (instant)
        {
            rectTransform.anchoredPosition = homeBasePosition;
        }
        else
        {
            StartCoroutine(AnimateMovement(rectTransform.anchoredPosition, homeBasePosition));
        }
    }

    /// <summary>
    /// Get the current board position for collision detection
    /// </summary>
    public Vector2 GetCurrentBoardPosition()
    {
        if (isInHomeBase || isFinished) return Vector2.zero;
        
        if (isOnCommonPath)
        {
            return LudoPathManager.Instance.GetCommonPathPosition(currentPathIndex);
        }
        else if (isOnHomePath)
        {
            return LudoPathManager.Instance.GetHomePathPosition(color, currentHomePathIndex);
        }

        return Vector2.zero;
    }

    /// <summary>
    /// Check if this piece is on a safe zone
    /// </summary>
    public bool IsOnSafeZone()
    {
        if (isOnCommonPath)
        {
            return LudoPathManager.Instance.IsSafeZone(currentPathIndex);
        }
        
        // Home stretch is always safe
        return isOnHomePath || isInHomeBase || isFinished;
    }

    /// <summary>
    /// Highlight this piece as selectable (scale up)
    /// </summary>
    public void Highlight(bool enable)
    {
        // Scale up when highlighted, scale back to normal when not
        if (rectTransform != null)
        {
            if (enable)
            {
                StartCoroutine(PulseAnimation());
            }
            else
            {
                StopAllCoroutines();
                rectTransform.localScale = Vector3.one;
            }
        }
    }

    /// <summary>
    /// Pulsing animation for highlighted pieces
    /// </summary>
    private IEnumerator PulseAnimation()
    {
        while (true)
        {
            float time = 0;
            while (time < 0.5f)
            {
                time += Time.deltaTime;
                float scale = Mathf.Lerp(1f, 1.15f, Mathf.PingPong(time * 2f, 1f));
                rectTransform.localScale = Vector3.one * scale;
                yield return null;
            }
        }
    }

    /// <summary>
    /// Set whether this piece is clickable
    /// </summary>
    public void SetInteractable(bool interactable)
    {
        // Always keep pieces interactable
        if (button != null)
        {
            button.interactable = true;
        }
        
        // Just use highlight to show which pieces can move
        // Don't change button interactability
    }

    private void OnPieceClicked()
    {
        // Play pickup sound
        LudoAudioManager.Instance?.PlayPiecePickup();
        
        // Small bounce feedback
        StartCoroutine(ClickFeedback());
        
        gameManager?.OnPieceSelected(this);
    }

    /// <summary>
    /// Visual feedback when piece is clicked
    /// </summary>
    private IEnumerator ClickFeedback()
    {
        Vector3 originalScale = rectTransform.localScale;
        float elapsed = 0f;
        float duration = 0.15f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float scale = 1f + (Mathf.Sin(t * Mathf.PI) * 0.2f);
            rectTransform.localScale = originalScale * scale;
            yield return null;
        }

        rectTransform.localScale = originalScale;
    }

    /// <summary>
    /// Get debug info about this piece
    /// </summary>
    public override string ToString()
    {
        return $"{color} Piece {pieceIndex}: InHome={isInHomeBase}, OnPath={isOnCommonPath}, " +
               $"PathIndex={currentPathIndex}, Steps={stepsFromStart}, Finished={isFinished}";
    }
}
