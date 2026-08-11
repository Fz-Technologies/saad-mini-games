namespace MiniGame_FlappyDragon
{
    using UnityEngine;
    using System.Collections;

    /// <summary>
    /// Adds extra game juice - scale pops, color flashes, and visual feedback for Flappy Dragon mini-game
    /// </summary>
    public class GameJuice : MonoBehaviour
    {

    private void Awake()
    {
        // No singleton pattern
    }

    /// <summary>
    /// Makes an object pop with a scale animation
    /// </summary>
    public void ScalePop(Transform target, float scale = 1.2f, float duration = 0.2f)
    {
        if (target != null)
        {
            StartCoroutine(ScalePopCoroutine(target, scale, duration));
        }
    }

    private IEnumerator ScalePopCoroutine(Transform target, float scale, float duration)
    {
        Vector3 originalScale = target.localScale;
        Vector3 targetScale = originalScale * scale;
        
        float elapsed = 0f;
        
        // Scale up
        while (elapsed < duration / 2f)
        {
            target.localScale = Vector3.Lerp(originalScale, targetScale, elapsed / (duration / 2f));
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        elapsed = 0f;
        
        // Scale back down
        while (elapsed < duration / 2f)
        {
            target.localScale = Vector3.Lerp(targetScale, originalScale, elapsed / (duration / 2f));
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        target.localScale = originalScale;
    }

    /// <summary>
    /// Flashes a sprite renderer with a color
    /// </summary>
    public void ColorFlash(SpriteRenderer renderer, Color flashColor, float duration = 0.1f)
    {
        if (renderer != null)
        {
            StartCoroutine(ColorFlashCoroutine(renderer, flashColor, duration));
        }
    }

    private IEnumerator ColorFlashCoroutine(SpriteRenderer renderer, Color flashColor, float duration)
    {
        Color originalColor = renderer.color;
        renderer.color = flashColor;
        
        yield return new WaitForSeconds(duration);
        
        renderer.color = originalColor;
    }

    /// <summary>
    /// Rotates an object with a wobble effect
    /// </summary>
    public void Wobble(Transform target, float angle = 15f, float duration = 0.3f)
    {
        if (target != null)
        {
            StartCoroutine(WobbleCoroutine(target, angle, duration));
        }
    }

    private IEnumerator WobbleCoroutine(Transform target, float angle, float duration)
    {
        Quaternion originalRotation = target.localRotation;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            float wobbleAngle = Mathf.Sin(elapsed / duration * Mathf.PI * 4f) * angle;
            target.localRotation = originalRotation * Quaternion.Euler(0, 0, wobbleAngle);
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        target.localRotation = originalRotation;
    }
    }
}
