using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Creates particle effects for UI interactions
/// </summary>
public class UIParticleEffects : MonoBehaviour
{
    [Header("Sparkle Settings")]
    public GameObject sparklePrefab;
    public int sparkleCount = 8;
    public float sparkleSpeed = 200f;
    public float sparkleLifetime = 0.5f;
    public Color sparkleColor = new Color(1f, 0.9f, 0.3f);
    
    [Header("Settings Button")]
    public Transform canvas;
    
    private List<GameObject> particlePool = new List<GameObject>();
    
    void Start()
    {
        if (canvas == null)
        {
            Canvas c = FindObjectOfType<Canvas>();
            if (c != null) canvas = c.transform;
        }
        
        // Create particle pool
        CreateParticlePool();
    }
    
    void CreateParticlePool()
    {
        for (int i = 0; i < 30; i++)
        {
            GameObject particle = CreateSparkleParticle();
            particle.SetActive(false);
            particlePool.Add(particle);
        }
    }
    
    GameObject CreateSparkleParticle()
    {
        GameObject sparkle = new GameObject("Sparkle");
        sparkle.transform.SetParent(canvas, false);
        
        RectTransform rect = sparkle.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(20, 20);
        
        Image image = sparkle.AddComponent<Image>();
        
        // Create a simple circle sprite
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        image.sprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
        image.color = sparkleColor;
        
        return sparkle;
    }
    
    /// <summary>
    /// Spawn sparkles at a UI position
    /// </summary>
    public void SpawnSparkles(Vector3 position)
    {
        for (int i = 0; i < sparkleCount; i++)
        {
            GameObject particle = GetPooledParticle();
            if (particle != null)
            {
                particle.SetActive(true);
                RectTransform rect = particle.GetComponent<RectTransform>();
                rect.position = position;
                
                float angle = (360f / sparkleCount) * i + Random.Range(-10f, 10f);
                Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
                
                StartCoroutine(AnimateSparkle(rect, direction));
            }
        }
    }
    
    GameObject GetPooledParticle()
    {
        foreach (GameObject particle in particlePool)
        {
            if (!particle.activeInHierarchy)
                return particle;
        }
        
        // Create new if pool exhausted
        GameObject newParticle = CreateSparkleParticle();
        newParticle.SetActive(false);
        particlePool.Add(newParticle);
        return newParticle;
    }
    
    IEnumerator AnimateSparkle(RectTransform rect, Vector2 direction)
    {
        float elapsed = 0f;
        Vector3 startPos = rect.position;
        Image image = rect.GetComponent<Image>();
        Color startColor = sparkleColor;
        
        while (elapsed < sparkleLifetime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / sparkleLifetime;
            
            // Move outward
            rect.position = startPos + (Vector3)(direction * sparkleSpeed * elapsed);
            
            // Fade out
            if (image != null)
            {
                Color col = startColor;
                col.a = 1f - t;
                image.color = col;
            }
            
            // Scale down
            rect.localScale = Vector3.one * (1f - t * 0.5f);
            
            yield return null;
        }
        
        rect.gameObject.SetActive(false);
    }
    
    /// <summary>
    /// Call this when clicking a button
    /// </summary>
    public void OnButtonClick(Transform button)
    {
        if (button != null)
        {
            SpawnSparkles(button.position);
        }
    }
}
