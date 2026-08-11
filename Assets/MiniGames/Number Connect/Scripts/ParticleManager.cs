using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

namespace NumberConnectGame
{
    public class ParticleManager : MonoBehaviour
    {
        public static ParticleManager Instance { get; private set; }
    
    [Header("Particle Settings")]
    public Transform particleContainer;
    private Canvas canvas;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        canvas = GetComponentInParent<Canvas>();
        
        // Create particle container if it doesn't exist
        if (particleContainer == null)
        {
            GameObject containerObj = new GameObject("ParticleContainer");
            containerObj.transform.SetParent(canvas.transform, false);
            
            RectTransform rectTransform = containerObj.AddComponent<RectTransform>();
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.sizeDelta = Vector2.zero;
            rectTransform.anchoredPosition = Vector2.zero;
            
            particleContainer = containerObj.transform;
            
            // Position it right after boardcoloums but before CurrentTilePos
            // So particles render above board but behind tiles
            Transform boardcoloums = canvas.transform.Find("boardcoloums");
            if (boardcoloums != null)
            {
                int boardIndex = boardcoloums.GetSiblingIndex();
                particleContainer.SetSiblingIndex(boardIndex + 1);
            }
            else
            {
                // Fallback: place in middle of hierarchy
                particleContainer.SetSiblingIndex(2);
            }
        }
    }
    
    // Tile drop particles - splash effect with dust
    public void PlayTileDropEffect(Vector3 worldPosition, int tileValue)
    {
        Color dustColor = new Color(1f, 1f, 1f, 0.9f); // White dust
        
        // Main impact burst - LOTS of dust
        CreateBurstParticles(worldPosition, dustColor, 40, 500f, 0.8f, 150f, true);
        
        // Ring expansion dust
        CreateRingEffect(worldPosition, dustColor, 20, 250f, 0.7f, true);
        
        // Small dust particles
        CreateDustCloud(worldPosition, dustColor, 60, 300f, 1.2f);
    }
    
    // Tile merge particles - explosive dust cloud with tile color
    public void PlayTileMergeEffect(Vector3 worldPosition, int fromValue, int toValue)
    {
        // Use the color of the NEW merged tile
        Color tileColor = GetColorForValue(toValue);
        
        // Intensity based on value - scales with tile progression
        float intensity = Mathf.Log(toValue, 2) / 14f; // 0-1 scale (2^14 = 16384)
        int dustCount = Mathf.RoundToInt(Mathf.Lerp(80, 150, intensity)); // MORE dust!
        int burstCount = Mathf.RoundToInt(Mathf.Lerp(50, 100, intensity));
        int debrisCount = Mathf.RoundToInt(Mathf.Lerp(40, 80, intensity));
        float speed = Mathf.Lerp(500f, 850f, intensity);
        
        // MASSIVE explosive burst with tile color
        CreateBurstParticles(worldPosition, tileColor, burstCount, speed, 1.2f, 180f, true);
        
        // TONS of dust clouds - main visual appeal
        CreateDustCloud(worldPosition, tileColor, dustCount, speed * 0.7f, 1.8f);
        
        // Secondary dust wave for extra depth
        CreateDustCloud(worldPosition, tileColor * 0.8f, dustCount / 2, speed * 0.5f, 2.2f);
        
        // Ring explosion for impact
        CreateRingEffect(worldPosition, tileColor, 35, speed * 0.65f, 1.2f, true);
        
        // Smaller debris with tile color
        CreateDebrisParticles(worldPosition, tileColor, debrisCount, speed * 0.85f, 1.5f);
        
        // Shimmer particles - tiny sparkles
        CreateShimmerParticles(worldPosition, tileColor, 60, speed * 1.2f, 1f);
        
        // Extra celebration for high values
        if (toValue >= 2048)
        {
            StartCoroutine(PlayFireworksSequence(worldPosition, tileColor));
        }
        
        // MASSIVE celebration for 16384
        if (toValue >= 16384)
        {
            StartCoroutine(PlayMegaFireworksSequence(worldPosition, tileColor));
        }
    }
    
