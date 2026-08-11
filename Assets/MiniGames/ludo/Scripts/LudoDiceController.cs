using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

/// <summary>
/// Controls a single dice - handles rolling animation and result display
/// The dice button is clicked, but the dice number sprite in the container is animated
/// </summary>
[RequireComponent(typeof(Button))]
public class LudoDiceController : MonoBehaviour
{
    [Header("Dice Configuration")]
    public PlayerColor diceColor;
    
    [Header("Dice Number Display")]
    [Tooltip("The Image component inside the dice container that shows the dice number")]
    public Image diceNumberImage;
    
    [Header("Dice Face Sprites")]
    [Tooltip("Assign dice face sprites 1-6 in order")]
    public Sprite[] diceFaces = new Sprite[6];
    
    [Header("Animation Settings")]
    [SerializeField] private float rollDuration = 1f;
    [SerializeField] private float shuffleSpeed = 0.08f;
    [SerializeField] private AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0, 1, 1, 1.3f);
    [SerializeField] private AnimationCurve rotationCurve = AnimationCurve.Linear(0, 0, 1, 360);
    
    [Header("Visual Feedback")]
    [SerializeField] private GameObject highlightEffect;
    [SerializeField] private Color activeColor = Color.white;
    [SerializeField] private Color inactiveColor = new Color(0.7f, 0.7f, 0.7f, 1f);

    private Button button;
    private RectTransform diceNumberRect;
    private Vector3 originalScale;
    private Quaternion originalRotation;
    private int currentValue = 1;
    private bool isRolling = false;
    private LudoGameManager gameManager;

    private void Awake()
    {
        button = GetComponent<Button>();
        
        if (diceNumberImage != null)
        {
            diceNumberRect = diceNumberImage.GetComponent<RectTransform>();
            originalScale = diceNumberRect.localScale;
            originalRotation = diceNumberRect.localRotation;
        }
        
        button.onClick.AddListener(OnDiceClicked);
        SetInteractable(false);
    }

    private void Start()
    {
        gameManager = LudoGameManager.Instance;
        
        // Initialize with face 1 but invisible
        if (diceNumberImage != null && diceFaces.Length > 0 && diceFaces[0] != null)
        {
            diceNumberImage.sprite = diceFaces[0];
            HideDiceNumber(); // Start invisible
        }
    }

    private void Update()
    {
        // FIX: Button onClick doesn't fire properly, so we manually handle clicks
        if (diceColor == PlayerColor.Yellow && Input.GetMouseButtonDown(0) && button.interactable)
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
                    OnDiceClicked();
                    break;
                }
            }
        }
    }
    
    /// <summary>
    /// Hide the dice number (make invisible)
    /// </summary>
    public void HideDiceNumber()
    {
        if (diceNumberImage != null)
        {
            diceNumberImage.enabled = false;
        }
    }
    
    /// <summary>
    /// Show the dice number (make visible)
    /// </summary>
    public void ShowDiceNumber()
    {
        if (diceNumberImage != null)
        {
            diceNumberImage.enabled = true;
        }
    }

    /// <summary>
    /// Roll the dice and return the result
    /// </summary>
    public void RollDice()
    {
        if (isRolling)
        {
            return;
        }
        
        StartCoroutine(RollDiceCoroutine());
    }

    private IEnumerator RollDiceCoroutine()
    {
        isRolling = true;
        SetInteractable(false);

        if (diceNumberImage == null || diceNumberRect == null)
        {
            isRolling = false;
            yield break;
        }
        
        // Play dice roll sound
        LudoAudioManager.Instance?.PlayDiceRoll();
        
        // Play dice roll puff effect
        Vector3 worldPos = diceNumberRect.position;
        LudoVFXManager.Instance?.PlayDiceRollPuff(worldPos);
        
        // Make dice number visible at start of roll
        ShowDiceNumber();

        // Smooth shuffle animation - rapidly change between dice faces
        float elapsed = 0f;
        float lastShuffleTime = 0f;
        float currentShuffleInterval = shuffleSpeed;
        
        while (elapsed < rollDuration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / rollDuration;
            
            // Change face at intervals for smooth animation
            if (elapsed - lastShuffleTime >= currentShuffleInterval)
            {
                int randomFace = Random.Range(0, 6);
                if (diceFaces[randomFace] != null)
                {
                    diceNumberImage.sprite = diceFaces[randomFace];
                }
                lastShuffleTime = elapsed;
                
                // Gradually slow down shuffle speed as we approach the end
                currentShuffleInterval = Mathf.Lerp(shuffleSpeed * 0.5f, shuffleSpeed * 3f, progress);
            }
            
            // Smooth scale animation using curve
            float scaleValue = scaleCurve.Evaluate(progress);
            
            // Smooth rotation animation using curve
            float rotationValue = rotationCurve.Evaluate(progress);
            diceNumberRect.localRotation = Quaternion.Euler(0, 0, rotationValue);
            
            // Smooth pulse effect
            float pulse = Mathf.Sin(elapsed * 15f) * 0.08f + 1f;
            diceNumberRect.localScale = originalScale * scaleValue * pulse;
            
            yield return null; // Smooth frame-by-frame animation
        }

        // Final result with dramatic reveal
        currentValue = Random.Range(1, 7);
        
        // Play dice land sound
        LudoAudioManager.Instance?.PlayDiceLand();
        
        // Quick scale down to 0
        float shrinkTime = 0.1f;
        elapsed = 0f;
        while (elapsed < shrinkTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / shrinkTime;
            diceNumberRect.localScale = Vector3.Lerp(originalScale, Vector3.zero, t);
            yield return null;
        }
        
        // Change to final value
        ShowValue(currentValue);
        
        // Pop up animation
        float popTime = 0.3f;
        elapsed = 0f;
        while (elapsed < popTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / popTime;
            float overshoot = Mathf.Sin(t * Mathf.PI);
            diceNumberRect.localScale = Vector3.Lerp(Vector3.zero, originalScale * 1.2f, t) * (1f + overshoot * 0.3f);
            yield return null;
        }
        
        // Settle to normal scale
        float settleTime = 0.2f;
        elapsed = 0f;
        Vector3 currentScale = diceNumberRect.localScale;
        while (elapsed < settleTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / settleTime;
            diceNumberRect.localScale = Vector3.Lerp(currentScale, originalScale, t);
            yield return null;
        }
        
        // Reset rotation
        diceNumberRect.localRotation = originalRotation;
        diceNumberRect.localScale = originalScale;
        
        yield return new WaitForSeconds(0.3f);
        
        // Play special sound for rolling a six
        if (currentValue == 6)
        {
            LudoAudioManager.Instance?.PlayDiceSix();
            
            // Play sparkle effect for six
            Vector3 sixEffectPos = diceNumberRect.position;
            LudoVFXManager.Instance?.PlayDiceSixEffect(sixEffectPos);
        }
        
        isRolling = false;
        
        // Notify game manager
        gameManager?.OnDiceRolled(diceColor, currentValue);
    }

    /// <summary>
    /// Show a specific dice value
    /// </summary>
    public void ShowValue(int value)
    {
        currentValue = Mathf.Clamp(value, 1, 6);
        
        if (diceNumberImage != null && diceFaces.Length >= currentValue && diceFaces[currentValue - 1] != null)
        {
            diceNumberImage.sprite = diceFaces[currentValue - 1];
        }
    }

    /// <summary>
    /// Set whether this dice is clickable
    /// </summary>
    public void SetInteractable(bool interactable)
    {
        button.interactable = interactable;
        
        if (highlightEffect != null)
        {
            highlightEffect.SetActive(interactable);
        }
        
        if (diceNumberImage != null)
        {
            diceNumberImage.color = interactable ? activeColor : inactiveColor;
        }
    }

    /// <summary>
    /// Highlight this dice (for current player)
    /// </summary>
    public void Highlight(bool enable)
    {
        if (highlightEffect != null)
        {
            highlightEffect.SetActive(enable);
        }
        
        // Additional visual feedback on the dice itself
        if (GetComponent<Image>() != null)
        {
            Color diceColor = GetComponent<Image>().color;
            GetComponent<Image>().color = enable ? new Color(diceColor.r, diceColor.g, diceColor.b, 1f) : new Color(diceColor.r, diceColor.g, diceColor.b, 0.6f);
        }
    }

    private void OnDiceClicked()
    {
        if (!isRolling && button.interactable)
        {
            RollDice();
        }
    }

    public int GetCurrentValue()
    {
        return currentValue;
    }
}
