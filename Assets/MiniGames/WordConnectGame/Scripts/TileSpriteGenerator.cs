namespace MiniGame_WordConnect
{
    using UnityEngine;

    public class TileSpriteGenerator : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        private bool spriteGenerated = false;

        void Awake()
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }
            
            if (spriteRenderer != null && spriteRenderer.sprite == null && !spriteGenerated)
            {
                // Create a simple square sprite
                Sprite sprite = SpriteFactory.CreateRoundedSquareSprite(
                    Color.white, // Use white so we can tint it
                    64, 
                    8
                );
                spriteRenderer.sprite = sprite;
                spriteGenerated = true;
            }
        }
    }
}
