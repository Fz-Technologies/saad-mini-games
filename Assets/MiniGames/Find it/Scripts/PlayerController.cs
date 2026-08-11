using UnityEngine;

namespace FindItGame
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Player Settings")]
        public bool isPlayer1 = true;
        public Color playerColor = Color.red;
        public KeyCode touchKey = KeyCode.Space;
        
        [Header("References")]
        public Transform targetPlate;
        
        private GameManager gameManager;
        private SpriteRenderer spriteRenderer;
        private CircleCollider2D touchCollider;
        
        void Start()
        {
            gameManager = FindObjectOfType<GameManager>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            touchCollider = GetComponent<CircleCollider2D>();
            
            if (spriteRenderer != null)
                spriteRenderer.color = playerColor;
        }
        
        void Update()
        {
            if (Input.GetKeyDown(touchKey))
            {
                CheckTouch();
            }
            
            // Mouse click detection
            if (Input.GetMouseButtonDown(0)) // Left click
            {
                CheckMouseClick();
            }
        }
        
        void CheckMouseClick()
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);
            
            if (hit.collider != null)
            {
                ObjectIdentifier identifier = hit.collider.GetComponent<ObjectIdentifier>();
                if (identifier != null)
                {
                    // Check if the clicked object belongs to this player's plate
                    if (targetPlate != null && hit.collider.transform.parent == targetPlate)
                    {
                        gameManager.OnObjectTouched(isPlayer1, identifier.spriteIndex, hit.collider.gameObject);
                    }
                }
            }
        }
        
        void CheckTouch()
        {
            if (targetPlate == null) return;
            
            // Check all objects on the target plate
            foreach (Transform child in targetPlate)
            {
                ObjectIdentifier identifier = child.GetComponent<ObjectIdentifier>();
                if (identifier != null)
                {
                    float distance = Vector2.Distance(transform.position, child.position);
                    
                    // Check if player is close enough to touch
                    if (distance < 1.5f)
                    {
                        gameManager.OnObjectTouched(isPlayer1, identifier.spriteIndex, child.gameObject);
                        return;
                    }
                }
            }
        }
    }
}
