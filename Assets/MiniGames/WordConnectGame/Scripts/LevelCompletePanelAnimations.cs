using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

namespace MiniGame_WordConnect
{
    /// <summary>
    /// Adds slide-in animations to ALL elements in Level Complete Panel
    /// Animates background, text, buttons, and all child elements
    /// </summary>
    public class LevelCompletePanelAnimations : MonoBehaviour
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
        
        [Header("Auto-Find References (leave empty to auto-detect)")]
        public GameObject panel; // Reference to the actual panel child that should be shown
        
        private Image panelBackground;
        private List<RectTransform> allElements = new List<RectTransform>();
        private List<Vector3> originalPositions = new List<Vector3>();
        private List<Vector3> originalScales = new List<Vector3>();
        private bool isAnimating = false;
        private bool hasStoredPositions = false;
        
        void Start()
        {
            FindReferences();
            StoreOriginalPositions();
        }
        
        void FindReferences()
        {
            // Get the panel reference from LevelCompletePanel script
            LevelCompletePanel levelCompletePanelScript = GetComponent<LevelCompletePanel>();
            if (levelCompletePanelScript != null && panel == null)
            {
                // Use reflection to get the panel field
                var panelField = typeof(LevelCompletePanel).GetField("panel", 
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (panelField != null)
                {
                    panel = (GameObject)panelField.GetValue(levelCompletePanelScript);
                    Debug.Log("[LevelCompletePanelAnimations] Got panel from LevelCompletePanel: " + (panel != null ? panel.name : "null"));
                }
            }
            
            // If still null, try to find it by name
            if (panel == null)
            {
                foreach (Transform child in transform)
                {
                    if (child.name.ToLower().Contains("level") && child.name.ToLower().Contains("complete"))
                    {
                        panel = child.gameObject;
                        Debug.Log("[LevelCompletePanelAnimations] Found panel by name: " + panel.name);
                        break;
                    }
                }
            }
            
            // Background is on the panel GameObject
            if (panel != null)
            {
                panelBackground = panel.GetComponent<Image>();
            }
            
            // Find ALL child elements to animate (children of THIS container)
            allElements.Clear();
            foreach (Transform child in transform)
            {
                RectTransform rt = child.GetComponent<RectTransform>();
                if (rt != null)
                {
                    allElements.Add(rt);
                    Debug.Log("[LevelCompletePanelAnimations] Added element to animate: " + child.name);
                }
            }
            
            Debug.Log("[LevelCompletePanelAnimations] Found " + allElements.Count + " elements to animate");
        }
        
        void StoreOriginalPositions()
        {
            if (allElements.Count > 0 && !hasStoredPositions)
            {
                originalPositions.Clear();
                originalScales.Clear();
                
                foreach (RectTransform element in allElements)
                {
                    originalPositions.Add(new Vector3(element.anchoredPosition.x, element.anchoredPosition.y, 0));
                    originalScales.Add(element.localScale);
                }
                
                hasStoredPositions = true;
                Debug.Log("[LevelCompletePanelAnimations] Stored " + allElements.Count + " element positions");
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
            float time = Time.time * idleFloatSpeed;
            
            for (int i = 0; i < allElements.Count; i++)
            {
                if (allElements[i] != null && i < originalPositions.Count)
                {
                    // Different phase for each element for variety
                    float phase = i * 0.3f;
                    float offsetY = Mathf.Sin(time + phase) * idleFloatAmount;
                    allElements[i].anchoredPosition = new Vector2(originalPositions[i].x, originalPositions[i].y + offsetY);
                }
            }
        }
        
        public void ShowPanelAnimated()
        {
            Debug.Log("[LevelCompletePanelAnimations] ShowPanelAnimated called");
            
            // Ensure references are found
            if (panel == null || allElements.Count == 0)
            {
                FindReferences();
            }
            
            if (!hasStoredPositions)
            {
                StoreOriginalPositions();
            }
            
            if (panel != null)
            {
                // Position all elements off-screen BEFORE showing
                for (int i = 0; i < allElements.Count; i++)
                {
                    if (allElements[i] != null && i < originalPositions.Count)
                    {
                        // Alternate between left and right
                        float direction = (i % 2 == 0) ? 1f : -1f;
                        allElements[i].anchoredPosition = new Vector2(
                            originalPositions[i].x + (elementSlideDistance * direction), 
                            originalPositions[i].y
                        );
                        allElements[i].localScale = originalScales[i];
                    }
                }
                
                // Activate the panel child GameObject
                panel.SetActive(true);
                
                StartCoroutine(PlayShowAnimation());
            }
            else
            {
                Debug.LogError("[LevelCompletePanelAnimations] Panel is null! Cannot animate.");
            }
        }
        
        IEnumerator PlayShowAnimation()
        {
            isAnimating = true;
            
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
                elapsed += Time.deltaTime;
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
            List<Coroutine> slideCoroutines = new List<Coroutine>();
            for (int i = 0; i < allElements.Count; i++)
            {
                if (allElements[i] != null && i < originalPositions.Count)
                {
                    float delay = i * 0.05f; // Stagger by 0.05 seconds each
                    bool fromRight = (i % 2 == 0);
                    slideCoroutines.Add(StartCoroutine(SlideInElement(allElements[i], originalPositions[i], originalScales[i], delay, fromRight)));
                }
            }
            
            // Wait for longest animation to complete
            yield return new WaitForSeconds(elementSlideDuration + (allElements.Count * 0.05f));
            
            isAnimating = false;
            Debug.Log("[LevelCompletePanelAnimations] Animation complete");
        }
        
        IEnumerator SlideInElement(RectTransform element, Vector3 targetPos, Vector3 targetScale, float delay, bool fromRight)
        {
            yield return new WaitForSeconds(delay);
            
            float direction = fromRight ? 1f : -1f;
            Vector3 startPos = targetPos + new Vector3(elementSlideDistance * direction, 0, 0);
            element.anchoredPosition = startPos;
            element.localScale = targetScale;
            
            float elapsed = 0f;
            while (elapsed < elementSlideDuration)
            {
                elapsed += Time.deltaTime;
                float t = slideInCurve.Evaluate(elapsed / elementSlideDuration);
                
                // Smaller, subtler bounce at the end
                float bounce = 0f;
                if (t > 0.9f)
                {
                    bounce = Mathf.Sin((t - 0.9f) * Mathf.PI * 10f) * 8f * (1f - t);
                }
                
                Vector3 pos = Vector3.Lerp(startPos, targetPos, t);
                pos.x -= bounce * direction;
                element.anchoredPosition = pos;
                
                yield return null;
            }
            
            element.anchoredPosition = targetPos;
            element.localScale = targetScale;
        }
    }
}
