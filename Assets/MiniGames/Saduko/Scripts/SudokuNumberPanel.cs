using UnityEngine;
using UnityEngine.UI;

namespace MiniGames.Saduko
{
    /// <summary>
    /// Controls the number input panel (1-9 buttons + erase)
    /// Completely isolated for mini game
    /// </summary>
    public class SudokuNumberPanel : MonoBehaviour
    {
        [Header("Button References")]
        [SerializeField] private Button[] numberButtons = new Button[9];
        [SerializeField] private Button eraseButton;
        [SerializeField] private Button hintButton;
        [SerializeField] private Toggle noteModeToggle;

        [Header("Visual Settings")]
        [SerializeField] private Color normalButtonColor = Color.white;
        [SerializeField] private Color disabledButtonColor = new Color(0.7f, 0.7f, 0.7f, 0.5f);

        private SudokuGameManager gameManager;
        private bool noteMode = false;

        private void Awake()
        {
            gameManager = GetComponentInParent<SudokuGameManager>();
            if (gameManager == null)
            {
                gameManager = FindObjectOfType<SudokuGameManager>();
            }
        }

        private void Start()
        {
            SetupButtons();
        }

        /// <summary>
        /// Setup button listeners
        /// </summary>
        private void SetupButtons()
        {
            // Number buttons (1-9)
            for (int i = 0; i < numberButtons.Length; i++)
            {
                if (numberButtons[i] != null)
                {
                    int number = i + 1; // Capture for closure
                    numberButtons[i].onClick.AddListener(() => OnNumberButtonClicked(number));
                }
            }

            // Erase button
            if (eraseButton != null)
            {
                eraseButton.onClick.AddListener(OnEraseButtonClicked);
            }

            // Hint button
            if (hintButton != null)
            {
                hintButton.onClick.AddListener(OnHintButtonClicked);
            }

            // Note mode toggle
            if (noteModeToggle != null)
            {
                noteModeToggle.onValueChanged.AddListener(OnNoteModeToggled);
            }
        }

        /// <summary>
        /// Called when a number button is clicked
        /// </summary>
        private void OnNumberButtonClicked(int number)
        {
            if (gameManager != null)
            {
                if (noteMode)
                {
                    gameManager.ToggleNote(number);
                }
                else
                {
                    gameManager.InputNumber(number);
                }
            }
        }

        /// <summary>
        /// Called when erase button is clicked
        /// </summary>
        private void OnEraseButtonClicked()
        {
            if (gameManager != null)
            {
                gameManager.EraseCell();
            }
        }

        /// <summary>
        /// Called when hint button is clicked
        /// </summary>
        private void OnHintButtonClicked()
        {
            if (gameManager != null)
            {
                gameManager.UseHint();
            }
        }

        /// <summary>
        /// Called when note mode is toggled
        /// </summary>
        private void OnNoteModeToggled(bool enabled)
        {
            noteMode = enabled;
            UpdateButtonVisuals();
        }

        /// <summary>
        /// Update button visuals based on remaining numbers
        /// </summary>
        public void UpdateButtonVisuals()
        {
            // Could disable buttons for numbers that are complete (appear 9 times)
            // For now, keep all buttons enabled
        }

        /// <summary>
        /// Enable/disable the panel
        /// </summary>
        public void SetInteractable(bool interactable)
        {
            foreach (var button in numberButtons)
            {
                if (button != null)
                    button.interactable = interactable;
            }

            if (eraseButton != null)
                eraseButton.interactable = interactable;
            
            if (hintButton != null)
                hintButton.interactable = interactable;
        }

        /// <summary>
        /// Auto-assign buttons from children
        /// Call this from editor or at runtime to setup
        /// </summary>
        public void AutoAssignButtons()
        {
            // Find number buttons by name or order
            for (int i = 0; i < 9; i++)
            {
                Transform buttonTransform = transform.Find($"Button_{i + 1}");
                if (buttonTransform != null)
                {
                    numberButtons[i] = buttonTransform.GetComponent<Button>();
                }
            }

            // Find erase button
            Transform eraseTransform = transform.Find("EraseButton");
            if (eraseTransform != null)
            {
                eraseButton = eraseTransform.GetComponent<Button>();
            }

            // Find hint button
            Transform hintTransform = transform.Find("HintButton");
            if (hintTransform != null)
            {
                hintButton = hintTransform.GetComponent<Button>();
            }

            // Find note toggle
            Transform noteTransform = transform.Find("NoteModeToggle");
            if (noteTransform != null)
            {
                noteModeToggle = noteTransform.GetComponent<Toggle>();
            }
        }
    }
}
