namespace MiniGame_WordConnect
{
    using UnityEngine;
    using TMPro;

    public class TileView : MonoBehaviour
    {
        public char Letter { get; private set; }
        public int Row { get; private set; }
        public int Col { get; private set; }
        public bool IsSelected { get; private set; }
        public bool IsUsed { get; private set; }

        private SpriteRenderer spriteRenderer;
        private TextMeshPro letterText;
        private JuicyTile juicyTile;

        void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            letterText = GetComponentInChildren<TextMeshPro>();
            juicyTile = GetComponent<JuicyTile>();
            
            if (juicyTile == null)
            {
                juicyTile = gameObject.AddComponent<JuicyTile>();
            }
        }

        public void Initialize(char letter, int row, int col)
        {
            Letter = letter;
            Row = row;
            Col = col;
            SetLetter(letter);
            ResetTile();
        }

        public void SetLetter(char c)
        {
            Letter = c;
            if (letterText != null)
            {
                letterText.text = c.ToString();
            }
        }

        public void SetSelected(bool selected)
        {
            IsSelected = selected;
            // Apply brown tint when selected
            if (spriteRenderer != null)
            {
                if (selected)
                {
                    spriteRenderer.color = new Color(0.6f, 0.4f, 0.2f, 1f); // Brown tint
                    if (juicyTile != null)
                    {
                        juicyTile.PlaySelectAnimation();
                    }
                }
                else if (!IsUsed)
                {
                    spriteRenderer.color = Color.white; // Reset to original
                }
            }
        }

        public void SetFound(bool found)
        {
            IsUsed = found;
            // Keep brown color when found
            if (spriteRenderer != null && found)
            {
                spriteRenderer.color = new Color(0.6f, 0.4f, 0.2f, 1f); // Brown tint
            }
        }

        public void ResetTile()
        {
            IsSelected = false;
            // Reset to original appearance
            if (spriteRenderer != null && !IsUsed)
            {
                spriteRenderer.color = Color.white;
            }
        }

        public void FlashWrong()
        {
            if (juicyTile != null)
            {
                juicyTile.PlayWrongAnimation();
            }
        }

        public void FlashCorrect()
        {
            if (juicyTile != null)
            {
                juicyTile.PlayFoundAnimation();
            }
        }
    }
}
