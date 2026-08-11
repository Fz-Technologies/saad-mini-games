using UnityEngine;
using UnityEngine.UI;

namespace MiniGames.Saduko
{
    /// <summary>
    /// Simple script to connect Undo button to GameManager
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class SudokuUndoButton : MonoBehaviour
    {
        private Button button;
        private SudokuGameManager gameManager;

        private void Awake()
        {
            button = GetComponent<Button>();
            gameManager = FindObjectOfType<SudokuGameManager>();

            if (button != null && gameManager != null)
            {
                button.onClick.AddListener(OnUndoClicked);
            }
        }

        private void OnUndoClicked()
        {
            if (gameManager != null)
            {
                gameManager.Undo();
            }
        }
    }
}
