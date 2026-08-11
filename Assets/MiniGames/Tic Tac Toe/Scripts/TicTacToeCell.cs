using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace TicTacToe
{
    public class TicTacToeCell : MonoBehaviour, IPointerClickHandler
    {
        public int cellIndex;
        private Image cellImage;
        private TicTacToeGameManager gameManager;

        private void Awake()
        {
            cellImage = GetComponent<Image>();
            if (cellImage == null)
            {
                cellImage = gameObject.AddComponent<Image>();
                cellImage.color = new Color(1, 1, 1, 0); // Transparent
            }
        }

        public void Initialize(TicTacToeGameManager manager, int index)
        {
            gameManager = manager;
            cellIndex = index;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (gameManager != null)
            {
                gameManager.OnCellClicked(cellIndex);
            }
        }

        public void SetSymbol(Sprite sprite)
        {
            if (sprite != null && cellImage != null)
            {
                cellImage.sprite = sprite;
                cellImage.color = Color.white;
            }
        }

        public void Clear()
        {
            if (cellImage != null)
            {
                cellImage.sprite = null;
                cellImage.color = new Color(1, 1, 1, 0);
            }
        }
    }
}
