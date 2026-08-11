using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace TapMatch
{
    public class TapMatchTile : MonoBehaviour
    {
        [Header("Visuals")]
        public Image tileImage;
        public Sprite fruitSprite;
        public string fruitName;
        
        [Header("State")]
        public bool isAccessible = false;
        public bool isSelected = false;
        public int layer = 0;
        public int row = 0;
        public int col = 0;
        
        [Header("References")]
        private TapMatchGameManager gameManager;
        private Vector2 originalAnchoredPosition;
        private Transform originalParent;
        private int originalSiblingIndex;
        
        void Start()
        {
            gameManager = TapMatchGameManager.Instance;
            
            RectTransform rectTransform = GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                originalAnchoredPosition = rectTransform.anchoredPosition;
            }
            originalParent = transform.parent;
            originalSiblingIndex = transform.GetSiblingIndex();
            
            if (tileImage == null)
            {
                tileImage = GetComponent<Image>();
            }
            
            Button button = GetComponent<Button>();
            if (button != null)
            {
                button.onClick.AddListener(OnTileClicked);
            }
            
            UpdateVisuals();
        }
        
        public void Initialize(Sprite sprite, string name, int layerIndex, int rowIndex, int colIndex)
        {
            fruitSprite = sprite;
            fruitName = name;
            layer = layerIndex;
            row = rowIndex;
            col = colIndex;
            
            if (tileImage == null)
            {
                tileImage = GetComponent<Image>();
            }
            
            if (tileImage != null && sprite != null)
            {
                tileImage.sprite = sprite;
                tileImage.preserveAspect = true;
            }
            
            isAccessible = false;
            UpdateVisuals();
        }
        
        public void UpdateVisuals()
        {
            if (tileImage == null) return;
            
            Color color = tileImage.color;
            color.a = isAccessible ? 1f : 0.5f;
            tileImage.color = color;
        }
        
        public void OnTileClicked()
        {
            if (!isAccessible || isSelected) return;
            
            if (TapMatchAudioManager.Instance != null)
            {
                TapMatchAudioManager.Instance.PlayTileClick();
            }
            
            if (TapMatchUIParticles.Instance != null)
            {
                TapMatchUIParticles.Instance.SpawnBurst(GetComponent<RectTransform>().anchoredPosition, 4);
            }
            
            if (gameManager != null)
            {
                gameManager.OnTileClicked(this);
            }
        }
        
        public void StoreOriginalPosition()
        {
            RectTransform rectTransform = GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                originalAnchoredPosition = rectTransform.anchoredPosition;
            }
            originalParent = transform.parent;
            originalSiblingIndex = transform.GetSiblingIndex();
        }
        
        public void RestoreOriginalPosition()
        {
            isSelected = false;
            
            if (originalParent != null)
            {
                transform.SetParent(originalParent);
            }
            
            RectTransform rectTransform = GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                rectTransform.anchoredPosition = originalAnchoredPosition;
            }
            
            transform.SetSiblingIndex(originalSiblingIndex);
            transform.localScale = Vector3.one;
        }
        
        public void MoveToTray(Vector3 targetPosition, System.Action onComplete)
        {
            if (TapMatchAudioManager.Instance != null)
            {
                TapMatchAudioManager.Instance.PlayTileMove();
            }
            StartCoroutine(MoveToTrayCoroutine(targetPosition, onComplete));
        }
        
        IEnumerator MoveToTrayCoroutine(Vector3 targetPosition, System.Action onComplete)
        {
            isSelected = true;
            float duration = 0.3f;
            float elapsed = 0f;
            
            RectTransform rectTransform = GetComponent<RectTransform>();
            Vector2 startPos = rectTransform.anchoredPosition;
            Vector2 targetPos = new Vector2(targetPosition.x, targetPosition.y);
            
            transform.SetAsLastSibling();
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                rectTransform.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
                yield return null;
            }
            
            rectTransform.anchoredPosition = targetPos;
            onComplete?.Invoke();
        }
        
        public void AnimateMatch(System.Action onComplete)
        {
            StartCoroutine(MatchAnimationCoroutine(onComplete));
        }
        
        IEnumerator MatchAnimationCoroutine(System.Action onComplete)
        {
            if (TapMatchUIParticles.Instance != null)
            {
                TapMatchUIParticles.Instance.SpawnBurst(GetComponent<RectTransform>().anchoredPosition, 8);
            }
            
            float duration = 0.2f;
            float elapsed = 0f;
            Vector3 startScale = transform.localScale;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
                yield return null;
            }
            
            onComplete?.Invoke();
            Destroy(gameObject);
        }
    }
}
