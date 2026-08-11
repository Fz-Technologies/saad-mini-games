using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace BallPaintGame
{
    /// <summary>
    /// Creates a trail effect using UI Images for Canvas-based games
    /// </summary>
    public class UITrailEffect : MonoBehaviour
    {
        [Header("Trail Settings")]
        public int trailLength = 10;
        public float minDistance = 20f;
        public float fadeSpeed = 3f;
        public float startWidth = 50f;
        public float endWidth = 10f;
        public bool renderAboveTiles = true; // New: Force trail above tiles
        
        [Header("References")]
        public Transform canvasTransform;
        public Transform trailContainer; // Dedicated container for trail segments
        public GameObject trailPrefab;
        
        private List<TrailSegment> segments = new List<TrailSegment>();
        private Vector3 lastPosition;
        private Color trailColor = Color.white;
        private bool isEnabled = true;
        
        private class TrailSegment
        {
            public GameObject obj;
            public Image image;
            public RectTransform rectTransform;
            public float lifetime;
            public int index;
        }
        
        private void Start()
        {
            if (canvasTransform == null)
            {
                Canvas canvas = GetComponentInParent<Canvas>();
                if (canvas != null)
                    canvasTransform = canvas.transform;
            }
            
            // Create or find trail container
            if (trailContainer == null && canvasTransform != null)
            {
                // Look for existing TrailContainer
                Transform existing = canvasTransform.Find("TrailContainer");
                if (existing != null)
                {
                    trailContainer = existing;
                    
                    // Ensure it has Canvas component with sorting override
                    Canvas existingCanvas = existing.GetComponent<Canvas>();
                    if (existingCanvas == null)
                    {
                        existingCanvas = existing.gameObject.AddComponent<Canvas>();
                        existingCanvas.overrideSorting = true;
                        existingCanvas.sortingOrder = 999;
                        existing.gameObject.AddComponent<UnityEngine.UI.GraphicRaycaster>();
                    }
                }
                else
                {
                    // Create new TrailContainer
                    GameObject containerObj = new GameObject("TrailContainer");
                    RectTransform rect = containerObj.AddComponent<RectTransform>();
                    rect.SetParent(canvasTransform, false);
                    
                    // Stretch to fill canvas
                    rect.anchorMin = Vector2.zero;
                    rect.anchorMax = Vector2.one;
                    rect.sizeDelta = Vector2.zero;
                    rect.anchoredPosition = Vector2.zero;
                    
                    // Set as LAST sibling to render on top of everything
                    rect.SetAsLastSibling();
                    
                    // ADD CANVAS WITH SORTING OVERRIDE TO CONTAINER
                    Canvas containerCanvas = containerObj.AddComponent<Canvas>();
                    containerCanvas.overrideSorting = true;
                    containerCanvas.sortingOrder = 999; // Very high - above everything
                    
                    // Add GraphicRaycaster to ensure proper rendering
                    containerObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();
                    
                    trailContainer = rect;
                }
            }
            
            lastPosition = transform.position;
            
            // Create trail prefab if not assigned
            if (trailPrefab == null)
            {
                CreateTrailPrefab();
            }
        }
        
        private void CreateTrailPrefab()
        {
            // Create prefab GameObject
            trailPrefab = new GameObject("TrailSegmentPrefab");
            RectTransform rect = trailPrefab.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(startWidth, startWidth);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            
            Image img = trailPrefab.AddComponent<Image>();
            img.raycastTarget = false;
            
            // Use Unity's built-in white sprite
            img.sprite = Resources.Load<Sprite>("UI/Skin/UISprite");
            
            // If that doesn't exist, create a simple white texture
            if (img.sprite == null)
            {
                Texture2D tex = new Texture2D(1, 1);
                tex.SetPixel(0, 0, Color.white);
                tex.Apply();
                Sprite sprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 100f);
                img.sprite = sprite;
            }
            
            // Set to simple filled type
            img.type = UnityEngine.UI.Image.Type.Simple;
            img.color = Color.white;
            
            trailPrefab.SetActive(false);
        }
        
        private void Update()
        {
            if (!isEnabled) return;
            
            // Check if we've moved enough to create a new segment
            float distance = Vector3.Distance(transform.position, lastPosition);
            
            if (distance >= minDistance)
            {
                CreateSegment();
                lastPosition = transform.position;
            }
            
            // Update existing segments
            UpdateSegments();
        }
        
        private void CreateSegment()
        {
            Transform parent = trailContainer != null ? trailContainer : canvasTransform;
            if (parent == null) return;
            
            GameObject segmentObj = Instantiate(trailPrefab, parent);
            segmentObj.SetActive(true);
            segmentObj.name = "TrailSegment";
            
            RectTransform rect = segmentObj.GetComponent<RectTransform>();
            Image img = segmentObj.GetComponent<Image>();
            
            // Position at current ball position (world position)
            rect.position = transform.position;
            
            // Set color with full opacity
            img.color = new Color(trailColor.r, trailColor.g, trailColor.b, 1.0f);
            
            // Disable raycast
            img.raycastTarget = false;
            
            // Add to list
            TrailSegment segment = new TrailSegment
            {
                obj = segmentObj,
                image = img,
                rectTransform = rect,
                lifetime = 1f,
                index = segments.Count
            };
            
            segments.Add(segment);
            
            // Remove old segments if too many
            while (segments.Count > trailLength)
            {
                if (segments[0].obj != null)
                    Destroy(segments[0].obj);
                segments.RemoveAt(0);
            }
        }
        
        private void UpdateSegments()
        {
            for (int i = segments.Count - 1; i >= 0; i--)
            {
                TrailSegment segment = segments[i];
                
                // Fade out over time
                segment.lifetime -= Time.deltaTime * fadeSpeed;
                
                if (segment.lifetime <= 0f)
                {
                    if (segment.obj != null)
                        Destroy(segment.obj);
                    segments.RemoveAt(i);
                }
                else
                {
                    // Update alpha and size
                    float alpha = Mathf.Clamp01(segment.lifetime);
                    segment.image.color = new Color(trailColor.r, trailColor.g, trailColor.b, alpha);
                    
                    // Interpolate size from start to end
                    float t = 1f - segment.lifetime;
                    float size = Mathf.Lerp(startWidth, endWidth, t);
                    segment.rectTransform.sizeDelta = new Vector2(size, size);
                }
            }
        }
        
        public void SetTrailColor(Color color)
        {
            // Force bright red for testing if color is black/transparent
            if (color.r == 0 && color.g == 0 && color.b == 0)
            {
                trailColor = Color.red;
            }
            else
            {
                trailColor = color;
            }
        }
        
        public void SetEnabled(bool enabled)
        {
            isEnabled = enabled;
        }
        
        public void ClearTrail()
        {
            foreach (var segment in segments)
            {
                if (segment.obj != null)
                    Destroy(segment.obj);
            }
            segments.Clear();
            lastPosition = transform.position;
        }
        
        private void OnDisable()
        {
            ClearTrail();
        }
    }
}
