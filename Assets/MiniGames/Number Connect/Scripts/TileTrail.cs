using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;


namespace NumberConnectGame
{
public class TileTrail : MonoBehaviour
{
    private List<GameObject> trailObjects = new List<GameObject>();
    private List<float> trailTimers = new List<float>();
    private RectTransform tileRect;
    private Color trailColor = Color.white;
    private bool isActive = false;
    private Vector2 lastPosition;
    
    private float spawnInterval = 0.015f; // Spawn interval
    private float trailLifetime = 0.5f; // Trail lasts 0.5s (visible after drop)
    private float timer = 0f;
    private float minMovementThreshold = 1f; // Only spawn if tile moved enough
    
    private const int maxTrailPieces = 40; // Fewer pieces
    
    private static Transform trailContainer;

    private void Awake()
    {
        tileRect = GetComponent<RectTransform>();
        lastPosition = tileRect.anchoredPosition;
        
        // Create or find the trail container
        EnsureTrailContainer();
    }
    
    private void EnsureTrailContainer()
    {
        if (trailContainer != null) return;
        
        // Find the Canvas
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null) return;
        
        // Check if trail container already exists
        trailContainer = canvas.transform.Find("TrailContainer");
        
        if (trailContainer == null)
        {
            // Create the trail container
            GameObject containerObj = new GameObject("TrailContainer");
            containerObj.transform.SetParent(canvas.transform, false);
            
            RectTransform rectTransform = containerObj.AddComponent<RectTransform>();
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.sizeDelta = Vector2.zero;
            rectTransform.anchoredPosition = Vector2.zero;
            
            trailContainer = containerObj.transform;
            
            // Position it right BEFORE the GridArea/CurrentTilePos in the hierarchy
            // Find boardcoloums
            Transform boardcoloums = canvas.transform.Find("boardcoloums");
            if (boardcoloums != null)
            {
                // Place trail container right after boardcoloums
                int boardIndex = boardcoloums.GetSiblingIndex();
                trailContainer.SetSiblingIndex(boardIndex + 1);
            }
        }
    }

    private void Update()
    {
        // Update existing trail pieces (even when not active, to let them fade)
        for (int i = trailObjects.Count - 1; i >= 0; i--)
        {
            trailTimers[i] += Time.deltaTime;
            
            if (trailTimers[i] >= trailLifetime)
            {
                // Remove expired trail piece
                Destroy(trailObjects[i]);
                trailObjects.RemoveAt(i);
                trailTimers.RemoveAt(i);
            }
            else
            {
                // Fade out trail piece smoothly
                if (trailObjects[i] != null)
                {
                    Image img = trailObjects[i].GetComponent<Image>();
                    if (img != null)
                    {
                        float alpha = 1f - (trailTimers[i] / trailLifetime);
                        // Smooth exponential fade
                        alpha = Mathf.Pow(alpha, 0.5f);
                        Color col = trailColor;
                        col.a = alpha * 0.15f; // Much more transparent - max 15% opacity
                        img.color = col;
                    }
                }
            }
        }
        
        // Only spawn new trail pieces when active
        if (!isActive) return;
        
        // Check if tile has moved
        Vector2 currentPos = tileRect.anchoredPosition;
        float movement = Vector2.Distance(currentPos, lastPosition);
        
        // Only spawn trail if tile is actually moving
        if (movement > minMovementThreshold)
        {
            timer += Time.deltaTime;
            
            if (timer >= spawnInterval)
            {
                timer = 0f;
                SpawnTrailPiece();
                lastPosition = currentPos;
            }
        }
    }

    private void SpawnTrailPiece()
    {
        // Ensure trail container exists
        EnsureTrailContainer();
        if (trailContainer == null) return;
        
        // Limit number of trail pieces
        if (trailObjects.Count >= maxTrailPieces)
        {
            if (trailObjects[0] != null)
                Destroy(trailObjects[0]);
            trailObjects.RemoveAt(0);
            trailTimers.RemoveAt(0);
        }
        
        // Create new trail piece
        GameObject trailPiece = new GameObject("TrailPiece");
        
        // Parent to dedicated trail container
        trailPiece.transform.SetParent(trailContainer, false);
        
        RectTransform rectTrans = trailPiece.AddComponent<RectTransform>();
        
        // Get tile's world position and convert to canvas position
        Vector3 worldPos = tileRect.position;
        
        // Convert world position to trail container local position
        Vector2 localPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            trailContainer.GetComponent<RectTransform>(),
            RectTransformUtility.WorldToScreenPoint(null, worldPos),
            null,
            out localPos
        );
        
        rectTrans.anchoredPosition = localPos;
        rectTrans.sizeDelta = new Vector2(140f, 140f);
        rectTrans.localScale = Vector3.one;
        rectTrans.anchorMin = new Vector2(0.5f, 0.5f);
        rectTrans.anchorMax = new Vector2(0.5f, 0.5f);
        rectTrans.pivot = new Vector2(0.5f, 0.5f);
        
        Image img = trailPiece.AddComponent<Image>();
        img.color = trailColor;
        img.raycastTarget = false;
        
        // Create soft square sprite for trail (light effect)
        Texture2D tex = new Texture2D(128, 128);
        Color[] pixels = new Color[128 * 128];
        
        for (int y = 0; y < 128; y++)
        {
            for (int x = 0; x < 128; x++)
            {
                // Create soft square with rounded edges
                float dx = Mathf.Abs(x - 64f) / 64f;
                float dy = Mathf.Abs(y - 64f) / 64f;
                
                float dist = Mathf.Max(dx, dy);
                float alpha = Mathf.Clamp01(1f - Mathf.Pow(dist, 1.5f));
                alpha = Mathf.Pow(alpha, 0.8f);
                
                pixels[y * 128 + x] = new Color(1f, 1f, 1f, alpha);
            }
        }
        
        tex.SetPixels(pixels);
        tex.Apply();
        tex.filterMode = FilterMode.Bilinear;
        
        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, 128, 128), new Vector2(0.5f, 0.5f));
        img.sprite = sprite;
        
        trailObjects.Add(trailPiece);
        trailTimers.Add(0f);
    }

    public void SetTrailColor(Color color)
    {
        trailColor = color;
    }

    public void EnableTrail()
    {
        isActive = true;
        timer = 0f;
        lastPosition = tileRect.anchoredPosition;
    }

    public void DisableTrail()
    {
        isActive = false;
    }

    public void ClearTrail()
    {
        foreach (GameObject obj in trailObjects)
        {
            if (obj != null)
                Destroy(obj);
        }
        trailObjects.Clear();
        trailTimers.Clear();
    }

    private void OnDestroy()
    {
        ClearTrail();
    }
}
}