    // Tile slide particles - dust trail
    public void PlayTileSlideEffect(Vector3 worldPosition, int tileValue)
    {
        Color dustColor = new Color(1f, 1f, 1f, 0.7f);
        
        // Small dust trail
        CreateBurstParticles(worldPosition, dustColor, 8, 150f, 0.5f, 50f, true);
    }
    
    // Tile drag particles - continuous dust
    public void PlayTileDragEffect(Vector3 worldPosition, int tileValue)
    {
        Color dustColor = new Color(1f, 1f, 1f, 0.6f);
        
        // Gentle dust particles following
        CreateBurstParticles(worldPosition, dustColor, 5, 120f, 0.6f, 40f, true);
    }
    
    // Spawn tile particles - appear effect with dust
    public void PlayTileSpawnEffect(Vector3 worldPosition, int tileValue)
    {
        Color dustColor = new Color(1f, 1f, 1f, 0.85f);
        
        // Pop-in dust effect
        CreateBurstParticles(worldPosition, dustColor, 35, 400f, 0.8f, 100f, true);
        CreateRingEffect(worldPosition, dustColor, 15, 200f, 0.6f, true);
    }
    
    // Achievement particles - massive celebration
    public void PlayAchievementEffect(Vector3 worldPosition)
    {
        Color dustColor = new Color(1f, 1f, 1f, 1f); // Pure white
        
        StartCoroutine(PlayAchievementSequence(worldPosition, dustColor));
    }
    
    // Create shimmer particles - tiny sparkles
    private void CreateShimmerParticles(Vector3 worldPosition, Color color, int count, float speed, float lifetime)
    {
        Vector2 localPos = WorldToCanvasPosition(worldPosition);
        
        for (int i = 0; i < count; i++)
        {
            float angle = Random.Range(0f, 360f);
            Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
            float particleSpeed = Random.Range(speed * 0.8f, speed * 1.3f);
            float size = Random.Range(5f, 12f); // Tiny sparkles
            
            CreateShimmerParticle(localPos, direction * particleSpeed, color, size, lifetime);
        }
    }
    
    // Shimmer particle - tiny twinkling sparkle
    private void CreateShimmerParticle(Vector2 position, Vector2 velocity, Color color, float size, float lifetime)
    {
        GameObject particle = new GameObject("Shimmer");
        particle.transform.SetParent(particleContainer, false);
        
        RectTransform rectTrans = particle.AddComponent<RectTransform>();
        rectTrans.anchoredPosition = position;
        rectTrans.sizeDelta = new Vector2(size, size);
        rectTrans.pivot = new Vector2(0.5f, 0.5f);
        
        Image img = particle.AddComponent<Image>();
        // Bright sparkle color
        img.color = Color.Lerp(color, Color.white, 0.6f);
        img.raycastTarget = false;
        
        // Create star-like sprite
        img.sprite = CreateStarSprite();
        
        StartCoroutine(AnimateShimmerParticle(rectTrans, img, velocity, lifetime));
    }
    
    // Shimmer animation - twinkling sparkle
    private IEnumerator AnimateShimmerParticle(RectTransform rectTrans, Image img, Vector2 velocity, float lifetime)
    {
        float elapsed = 0f;
        Vector2 position = rectTrans.anchoredPosition;
        Color originalColor = img.color;
        Vector2 currentVelocity = velocity;
        
        while (elapsed < lifetime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / lifetime;
            
            // Fast deceleration
            currentVelocity *= 0.88f;
            position += currentVelocity * Time.deltaTime;
            
            // Gentle float
            position.y -= 250f * t * Time.deltaTime;
            
            rectTrans.anchoredPosition = position;
            
            // Twinkle effect - pulsing alpha
            float twinkle = Mathf.Sin(elapsed * 15f) * 0.3f + 0.7f;
            Color color = originalColor;
            color.a = (1f - t) * twinkle;
            img.color = color;
            
            // Gentle scale pulse
            float scale = 1f + Mathf.Sin(elapsed * 20f) * 0.3f;
            rectTrans.localScale = Vector3.one * scale * (1f - t * 0.5f);
            
            // Spin
            rectTrans.Rotate(0, 0, 800f * Time.deltaTime);
            
            yield return null;
        }
        
        Destroy(rectTrans.gameObject);
    }
    
