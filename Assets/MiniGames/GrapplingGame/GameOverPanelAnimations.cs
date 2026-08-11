using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

namespace MiniGame_GrapplingGame
{
    /// <summary>
    /// Adds slide-in animations to ALL elements in Game Over Panel for Grappling Game
    /// Animates background, text, buttons, and all child elements
    /// </summary>
    public class GameOverPanelAnimations : MonoBehaviour
    {
        [Header("Animation Settings")]
        public float panelFadeDuration = 0.3f;
        public float elementSlideDuration = 0.4f;
        public float elementSlideDistance = 1500f;
        public AnimationCurve slideInCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        
        [Header("Idle Animation")]
        public bool enableIdleAnimation = true;
        public float idleFloatAmount = 8f;
        public float idleFloatSpeed = 1.2f;
        
        [Header("Exclusions")]
        [Tooltip("GameObject names to exclude from animation (e.g., 'bg', 'Background')")]
        public string[] excludedNames = new string[] { "bg" };
        
        private Image panelBackground;
        private List<RectTransform> allElements = new List<RectTransform>();
        private List<Vector3> originalPositions = new List<Vector3>();
        private List<Vector3> originalScales = new List<Vector3>();
        private bool isAnimating = false;
        private bool hasStoredPositions = false;
        
        void OnEnable()
        {
            Debug.Log("[GrapplingGame] GameOverPanel OnEnable called");
            
            // Find references when panel becomes active
            if (panelBackground == null)
            {
                panelBackground = GetComponent<Image>();
                Debug.Log("[GrapplingGame] Background found: " + (panelBackground != null));
            }
            
            // Find ALL child elements to animate (except excluded ones)
            if (allElements.Count == 0)
            {
                foreach (Transform child in transform)
                {
                    // Skip excluded elements
                    if (IsExcluded(child.name))
                    {
                        Debug.Log("[GrapplingGame] Skipping excluded element: " + child.name);
                        continue;
                    }
                    
                    RectTransform rt = child.GetComponent<RectTransform>();
                    if (rt != null)
                    {
                        allElements.Add(rt);
                        Debug.Log("[GrapplingGame] Added element: " + child.name);
                    }
                }
                Debug.Log("[GrapplingGame] Total elements found: " + allElements.Count);
            }
            
            if (!hasStoredPositions)
            {
                StoreOriginalPositions();
                hasStoredPositions = true;
            }
            
            // Play animation when panel is enabled
            StopAllCoroutines();
            StartCoroutine(PlayShowAnimation());
            Debug.Log("[GrapplingGame] Animation started");
        }
        
        void StoreOriginalPositions()
        {
            originalPositions.Clear();
            originalScales.Clear();
            
            foreach (RectTransform element in allElements)
            {
                Vector3 pos = new Vector3(element.anchoredPosition.x, element.anchoredPosition.y, 0);
                originalPositions.Add(pos);
                originalScales.Add(element.localScale);
                Debug.Log("[GrapplingGame] Stored " + element.name + " at position: " + pos);
            }
            
            // Adjust slide distance based on canvas scale to ensure consistent animation
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas != null && canvas.scaleFactor != 1.0f)
            {
                float originalDistance = elementSlideDistance;
                // Reduce slide distance proportionally to canvas scale
                elementSlideDistance = elementSlideDistance / canvas.scaleFactor;
                Debug.Log("[GrapplingGame] Canvas scale: " + canvas.scaleFactor + ", adjusted slide distance from " + originalDistance + " to " + elementSlideDistance);
            }
        }
        
        void Update()
        {
            if (enableIdleAnimation && gameObject.activeSelf && !isAnimating && hasStoredPositions)
            {
                PlayIdleAnimation();
            }
        }
        
        void PlayIdleAnimation()
        {
            float time = Time.unscaledTime * idleFloatSpeed; // USE UNSCALED TIME
            
            for (int i = 0; i < allElements.Count; i++)
            {
                if (allElements[i] != null && i < originalPositions.Count)
                {
                    float phase = i * 0.3f;
                    float offsetY = Mathf.Sin(time + phase) * idleFloatAmount;
                    allElements[i].anchoredPosition = new Vector2(originalPositions[i].x, originalPositions[i].y + offsetY);
                }
            }
        }
        
