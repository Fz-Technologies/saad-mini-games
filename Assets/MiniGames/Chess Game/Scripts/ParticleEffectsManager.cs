namespace MiniGame_Chess
{
    using UnityEngine;
    using System.Collections;

    /// <summary>
    /// Manages all particle effects and visual juice for the chess game
    /// </summary>
    public class ParticleEffectsManager : MonoBehaviour
    {

    /// <summary>
    /// Play move effect - subtle glow and particles
    /// </summary>
    public void PlayMoveEffect(Vector3 fromPosition, Vector3 toPosition)
    {
        // Trail effect from source to destination
        StartCoroutine(CreateMoveTrail(fromPosition, toPosition));
        
        // Landing particles at destination - SIGNIFICANTLY INCREASED
        CreateLandingParticles(toPosition, new Color(0.8f, 0.9f, 1f, 1f), 40);
        
        // Subtle glow pulse at destination - BIGGER
        CreateGlowPulse(toPosition, new Color(0.7f, 0.85f, 1f, 0.8f), 0.8f);
        
        // Add impact ring for more juice
        CreateImpactRing(toPosition, new Color(0.7f, 0.85f, 1f, 0.6f), 0.5f);
        
        // Add sparkles
        CreateSparks(toPosition, new Color(0.9f, 0.95f, 1f, 1f), 15);
    }

    /// <summary>
    /// Play capture effect - explosive and impactful
    /// </summary>
    public void PlayCaptureEffect(Vector3 position, PieceColor capturedColor)
    {
        Color particleColor = capturedColor == PieceColor.White 
            ? new Color(1f, 0.95f, 0.85f, 1f) 
            : new Color(0.3f, 0.25f, 0.2f, 1f);
        
        // MASSIVE explosion burst - TRIPLED
        CreateExplosionParticles(position, particleColor, 90);
        
        // Multiple impact rings for more juice
        CreateImpactRing(position, new Color(1f, 0.5f, 0.2f, 0.9f), 1.0f);
        CreateImpactRing(position, new Color(1f, 0.6f, 0.3f, 0.7f), 0.8f);
        
        // Shockwave effect - BIGGER
        CreateShockwave(position, new Color(1f, 0.7f, 0.3f, 0.7f));
        
        // TONS of sparks - DOUBLED
        CreateSparks(position, new Color(1f, 0.8f, 0.4f, 1f), 50);
        
        // Additional burst particles
        CreateExplosionParticles(position, new Color(1f, 0.7f, 0.3f, 1f), 40);
        
        // Glow pulse
        CreateGlowPulse(position, new Color(1f, 0.5f, 0.2f, 0.9f), 1.2f);
        
        // STRONGER screen shake
        StartCoroutine(ScreenShake(0.15f, 0.12f));
        
        // Screen flash for impact
        StartCoroutine(ScreenFlash(new Color(1f, 0.7f, 0.3f, 0.2f), 0.15f));
    }

    /// <summary>
    /// Play castling effect - synchronized dual movement
    /// </summary>
    public void PlayCastlingEffect(Vector3 kingFrom, Vector3 kingTo, Vector3 rookFrom, Vector3 rookTo)
    {
        // King trail
        StartCoroutine(CreateMoveTrail(kingFrom, kingTo));
        CreateGlowPulse(kingTo, new Color(1f, 0.9f, 0.3f, 0.7f), 0.5f);
        
        // Rook trail
        StartCoroutine(CreateMoveTrail(rookFrom, rookTo));
        CreateGlowPulse(rookTo, new Color(1f, 0.9f, 0.3f, 0.7f), 0.5f);
        
        // Connection line between pieces
        StartCoroutine(CreateConnectionLine(kingTo, rookTo, new Color(1f, 0.9f, 0.3f, 0.6f)));
        
        // Special castling particles
        CreateCastlingParticles(kingTo, rookTo);
    }

    /// <summary>
    /// Play check effect - warning and danger
    /// </summary>
    public void PlayCheckEffect(Vector3 kingPosition)
    {
        // Pulsing danger ring - MORE RINGS
        StartCoroutine(CreatePulsingDangerRing(kingPosition));
        
        // TONS of warning particles - TRIPLED
        CreateWarningParticles(kingPosition, new Color(1f, 0.3f, 0.2f, 1f), 75);
        
        // Danger glow - BIGGER AND BRIGHTER
        CreateGlowPulse(kingPosition, new Color(1f, 0.2f, 0.1f, 1.0f), 1.0f);
        
        // Additional explosion effect
        CreateExplosionParticles(kingPosition, new Color(1f, 0.2f, 0.1f, 0.8f), 40);
        
        // Multiple shockwaves
        CreateShockwave(kingPosition, new Color(1f, 0.3f, 0.2f, 0.7f));
        StartCoroutine(DelayedShockwave(kingPosition, 0.1f));
        
        // Screen shake for impact
        StartCoroutine(ScreenShake(0.2f, 0.1f));
        
        // STRONGER screen flash
        StartCoroutine(ScreenFlash(new Color(1f, 0.3f, 0.2f, 0.25f), 0.25f));
    }
    
    private IEnumerator DelayedShockwave(Vector3 position, float delay)
    {
        yield return new WaitForSeconds(delay);
        CreateShockwave(position, new Color(1f, 0.4f, 0.3f, 0.6f));
    }

    /// <summary>
    /// Play checkmate effect - dramatic finale
    /// </summary>
    public void PlayCheckmateEffect(Vector3 kingPosition, PieceColor loserColor)
    {
        // ABSOLUTELY MASSIVE explosion - QUADRUPLED
        CreateExplosionParticles(kingPosition, new Color(1f, 0.2f, 0.1f, 1f), 150);
        
        // Additional colored explosions
        CreateExplosionParticles(kingPosition, new Color(1f, 0.5f, 0.2f, 1f), 100);
        CreateExplosionParticles(kingPosition, new Color(1f, 0.8f, 0.3f, 1f), 80);
        
        // Multiple impact rings - MORE RINGS
        StartCoroutine(CreateMultipleImpactRings(kingPosition));
        
        // Victory/defeat particles - DOUBLED
        Color effectColor = loserColor == PieceColor.White 
            ? new Color(0.2f, 0.2f, 0.3f, 1f) 
            : new Color(1f, 0.9f, 0.7f, 1f);
        CreateVictoryParticles(kingPosition, effectColor);
        
        // TONS of sparks
        CreateSparks(kingPosition, new Color(1f, 0.9f, 0.5f, 1f), 80);
        
        // Multiple shockwaves
        CreateShockwave(kingPosition, new Color(1f, 0.5f, 0.3f, 0.9f));
        StartCoroutine(DelayedShockwave(kingPosition, 0.15f));
        StartCoroutine(DelayedShockwave(kingPosition, 0.3f));
        
        // MASSIVE glow pulse
        CreateGlowPulse(kingPosition, new Color(1f, 0.3f, 0.2f, 1f), 2.0f);
        
        // DRAMATIC screen shake - MUCH STRONGER
        StartCoroutine(ScreenShake(0.6f, 0.25f));
        
        // BRIGHT screen flash
        StartCoroutine(ScreenFlash(new Color(1f, 1f, 1f, 0.5f), 0.4f));
        
        // Confetti or falling particles - MORE
        StartCoroutine(CreateFallingParticles(effectColor));
        
        // Additional upward beams
        StartCoroutine(CreateUpwardBeam(kingPosition, new Color(1f, 0.3f, 0.2f, 0.8f)));
        StartCoroutine(CreateUpwardBeam(kingPosition + Vector3.left * 0.3f, new Color(1f, 0.5f, 0.3f, 0.7f)));
        StartCoroutine(CreateUpwardBeam(kingPosition + Vector3.right * 0.3f, new Color(1f, 0.5f, 0.3f, 0.7f)));
    }

    /// <summary>
    /// Play piece selection effect
    /// </summary>
    public void PlaySelectionEffect(Vector3 position, PieceColor pieceColor)
    {
        Color glowColor = pieceColor == PieceColor.White 
            ? new Color(0.9f, 0.95f, 1f, 0.9f) 
            : new Color(0.4f, 0.35f, 0.3f, 0.9f);
        
        // BIGGER glow pulse
        CreateGlowPulse(position, glowColor, 0.6f);
        
        // Selection ring
        CreateSelectionRing(position, glowColor);
        
        // Add particles for more juice
        CreateLandingParticles(position, glowColor, 20);
        
        // Add sparkles
        CreateSparks(position, glowColor, 10);
    }

    /// <summary>
    /// Play promotion effect
    /// </summary>
    public void PlayPromotionEffect(Vector3 position, PieceColor pieceColor)
    {
        Color effectColor = pieceColor == PieceColor.White 
            ? new Color(1f, 0.95f, 0.7f, 1f) 
            : new Color(0.5f, 0.4f, 0.3f, 1f);
        
        // MASSIVE transformation burst - DOUBLED
        CreateExplosionParticles(position, effectColor, 80);
        
        // Additional burst
        CreateExplosionParticles(position, new Color(1f, 0.9f, 0.5f, 1f), 60);
        
        // Multiple upward beams
        StartCoroutine(CreateUpwardBeam(position, effectColor));
        StartCoroutine(CreateUpwardBeam(position + Vector3.left * 0.2f, effectColor));
        StartCoroutine(CreateUpwardBeam(position + Vector3.right * 0.2f, effectColor));
        
        // TONS of sparkles - TRIPLED
        CreateSparks(position, new Color(1f, 0.9f, 0.5f, 1f), 90);
        
        // Multiple glow pulses
        CreateGlowPulse(position, effectColor, 1.2f);
        CreateGlowPulse(position, new Color(1f, 0.9f, 0.5f, 0.8f), 0.9f);
        
        // Impact rings
        CreateImpactRing(position, effectColor, 1.0f);
        CreateImpactRing(position, new Color(1f, 0.9f, 0.5f, 0.7f), 0.8f);
        
        // Screen shake
        StartCoroutine(ScreenShake(0.2f, 0.1f));
        
        // Screen flash
        StartCoroutine(ScreenFlash(new Color(1f, 0.95f, 0.7f, 0.3f), 0.3f));
    }

    // ==================== PARTICLE CREATION METHODS ====================

    private void CreateLandingParticles(Vector3 position, Color color, int count)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject particle = CreateParticle(position, color, 0.08f);
            Vector3 randomDir = new Vector3(
                Random.Range(-1f, 1f),
                Random.Range(-1f, 1f),
                0
            ).normalized;
            
            float speed = Random.Range(0.5f, 1.5f);
            StartCoroutine(AnimateParticle(particle, randomDir * speed, 0.5f, true));
        }
    }

    private void CreateExplosionParticles(Vector3 position, Color color, int count)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject particle = CreateParticle(position, color, Random.Range(0.1f, 0.15f));
            Vector3 randomDir = new Vector3(
                Random.Range(-1f, 1f),
                Random.Range(-1f, 1f),
                0
            ).normalized;
            
            float speed = Random.Range(2f, 4f);
            StartCoroutine(AnimateParticle(particle, randomDir * speed, 0.8f, true));
        }
    }

    private void CreateSparks(Vector3 position, Color color, int count)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject spark = CreateParticle(position, color, 0.05f);
            Vector3 randomDir = new Vector3(
                Random.Range(-1f, 1f),
                Random.Range(0.5f, 1f),
                0
            ).normalized;
            
            float speed = Random.Range(3f, 6f);
            StartCoroutine(AnimateParticle(spark, randomDir * speed, 0.6f, true, -5f));
        }
    }

    private void CreateWarningParticles(Vector3 position, Color color, int count)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject particle = CreateParticle(position, color, 0.1f);
            float angle = (360f / count) * i;
            Vector3 dir = new Vector3(
                Mathf.Cos(angle * Mathf.Deg2Rad),
                Mathf.Sin(angle * Mathf.Deg2Rad),
                0
            );
            
            StartCoroutine(AnimateParticle(particle, dir * 2f, 0.7f, true));
        }
    }

    private void CreateVictoryParticles(Vector3 position, Color color)
    {
        // MASSIVELY INCREASED - TRIPLED
        for (int i = 0; i < 150; i++)
        {
            GameObject particle = CreateParticle(position, color, Random.Range(0.15f, 0.25f));
            Vector3 randomDir = new Vector3(
                Random.Range(-1f, 1f),
                Random.Range(-0.5f, 1f),
                0
            ).normalized;
            
            float speed = Random.Range(1.5f, 5f);
            StartCoroutine(AnimateParticle(particle, randomDir * speed, 2.0f, true, -3f));
        }
    }

    private void CreateGlowPulse(Vector3 position, Color color, float size)
    {
        GameObject glow = CreateParticle(position, color, 0.1f);
        StartCoroutine(AnimateGlowPulse(glow, size, 0.5f));
    }

    private void CreateImpactRing(Vector3 position, Color color, float maxSize)
    {
        GameObject ring = CreateRing(position, color, 0.1f, 0.15f);
        StartCoroutine(AnimateRing(ring, maxSize, 0.4f));
    }

    private void CreateShockwave(Vector3 position, Color color)
    {
        GameObject shockwave = CreateRing(position, color, 0.05f, 0.1f);
        StartCoroutine(AnimateRing(shockwave, 1.2f, 0.6f));
    }

    private void CreateSelectionRing(Vector3 position, Color color)
    {
        GameObject ring = CreateRing(position, color, 0.3f, 0.05f);
        StartCoroutine(AnimateRing(ring, 0.35f, 0.3f)); // Fade out after 0.3 seconds
    }

    private void CreateCastlingParticles(Vector3 pos1, Vector3 pos2)
    {
        Vector3 midPoint = (pos1 + pos2) / 2f;
        for (int i = 0; i < 20; i++)
        {
            GameObject particle = CreateParticle(midPoint, new Color(1f, 0.9f, 0.3f, 1f), 0.08f);
            Vector3 randomDir = new Vector3(
                Random.Range(-1f, 1f),
                Random.Range(-1f, 1f),
                0
            ).normalized;
            
            StartCoroutine(AnimateParticle(particle, randomDir * 1.5f, 0.6f, true));
        }
    }

    // ==================== COROUTINE ANIMATIONS ====================

    private IEnumerator CreateMoveTrail(Vector3 from, Vector3 to)
    {
        int trailCount = 10;
        float duration = 0.3f;
        
        for (int i = 0; i < trailCount; i++)
        {
            float t = i / (float)trailCount;
            Vector3 pos = Vector3.Lerp(from, to, t);
            
            GameObject trail = CreateParticle(pos, new Color(0.7f, 0.85f, 1f, 0.6f), 0.1f);
            StartCoroutine(FadeOut(trail, 0.4f));
            
            yield return new WaitForSeconds(duration / trailCount);
        }
    }

    private IEnumerator CreateConnectionLine(Vector3 from, Vector3 to, Color color)
    {
        GameObject line = new GameObject("ConnectionLine");
        LineRenderer lr = line.AddComponent<LineRenderer>();
        lr.startWidth = 0.05f;
        lr.endWidth = 0.05f;
        lr.positionCount = 2;
        lr.SetPosition(0, from);
        lr.SetPosition(1, to);
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = color;
        lr.endColor = color;
        lr.sortingOrder = 15;
        
        yield return new WaitForSeconds(0.5f);
        
        float fadeTime = 0.3f;
        float elapsed = 0f;
        while (elapsed < fadeTime)
        {
            elapsed += Time.deltaTime;
            float alpha = 1f - (elapsed / fadeTime);
            lr.startColor = new Color(color.r, color.g, color.b, alpha);
            lr.endColor = new Color(color.r, color.g, color.b, alpha);
            yield return null;
        }
        
        Destroy(line);
    }

    private IEnumerator CreatePulsingDangerRing(Vector3 position)
    {
        for (int i = 0; i < 3; i++)
        {
            GameObject ring = CreateRing(position, new Color(1f, 0.2f, 0.1f, 0.8f), 0.2f, 0.1f);
            StartCoroutine(AnimateRing(ring, 0.8f, 0.5f));
            yield return new WaitForSeconds(0.2f);
        }
    }

    private IEnumerator CreateMultipleImpactRings(Vector3 position)
    {
        for (int i = 0; i < 5; i++)
        {
            GameObject ring = CreateRing(position, new Color(1f, 0.3f, 0.2f, 0.7f), 0.1f, 0.12f);
            StartCoroutine(AnimateRing(ring, 1.5f, 0.6f));
            yield return new WaitForSeconds(0.1f);
        }
    }

    private IEnumerator CreateUpwardBeam(Vector3 position, Color color)
    {
        GameObject beam = new GameObject("UpwardBeam");
        SpriteRenderer sr = beam.AddComponent<SpriteRenderer>();
        sr.sprite = CreateSquareSprite();
        sr.color = color;
        sr.sortingOrder = 12;
        
        beam.transform.position = position;
        beam.transform.localScale = new Vector3(0.15f, 0f, 1f);
        
        float duration = 0.6f;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float height = Mathf.Lerp(0f, 2f, t);
            float alpha = 1f - t;
            
            beam.transform.localScale = new Vector3(0.15f, height, 1f);
            beam.transform.position = position + Vector3.up * (height / 2f);
            sr.color = new Color(color.r, color.g, color.b, alpha);
            
            yield return null;
        }
        
        Destroy(beam);
    }

    private IEnumerator CreateFallingParticles(Color color)
    {
        // DOUBLED the falling particles
        for (int i = 0; i < 80; i++)
        {
            Vector3 startPos = new Vector3(
                Random.Range(-10f, 10f),
                8f,
                0
            );
            
            GameObject particle = CreateParticle(startPos, color, Random.Range(0.12f, 0.18f));
            StartCoroutine(AnimateParticle(particle, Vector3.down * Random.Range(1.5f, 3f), 4f, false));
            
            yield return new WaitForSeconds(0.03f);
        }
    }

    private IEnumerator AnimateParticle(GameObject particle, Vector3 velocity, float lifetime, bool fade, float gravity = 0f)
    {
        if (particle == null) yield break;
        
        SpriteRenderer sr = particle.GetComponent<SpriteRenderer>();
        Color originalColor = sr.color;
        float elapsed = 0f;
        Vector3 currentVelocity = velocity;
        
        while (elapsed < lifetime && particle != null)
        {
            elapsed += Time.deltaTime;
            
            // Apply gravity
            if (gravity != 0f)
            {
                currentVelocity += Vector3.down * gravity * Time.deltaTime;
            }
            
            particle.transform.position += currentVelocity * Time.deltaTime;
            
            // Fade out
            if (fade)
            {
                float alpha = 1f - (elapsed / lifetime);
                sr.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha * originalColor.a);
            }
            
            // Slow down
            currentVelocity *= 0.95f;
            
            yield return null;
        }
        
        if (particle != null)
            Destroy(particle);
    }

    private IEnumerator AnimateGlowPulse(GameObject glow, float maxSize, float duration)
    {
        if (glow == null) yield break;
        
        SpriteRenderer sr = glow.GetComponent<SpriteRenderer>();
        Color originalColor = sr.color;
        float elapsed = 0f;
        
        while (elapsed < duration && glow != null)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float scale = Mathf.Lerp(0.1f, maxSize, t);
            float alpha = 1f - t;
            
            glow.transform.localScale = Vector3.one * scale;
            sr.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha * originalColor.a);
            
            yield return null;
        }
        
        if (glow != null)
            Destroy(glow);
    }

    private IEnumerator AnimateRing(GameObject ring, float maxSize, float duration)
    {
        if (ring == null) yield break;
        
        SpriteRenderer sr = ring.GetComponent<SpriteRenderer>();
        Color originalColor = sr.color;
        float startSize = ring.transform.localScale.x;
        float elapsed = 0f;
        
        while (elapsed < duration && ring != null)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float scale = Mathf.Lerp(startSize, maxSize, t);
            float alpha = 1f - t;
            
            ring.transform.localScale = Vector3.one * scale;
            sr.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha * originalColor.a);
            
            yield return null;
        }
        
        if (ring != null)
            Destroy(ring);
    }

    private IEnumerator AnimatePulsingRing(GameObject ring, float maxSize, float minSize)
    {
        if (ring == null) yield break;
        
        SpriteRenderer sr = ring.GetComponent<SpriteRenderer>();
        Color originalColor = sr.color;
        float elapsed = 0f;
        
        while (ring != null)
        {
            elapsed += Time.deltaTime * 3f;
            float scale = Mathf.Lerp(minSize, maxSize, (Mathf.Sin(elapsed) + 1f) / 2f);
            ring.transform.localScale = Vector3.one * scale;
            
            yield return null;
        }
    }

    private IEnumerator FadeOut(GameObject obj, float duration)
    {
        if (obj == null) yield break;
        
        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
        Color originalColor = sr.color;
        float elapsed = 0f;
        
        while (elapsed < duration && obj != null)
        {
            elapsed += Time.deltaTime;
            float alpha = 1f - (elapsed / duration);
            sr.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha * originalColor.a);
            yield return null;
        }
        
        if (obj != null)
            Destroy(obj);
    }

    private IEnumerator ScreenShake(float duration, float magnitude)
    {
        Camera cam = Camera.main;
        if (cam == null) yield break;
        
        Vector3 originalPos = cam.transform.position;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;
            
            cam.transform.position = originalPos + new Vector3(x, y, 0);
            
            yield return null;
        }
        
        cam.transform.position = originalPos;
    }

    private IEnumerator ScreenFlash(Color flashColor, float duration)
    {
        GameObject flash = new GameObject("ScreenFlash");
        SpriteRenderer sr = flash.AddComponent<SpriteRenderer>();
        sr.sprite = CreateSquareSprite();
        sr.color = flashColor;
        sr.sortingOrder = 100;
        
        flash.transform.position = Camera.main.transform.position + Vector3.forward * 5f;
        flash.transform.localScale = new Vector3(20f, 20f, 1f);
        
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = flashColor.a * (1f - (elapsed / duration));
            sr.color = new Color(flashColor.r, flashColor.g, flashColor.b, alpha);
            yield return null;
        }
        
        Destroy(flash);
    }

    // ==================== HELPER METHODS ====================

    private GameObject CreateParticle(Vector3 position, Color color, float size)
    {
        GameObject particle = new GameObject("Particle");
        SpriteRenderer sr = particle.AddComponent<SpriteRenderer>();
        sr.sprite = CreateCircleSprite();
        sr.color = color;
        sr.sortingOrder = 15;
        
        particle.transform.position = position;
        particle.transform.localScale = Vector3.one * size;
        
        return particle;
    }

    private GameObject CreateRing(Vector3 position, Color color, float size, float thickness)
    {
        GameObject ring = new GameObject("Ring");
        SpriteRenderer sr = ring.AddComponent<SpriteRenderer>();
        sr.sprite = CreateRingSprite(thickness);
        sr.color = color;
        sr.sortingOrder = 14;
        
        ring.transform.position = position;
        ring.transform.localScale = Vector3.one * size;
        
        return ring;
    }

    private Sprite CreateCircleSprite()
    {
        int size = 32;
        Texture2D texture = new Texture2D(size, size);
        Color[] pixels = new Color[size * size];
        
        Vector2 center = new Vector2(size / 2f, size / 2f);
        float radius = size / 2f;
        
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), center);
                float alpha = dist < radius ? 1f : 0f;
                pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
            }
        }
        
        texture.SetPixels(pixels);
        texture.Apply();
        
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private Sprite CreateRingSprite(float thickness)
    {
        int size = 64;
        Texture2D texture = new Texture2D(size, size);
        Color[] pixels = new Color[size * size];
        
        Vector2 center = new Vector2(size / 2f, size / 2f);
        float outerRadius = size / 2f;
        float innerRadius = outerRadius - (size * thickness);
        
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), center);
                float alpha = (dist < outerRadius && dist > innerRadius) ? 1f : 0f;
                pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
            }
        }
        
        texture.SetPixels(pixels);
        texture.Apply();
        
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private Sprite CreateSquareSprite()
    {
        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1);
    }
    }
}
