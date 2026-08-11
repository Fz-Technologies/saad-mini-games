using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace MiniGames.Saduko
{
    /// <summary>
    /// Represents a single cell in the Sudoku grid
    /// Handles cell state, visual feedback, and user interaction
    /// Completely isolated for mini game
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class SudokuCell : MonoBehaviour
    {
    [Header("Cell Configuration")]
    public int row;
    public int col;

    [Header("Visual Components")]
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Text numberText;
    [SerializeField] private Text[] notesText = new Text[9]; // For pencil marks
    
    private Button button;

    [Header("Colors")]
    [SerializeField] private Color normalColor = new Color(1f, 1f, 1f, 0f); // Transparent
    [SerializeField] private Color selectedColor = new Color(0.7f, 0.7f, 0.7f, 1f); // Grey, fully opaque (pressed state)
    [SerializeField] private Color highlightColor = new Color(1f, 1f, 0.8f, 0.5f); // Light yellow, semi-transparent
    [SerializeField] private Color fixedColor = new Color(0.85f, 0.85f, 0.85f, 1f); // Light gray, fully opaque
    [SerializeField] private Color errorColor = new Color(1f, 0.5f, 0.5f, 1f); // Red tint, fully opaque
    [SerializeField] private Color correctColor = new Color(0.5f, 1f, 0.5f, 1f); // Green tint, fully opaque

    // Cell state
    private int currentValue = 0;
    private bool isFixed = false; // Pre-filled cells that can't be changed
    private bool[] notes = new bool[9]; // Pencil marks for each number
    private bool isSelected = false;
    private bool hasError = false;

    private SudokuGameManager gameManager;

    private void Awake()
    {
        // Get components
        if (backgroundImage == null)
        {
            backgroundImage = GetComponent<Image>();
        }

        if (numberText == null)
        {
            numberText = GetComponentInChildren<Text>();
        }
    }

    private void Start()
    {
        button = GetComponent<Button>();
        if (button != null)
        {
            // Enable color transitions so pressed state shows
            button.transition = UnityEngine.UI.Selectable.Transition.ColorTint;
            
            // Set the pressed color to grey
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.9f, 0.9f, 0.9f);
            colors.pressedColor = new Color(0.7f, 0.7f, 0.7f); // Grey pressed state
            colors.selectedColor = new Color(0.7f, 0.7f, 0.7f); // Grey when selected
            colors.disabledColor = new Color(0.8f, 0.8f, 0.8f, 0.5f);
            colors.colorMultiplier = 1f;
            colors.fadeDuration = 0.1f;
            button.colors = colors;
            
            button.onClick.AddListener(OnCellButtonClick);
            
            // Assign the Image as the button's target graphic
            if (backgroundImage != null)
            {
                button.targetGraphic = backgroundImage;
                
                // Make sure image has a sprite for color tinting
                if (backgroundImage.sprite == null)
                {
                    backgroundImage.sprite = UnityEngine.Resources.GetBuiltinResource<UnityEngine.Sprite>("UI/Skin/UISprite.psd");
                }
            }
        }
        
        gameManager = SudokuGameManager.Instance;
        UpdateVisuals();
    }

    /// <summary>
    /// Initialize the cell with position
    /// </summary>
    public void Initialize(int r, int c)
    {
        row = r;
        col = c;
        currentValue = 0;
        isFixed = false;
        ClearNotes();
        UpdateVisuals();
    }

    /// <summary>
    /// Set the cell value
    /// </summary>
    public void SetValue(int value, bool isFixedValue = false)
    {
        if (isFixed && !isFixedValue) return; // Can't change fixed cells

        currentValue = value;
        isFixed = isFixedValue;
        
        if (value != 0)
        {
            ClearNotes();
        }

        UpdateVisuals();
    }

    /// <summary>
    /// Get the current value
    /// </summary>
    public int GetValue()
    {
        return currentValue;
    }

    /// <summary>
    /// Check if this is a fixed (pre-filled) cell
    /// </summary>
    public bool IsFixed()
    {
        return isFixed;
    }

    /// <summary>
    /// Toggle note for a specific number
    /// </summary>
    public void ToggleNote(int number)
    {
        if (isFixed || currentValue != 0) return;

        notes[number - 1] = !notes[number - 1];
        UpdateVisuals();
    }

    /// <summary>
    /// Clear all notes
    /// </summary>
    public void ClearNotes()
    {
        for (int i = 0; i < 9; i++)
        {
            notes[i] = false;
        }
        UpdateVisuals();
    }

    /// <summary>
    /// Clear the cell (erase)
    /// </summary>
    public void Clear()
    {
        if (isFixed) return;

        currentValue = 0;
        ClearNotes();
        UpdateVisuals();
    }

    /// <summary>
    /// Select this cell
    /// </summary>
    public void Select()
    {
        isSelected = true;
        UpdateVisuals();
    }

    /// <summary>
    /// Deselect this cell
    /// </summary>
    public void Deselect()
    {
        isSelected = false;
        UpdateVisuals();
    }

    /// <summary>
    /// Highlight this cell (same row/col/box as selected)
    /// </summary>
    public void SetHighlight(bool highlight)
    {
        UpdateVisuals();
    }

    /// <summary>
    /// Check if cell is in same row, column, or box as target
    /// </summary>
    public bool IsRelatedTo(int targetRow, int targetCol)
    {
        // Same row or column
        if (row == targetRow || col == targetCol)
            return true;
        
        // Same 3x3 box
        return (row / 3 == targetRow / 3) && (col / 3 == targetCol / 3);
    }

    /// <summary>
    /// Show error state
    /// </summary>
    public void ShowError(bool show)
    {
        hasError = show;
        UpdateVisuals();
    }

    /// <summary>
    /// Update cell visuals based on state
    /// </summary>
    private void UpdateVisuals()
    {
        if (backgroundImage == null) return;

        backgroundImage.enabled = true;
        
        // Make sure the image has a sprite - if not, use Unity's default white sprite
        if (backgroundImage.sprite == null)
        {
            backgroundImage.sprite = UnityEngine.Resources.GetBuiltinResource<UnityEngine.Sprite>("UI/Skin/UISprite.psd");
        }
        
        // Set background color
        if (hasError)
        {
            backgroundImage.color = errorColor;
        }
        else if (isSelected)
        {
            backgroundImage.color = selectedColor;
        }
        else if (isFixed)
        {
            backgroundImage.color = fixedColor;
        }
        else
        {
            backgroundImage.color = normalColor;
        }
        
        backgroundImage.SetAllDirty();

        // Update number text
        if (numberText != null)
        {
            if (currentValue > 0)
            {
                numberText.text = currentValue.ToString();
                numberText.fontSize = isFixed ? 48 : 44;
                numberText.fontStyle = isFixed ? FontStyle.Bold : FontStyle.Normal;
                numberText.color = Color.black;
            }
            else
            {
                numberText.text = "";
            }
        }

        UpdateNotesVisuals();
    }

    /// <summary>
    /// Update pencil marks visuals
    /// </summary>
    private void UpdateNotesVisuals()
    {
        if (notesText == null || notesText.Length == 0) return;
        if (currentValue != 0) return;

        for (int i = 0; i < 9 && i < notesText.Length; i++)
        {
            if (notesText[i] != null)
            {
                notesText[i].text = notes[i] ? (i + 1).ToString() : "";
                notesText[i].fontSize = 16;
                notesText[i].color = new Color(0.5f, 0.5f, 0.5f);
            }
        }
    }

    /// <summary>
    /// Handle cell click via Button
    /// </summary>
    private void OnCellButtonClick()
    {
        if (gameManager != null)
        {
            gameManager.OnCellClicked(this);
        }
    }

    private void OnDestroy()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(OnCellButtonClick);
        }
    }

    /// <summary>
    /// Get box index (0-8) for this cell
    /// </summary>
    public int GetBoxIndex()
    {
        return (row / 3) * 3 + (col / 3);
    }

    /// <summary>
    /// Force update visuals (call this to apply colors)
    /// </summary>
    public void ForceUpdateVisuals()
    {
        UpdateVisuals();
    }
}
}