    // Create star sprite for shimmer
    private Sprite CreateStarSprite()
    {
        Texture2D tex = new Texture2D(32, 32);
        Color[] pixels = new Color[32 * 32];
        
        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                float dx = (x - 16f) / 16f;
                float dy = (y - 16f) / 16f;
                
                // Create 4-point star shape
                float distH = Mathf.Abs(dy); // Horizontal beam
                float distV = Mathf.Abs(dx); // Vertical beam
                float dist = Mathf.Min(distH, distV);
                
                float alpha = Mathf.Clamp01(1f - dist * 3f);
                alpha = Mathf.Pow(alpha, 1.5f);
                
                // Add center glow
                float centerDist = Mathf.Sqrt(dx * dx + dy * dy);
                float centerGlow = Mathf.Clamp01(1f - centerDist * 2f);
                alpha = Mathf.Max(alpha, centerGlow);
                
                pixels[y * 32 + x] = new Color(1f, 1f, 1f, alpha);
            }
        }
        
        tex.SetPixels(pixels);
        tex.Apply();
        tex.filterMode = FilterMode.Bilinear;
        return Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f));
    }
    
    // Mega fireworks for reaching 16384
    private IEnumerator PlayMegaFireworksSequence(Vector3 worldPosition, Color color)
    {
        // Triple wave of massive fireworks
        for (int wave = 0; wave < 3; wave++)
        {
            for (int i = 0; i < 12; i++)
            {
                Vector3 offset = new Vector3(Random.Range(-400f, 400f), Random.Range(-200f, 200f), 0f);
                CreateBurstParticles(worldPosition + offset, color, 80, 950f, 1.5f, 200f, true);
                CreateDustCloud(worldPosition + offset, color, 100, 750f, 1.8f);
                CreateShimmerParticles(worldPosition + offset, color, 80, 1000f, 1.5f);
            }
            yield return new WaitForSeconds(0.15f);
        }
    }
    
    // Create dust cloud - new effect for falling dust
    private void CreateDustCloud(Vector3 worldPosition, Color color, int count, float speed, float lifetime)
    {
        Vector2 localPos = WorldToCanvasPosition(worldPosition);
        
        for (int i = 0; i < count; i++)
        {
            float angle = Random.Range(0f, 360f);
            Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
            float particleSpeed = Random.Range(speed * 0.5f, speed);
            float size = Random.Range(12f, 28f); // Smaller dust particles
            
            CreateDustParticle(localPos, direction * particleSpeed, color, size, lifetime);
        }
    }
    
    // Create debris particles - chunky falling pieces
    private void CreateDebrisParticles(Vector3 worldPosition, Color color, int count, float speed, float lifetime)
    {
        Vector2 localPos = WorldToCanvasPosition(worldPosition);
        
        for (int i = 0; i < count; i++)
        {
            float angle = Random.Range(0f, 360f);
            Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
            float particleSpeed = Random.Range(speed * 0.6f, speed * 1.2f);
            float size = Random.Range(10f, 25f); // Smaller debris
            
            CreateDebrisParticle(localPos, direction * particleSpeed, color, size, lifetime);
        }
    }
    
    // Create burst particles
    private void CreateBurstParticles(Vector3 worldPosition, Color color, int count, float speed, float lifetime, float spread, bool isDust = false)
    {
        Vector2 localPos = WorldToCanvasPosition(worldPosition);
        
        for (int i = 0; i < count; i++)
        {
            float angle = Random.Range(0f, 360f);
            Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
            float particleSpeed = Random.Range(speed * 0.7f, speed);
            float size = Random.Range(15f, 35f); // Much smaller particles!
            
            if (isDust)
            {
                CreateDustParticle(localPos, direction * particleSpeed, color, size, lifetime);
            }
            else
            {
                CreateParticle(localPos, direction * particleSpeed, color, size, lifetime, spread);
            }
        }
    }
    
    // Create ring expansion effect
    private void CreateRingEffect(Vector3 worldPosition, Color color, int count, float speed, float lifetime, bool isDust = false)
    {
        Vector2 localPos = WorldToCanvasPosition(worldPosition);
        
        for (int i = 0; i < count; i++)
        {
            float angle = (360f / count) * i;
            Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
            float size = isDust ? Random.Range(20f, 40f) : 30f; // Smaller
            
            if (isDust)
            {
                CreateDustParticle(localPos, direction * speed, color, size, lifetime);
            }
            else
            {
                CreateParticle(localPos, direction * speed, color, size, lifetime, 0f);
            }
        }
    }
    
    // Individual particle creation
    private void CreateParticle(Vector2 position, Vector2 velocity, Color color, float size, float lifetime, float spread)
    {
        GameObject particle = new GameObject("Particle");
        particle.transform.SetParent(particleContainer, false);
        
        RectTransform rectTrans = particle.AddComponent<RectTransform>();
        rectTrans.anchoredPosition = position;
        rectTrans.sizeDelta = new Vector2(size, size);
        rectTrans.pivot = new Vector2(0.5f, 0.5f);
        
        Image img = particle.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        
        // Use dust sprite for all particles
        img.sprite = CreateDustSprite();
        
        StartCoroutine(AnimateParticle(rectTrans, img, velocity, lifetime, spread));
    }
    
    // Dust particle - white, falling, dissipating
    private void CreateDustParticle(Vector2 position, Vector2 velocity, Color color, float size, float lifetime)
    {
        GameObject particle = new GameObject("Dust");
        particle.transform.SetParent(particleContainer, false);
        
        RectTransform rectTrans = particle.AddComponent<RectTransform>();
        rectTrans.anchoredPosition = position;
        rectTrans.sizeDelta = new Vector2(size, size);
        rectTrans.pivot = new Vector2(0.5f, 0.5f);
        
        Image img = particle.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        
        // Create soft dust sprite
        img.sprite = CreateDustSprite();
        
        StartCoroutine(AnimateDustParticle(rectTrans, img, velocity, lifetime));
    }
    
    // Debris particle - chunky falling pieces
    private void CreateDebrisParticle(Vector2 position, Vector2 velocity, Color color, float size, float lifetime)
    {
        GameObject particle = new GameObject("Debris");
        particle.transform.SetParent(particleContainer, false);
        
        RectTransform rectTrans = particle.AddComponent<RectTransform>();
        rectTrans.anchoredPosition = position;
        rectTrans.sizeDelta = new Vector2(size, size * Random.Range(0.7f, 1.3f)); // Variable shape
        rectTrans.pivot = new Vector2(0.5f, 0.5f);
        rectTrans.rotation = Quaternion.Euler(0, 0, Random.Range(0f, 360f));
        
        Image img = particle.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        
        // Create square/rect sprite for debris
        img.sprite = CreateDebrisSprite();
        
        StartCoroutine(AnimateDebrisParticle(rectTrans, img, velocity, lifetime));
    }
    
    // Animation coroutines
    private IEnumerator AnimateParticle(RectTransform rectTrans, Image img, Vector2 velocity, float lifetime, float spread)
    {
        float elapsed = 0f;
        Vector2 position = rectTrans.anchoredPosition;
        Color originalColor = img.color;
        Vector2 currentVelocity = velocity;
        
        while (elapsed < lifetime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / lifetime;
            
            // Apply velocity with deceleration
            currentVelocity *= 0.95f;
            position += currentVelocity * Time.deltaTime;
            
            // Spread effect
            if (spread > 0f)
            {
                currentVelocity += new Vector2(Random.Range(-spread, spread), Random.Range(-spread, spread)) * Time.deltaTime;
            }
            
            // Gravity
            position.y -= 400f * t * Time.deltaTime;
            
            rectTrans.anchoredPosition = position;
            
            // Fade out
            Color color = originalColor;
            color.a = (1f - t) * originalColor.a;
            img.color = color;
            
            // Scale down
            float scale = 1f - (t * 0.5f);
            rectTrans.localScale = Vector3.one * scale;
            
            yield return null;
        }
        
        Destroy(rectTrans.gameObject);
    }
    
    // Dust animation - floaty, dissipating
    private IEnumerator AnimateDustParticle(RectTransform rectTrans, Image img, Vector2 velocity, float lifetime)
    {
        float elapsed = 0f;
        Vector2 position = rectTrans.anchoredPosition;
        Color originalColor = img.color;
        Vector2 currentVelocity = velocity;
        float rotationSpeed = Random.Range(-100f, 100f);
        
        while (elapsed < lifetime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / lifetime;
            
            // Deceleration - dust slows down quickly
            currentVelocity *= 0.92f;
            position += currentVelocity * Time.deltaTime;
            
            // Floating motion - slight drift
            position.x += Mathf.Sin(elapsed * 3f) * 30f * Time.deltaTime;
            
            // Heavy gravity for falling dust
            position.y -= 600f * (1f + t) * Time.deltaTime;
            
            rectTrans.anchoredPosition = position;
            
            // Fade out quickly at the end
            Color color = originalColor;
            color.a = Mathf.Pow(1f - t, 0.7f) * originalColor.a;
            img.color = color;
            
            // Shrink as it dissipates
            float scale = Mathf.Lerp(1f, 0.3f, t);
            rectTrans.localScale = Vector3.one * scale;
            
            // Slow rotation
            rectTrans.Rotate(0, 0, rotationSpeed * Time.deltaTime);
            
            yield return null;
        }
        
        Destroy(rectTrans.gameObject);
    }
    
    // Debris animation - chunky falling pieces
    private IEnumerator AnimateDebrisParticle(RectTransform rectTrans, Image img, Vector2 velocity, float lifetime)
    {
        float elapsed = 0f;
        Vector2 position = rectTrans.anchoredPosition;
        Color originalColor = img.color;
        Vector2 currentVelocity = velocity;
        float rotationSpeed = Random.Range(-300f, 300f);
        
        while (elapsed < lifetime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / lifetime;
            
            // Less deceleration - debris has momentum
            currentVelocity *= 0.96f;
            
            // Strong gravity
            currentVelocity.y -= 1200f * Time.deltaTime;
            
            position += currentVelocity * Time.deltaTime;
            rectTrans.anchoredPosition = position;
            
            // Fade out
            Color color = originalColor;
            color.a = (1f - t) * originalColor.a;
            img.color = color;
            
            // Tumble rotation
            rectTrans.Rotate(0, 0, rotationSpeed * Time.deltaTime);
            
            yield return null;
        }
        
        Destroy(rectTrans.gameObject);
    }
    
    private IEnumerator PlayFireworksSequence(Vector3 worldPosition, Color color)
    {
        for (int i = 0; i < 8; i++) // More waves
        {
            Vector3 offset = new Vector3(Random.Range(-300f, 300f), Random.Range(-150f, 150f), 0f);
            CreateBurstParticles(worldPosition + offset, color, 50, 800f, 1f, 150f, true);
            CreateDustCloud(worldPosition + offset, color, 40, 600f, 1.2f);
            yield return new WaitForSeconds(0.08f);
        }
    }
    
    private IEnumerator PlayAchievementSequence(Vector3 worldPosition, Color color)
    {
        // Multiple massive waves of celebration with more dust and sparkles
        for (int wave = 0; wave < 7; wave++)
        {
            CreateBurstParticles(worldPosition, color, 100, 800f, 2f, 220f, true);
            CreateDustCloud(worldPosition, color, 150, 900f, 2.2f);
            CreateDebrisParticles(worldPosition, color, 80, 750f, 1.8f);
            CreateShimmerParticles(worldPosition, color, 100, 1000f, 1.8f);
            
            // Secondary color burst
            Color secondaryColor = Color.Lerp(color, Color.white, 0.3f);
            CreateDustCloud(worldPosition, secondaryColor, 100, 700f, 2f);
            
            yield return new WaitForSeconds(0.1f);
        }
    }
    
    // Sprite creation helpers
    // Dust sprite - very soft, smooth, round cloud-like
    private Sprite CreateDustSprite()
    {
        Texture2D tex = new Texture2D(64, 64);
        Color[] pixels = new Color[64 * 64];
        
        for (int y = 0; y < 64; y++)
        {
            for (int x = 0; x < 64; x++)
            {
                float dx = (x - 32f) / 32f;
                float dy = (y - 32f) / 32f;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                
                // Very soft falloff for smooth round dust
                float alpha = Mathf.Clamp01(1f - dist);
                alpha = Mathf.Pow(alpha, 3f); // Much softer, rounder edges
                
                pixels[y * 64 + x] = new Color(1f, 1f, 1f, alpha);
            }
        }
        
        tex.SetPixels(pixels);
        tex.Apply();
        tex.filterMode = FilterMode.Bilinear;
        return Sprite.Create(tex, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f));
    }
    
    // Debris sprite - smooth rounded
    private Sprite CreateDebrisSprite()
    {
        Texture2D tex = new Texture2D(32, 32);
        Color[] pixels = new Color[32 * 32];
        
        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                // Create smooth circle instead of square
                float dx = (x - 16f) / 16f;
                float dy = (y - 16f) / 16f;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = Mathf.Clamp01(1f - dist);
                alpha = Mathf.Pow(alpha, 2f); // Smooth round edges
                
                pixels[y * 32 + x] = new Color(1f, 1f, 1f, alpha);
            }
        }
        
        tex.SetPixels(pixels);
        tex.Apply();
        tex.filterMode = FilterMode.Bilinear;
        return Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f));
    }
    
    private Vector2 WorldToCanvasPosition(Vector3 worldPosition)
    {
        RectTransform canvasRect = canvas.GetComponent<RectTransform>();
        Vector2 localPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            RectTransformUtility.WorldToScreenPoint(null, worldPosition),
            null,
            out localPos
        );
        return localPos;
    }
    
    private Color GetColorForValue(int value)
    {
        // Colors matched exactly from your NUMBER MERGE tile sprites
        switch (value)
        {
            case 2: return new Color(0.95f, 0.45f, 0.2f, 1f);    // Orange-red
            case 4: return new Color(0.4f, 0.7f, 0.85f, 1f);     // Light blue
            case 8: return new Color(0.95f, 0.6f, 0.1f, 1f);     // Bright orange
            case 16: return new Color(0.65f, 0.85f, 0.2f, 1f);   // Lime green
            case 32: return new Color(0.15f, 0.75f, 0.95f, 1f);  // Cyan/turquoise
            case 64: return new Color(0.95f, 0.85f, 0.15f, 1f);  // Yellow/gold
            case 128: return new Color(0.95f, 0.4f, 0.65f, 1f);  // Pink/magenta
            case 256: return new Color(0.7f, 0.7f, 0.8f, 1f);    // Light purple/gray
            case 512: return new Color(0.55f, 0.35f, 0.75f, 1f); // Purple
            case 1024: return new Color(0.45f, 0.8f, 0.85f, 1f); // Light cyan
            case 2048: return new Color(0.3f, 0.85f, 0.5f, 1f);  // Mint green
            case 4096: return new Color(0.35f, 0.5f, 0.85f, 1f); // Blue
            case 8192: return new Color(0.9f, 0.35f, 0.6f, 1f);  // Hot pink
            case 16384: return new Color(0.95f, 0.75f, 0.2f, 1f);// Golden yellow
            default: return new Color(1f, 1f, 1f, 1f); // White fallback
        }
    }
}
}