        IEnumerator PlayShowAnimation()
        {
            isAnimating = true;
            Debug.Log("[GrapplingGame] PlayShowAnimation started, elementSlideDistance: " + elementSlideDistance);
            
            // Position all elements off-screen - FOR LANDSCAPE: slide from TOP/BOTTOM (Y-axis)
            for (int i = 0; i < allElements.Count; i++)
            {
                if (allElements[i] != null && i < originalPositions.Count)
                {
                    float direction = (i % 2 == 0) ? -1f : 1f;
                    Vector2 offscreenPos = new Vector2(
                        originalPositions[i].x,
                        originalPositions[i].y + (elementSlideDistance * direction)
                    );
                    // LANDSCAPE MODE: Slide vertically (Y-axis) instead of horizontally
                    allElements[i].anchoredPosition = offscreenPos;
                    allElements[i].localScale = originalScales[i];
                    Debug.Log("[GrapplingGame] " + allElements[i].name + " moved offscreen to: " + offscreenPos + " (original: " + originalPositions[i] + ")");
                }
            }
            
            // Start with panel invisible
            if (panelBackground != null)
            {
                Color startColor = panelBackground.color;
                startColor.a = 0f;
                panelBackground.color = startColor;
            }
            
            // Fade in background quickly - USE UNSCALED TIME
            float elapsed = 0f;
            while (elapsed < panelFadeDuration * 0.5f)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / (panelFadeDuration * 0.5f);
                if (panelBackground != null)
                {
                    Color newColor = panelBackground.color;
                    newColor.a = t;
                    panelBackground.color = newColor;
                }
                yield return null;
            }
            
            // Ensure background is fully visible
            if (panelBackground != null)
            {
                Color finalColor = panelBackground.color;
                finalColor.a = 1f;
                panelBackground.color = finalColor;
            }
            
            // Slide in all elements with staggered timing
            for (int i = 0; i < allElements.Count; i++)
            {
                if (allElements[i] != null && i < originalPositions.Count)
                {
                    float delay = i * 0.05f;
                    bool fromLeft = (i % 2 == 0);
                    StartCoroutine(SlideInElement(allElements[i], originalPositions[i], originalScales[i], delay, fromLeft));
                }
            }
            
            // Wait for longest animation to complete - USE UNSCALED TIME
            yield return new WaitForSecondsRealtime(elementSlideDuration + (allElements.Count * 0.05f));
            
            isAnimating = false;
        }
        
        IEnumerator SlideInElement(RectTransform element, Vector3 targetPos, Vector3 targetScale, float delay, bool fromLeft)
        {
            yield return new WaitForSecondsRealtime(delay);
            
            Debug.Log("[GrapplingGame] SlideInElement started for: " + element.name + " to position: " + targetPos);
            
            float direction = fromLeft ? -1f : 1f;
            // LANDSCAPE MODE: Slide vertically (Y-axis) instead of horizontally
            Vector3 startPos = targetPos + new Vector3(0, elementSlideDistance * direction, 0);
            element.anchoredPosition = startPos;
            element.localScale = targetScale;
            
            float elapsed = 0f;
            while (elapsed < elementSlideDuration)
            {
                elapsed += Time.unscaledDeltaTime; // USE UNSCALED TIME for animations when timeScale = 0
                float t = slideInCurve.Evaluate(elapsed / elementSlideDuration);
                
                float bounce = 0f;
                if (t > 0.9f)
                {
                    bounce = Mathf.Sin((t - 0.9f) * Mathf.PI * 10f) * 8f * (1f - t);
                }
                
                Vector3 pos = Vector3.Lerp(startPos, targetPos, t);
                // Apply bounce on Y-axis for landscape mode
                pos.y += bounce * direction;
                element.anchoredPosition = pos;
                
                yield return null;
            }
            
            element.anchoredPosition = targetPos;
            element.localScale = targetScale;
            Debug.Log("[GrapplingGame] SlideInElement completed for: " + element.name + " at final position: " + targetPos);
        }
        
        /// <summary>
        /// Check if an element name is in the excluded list
        /// </summary>
        private bool IsExcluded(string elementName)
        {
            if (excludedNames == null || excludedNames.Length == 0)
                return false;
            
            foreach (string excluded in excludedNames)
            {
                if (elementName.Equals(excluded, System.StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            
            return false;
        }
    }
}
