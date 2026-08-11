namespace MiniGame_FlappyDragon
{
    using UnityEngine;
    using UnityEngine.UI;
    using System.Collections;
    using System.Collections.Generic;

    /// <summary>
    /// Adds slide-in animations to ALL elements in Game Over Panel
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
            Debug.Log("[FlappyDragon GameOverPanelAnimations] Panel enabled, starting animation");
            
            // Find references when panel becomes active
            if (panelBackground == null)
            {
                panelBackground = GetComponent<Image>();
                Debug.Log("[FlappyDragon GameOverPanelAnimations] Found background: " + (panelBackground != null));
            }
            
            // Find ALL child elements to animate (except excluded ones)
            if (allElements.Count == 0)
            {
                foreach (Transform child in transform)
                {
                    // Skip excluded elements
                    if (IsExcluded(child.name))
                    {
                        Debug.Log("[FlappyDragon GameOverPanelAnimations] Skipping excluded element: " + child.name);
                        continue;
                    }
                    
                    RectTransform rt = child.GetComponent<RectTransform>();
                    if (rt != null)
                    {
                        allElements.Add(rt);
                        Debug.Log("[FlappyDragon GameOverPanelAnimations] Added element to animate: " + child.name);
                    }
                }
            }
            
            if (!hasStoredPositions)
            {
                StoreOriginalPositions();
            }
            
            // Play animation when panel is enabled
            StopAllCoroutines(); // Stop any running animations
            StartCoroutine(PlayShowAnimation());
        }
        
        void StoreOriginalPositions()
        {
            if (allElements.Count > 0)
            {
                originalPositions.Clear();
                originalScales.Clear();
                
                foreach (RectTransform element in allElements)
                {
                    originalPositions.Add(new Vector3(element.anchoredPosition.x, element.anchoredPosition.y, 0));
                    originalScales.Add(element.localScale);
                }
                
                hasStoredPositions = true;
                Debug.Log("[FlappyDragon GameOverPanelAnimations] Stored " + allElements.Count + " element positions");
            }
            else
            {
                Debug.LogWarning("[FlappyDragon GameOverPanelAnimations] No elements found to store positions!");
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
            float time = Time.unscaledTime * idleFloatSpeed;
            
            for (int i = 0; i < allElements.Count; i++)
            {
                if (allElements[i] != null && i < originalPositions.Count)
                {
                    // Different phase for each element
                    float phase = i * 0.3f;
                    float offsetY = Mathf.Sin(time + phase) * idleFloatAmount;
                    allElements[i].anchoredPosition = new Vector2(originalPositions[i].x, originalPositions[i].y + offsetY);
                }
            }
        }
        
        IEnumerator PlayShowAnimation()
        {
            isAnimating = true;
            
            // Position all elements off-screen BEFORE showing
            for (int i = 0; i < allElements.Count; i++)
            {
                if (allElements[i] != null && i < originalPositions.Count)
                {
                    // Alternate between left and right
                    float direction = (i % 2 == 0) ? -1f : 1f;
                    allElements[i].anchoredPosition = new Vector2(
                        originalPositions[i].x + (elementSlideDistance * direction), 
                        originalPositions[i].y
                    );
                    allElements[i].localScale = originalScales[i];
                }
            }
            
            // Start with panel invisible
            if (panelBackground != null)
            {
                Color startColor = panelBackground.color;
                startColor.a = 0f;
                panelBackground.color = startColor;
            }
            
            // Fade in background quickly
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
                    float delay = i * 0.05f; // Stagger by 0.05 seconds each
                    bool fromLeft = (i % 2 == 0);
                    StartCoroutine(SlideInElement(allElements[i], originalPositions[i], originalScales[i], delay, fromLeft));
                }
            }
            
            // Wait for longest animation to complete
            yield return new WaitForSecondsRealtime(elementSlideDuration + (allElements.Count * 0.05f));
            
            isAnimating = false;
            Debug.Log("[FlappyDragon GameOverPanelAnimations] Animation complete");
        }
        
        IEnumerator SlideInElement(RectTransform element, Vector3 targetPos, Vector3 targetScale, float delay, bool fromLeft)
        {
            yield return new WaitForSecondsRealtime(delay);
            
            float direction = fromLeft ? -1f : 1f;
            Vector3 startPos = targetPos + new Vector3(elementSlideDistance * direction, 0, 0);
            element.anchoredPosition = startPos;
            element.localScale = targetScale;
            
            float elapsed = 0f;
            while (elapsed < elementSlideDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = slideInCurve.Evaluate(elapsed / elementSlideDuration);
                
                // Smaller, subtler bounce at the end
                float bounce = 0f;
                if (t > 0.9f)
                {
                    bounce = Mathf.Sin((t - 0.9f) * Mathf.PI * 10f) * 8f * (1f - t);
                }
                
                Vector3 pos = Vector3.Lerp(startPos, targetPos, t);
                pos.x += bounce * direction;
                element.anchoredPosition = pos;
                
                yield return null;
            }
            
            element.anchoredPosition = targetPos;
            element.localScale = targetScale;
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
