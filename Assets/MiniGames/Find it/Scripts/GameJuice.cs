using UnityEngine;
using System.Collections;

namespace FindItGame
{
    public class GameJuice : MonoBehaviour
    {
    [Header("Particle Systems")]
    public ParticleSystem correctAnswerParticles;
    public ParticleSystem wrongAnswerParticles;
    
    [Header("Shake Settings")]
    public float correctShakeIntensity = 0.3f;
    public float correctShakeDuration = 0.3f;
    public float wrongShakeIntensity = 0.5f;
    public float wrongShakeDuration = 0.2f;
    
    [Header("Flash Settings")]
    public Color correctFlashColor = new Color(0f, 1f, 0f, 0.3f);
    public Color wrongFlashColor = new Color(1f, 0f, 0f, 0.3f);
    public float flashDuration = 0.2f;
    
    [Header("Animation Settings")]
    public AnimationCurve scaleUpCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    public float spawnAnimDuration = 0.3f;
    public float popInScale = 1.2f;
    
    [Header("Audio")]
    public bool useAudioManager = true;
    public AudioClip correctSound;
    public AudioClip wrongSound;
    public AudioClip spawnSound;
    public AudioClip winSound;
    public float volume = 0.5f;
    
    private Camera mainCamera;
    private AudioSource audioSource;
    private Vector3 cameraOriginalPos;
    private GameObject flashOverlay;
    
    void Awake()
    {
        mainCamera = Camera.main;
        if (mainCamera != null)
            cameraOriginalPos = mainCamera.transform.position;
        
        // Add audio source
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.volume = volume;
        
        CreateFlashOverlay();
    }
    
    void CreateFlashOverlay()
    {
        // Create a UI flash overlay for screen flash effects
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null) return;
        
        flashOverlay = new GameObject("FlashOverlay");
        flashOverlay.transform.SetParent(canvas.transform, false);
        
        UnityEngine.UI.Image image = flashOverlay.AddComponent<UnityEngine.UI.Image>();
        image.color = Color.clear;
        image.raycastTarget = false;
        
        RectTransform rect = flashOverlay.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.sizeDelta = Vector2.zero;
        rect.anchoredPosition = Vector2.zero;
        
        // Add canvas component for sorting
        Canvas overlayCanvas = flashOverlay.AddComponent<Canvas>();
        overlayCanvas.overrideSorting = true;
        overlayCanvas.sortingOrder = 1000;
    }
    
    // Correct answer juice
    public void PlayCorrectAnswerEffect(Vector3 position)
    {
        StartCoroutine(CorrectAnswerSequence(position));
    }
    
    IEnumerator CorrectAnswerSequence(Vector3 position)
    {
        // Play particles at the position (not at center)
        if (correctAnswerParticles != null)
        {
            correctAnswerParticles.transform.position = position;
            correctAnswerParticles.Clear();
            correctAnswerParticles.Play();
            Debug.Log("Playing correct particles at position: " + position);
        }
        
        // Screen flash
        StartCoroutine(ScreenFlash(correctFlashColor));
        
        // Play sound
        if (useAudioManager && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayCorrectAnswerSFX();
        }
        else
        {
            PlaySound(correctSound);
        }
        
        yield return null;
    }
    
    // Wrong answer juice
    public void PlayWrongAnswerEffect(Vector3 position)
    {
        StartCoroutine(WrongAnswerSequence(position));
    }
    
    IEnumerator WrongAnswerSequence(Vector3 position)
    {
        // Play particles at the position (not at center)
        if (wrongAnswerParticles != null)
        {
            wrongAnswerParticles.transform.position = position;
            wrongAnswerParticles.Clear();
            wrongAnswerParticles.Play();
            Debug.Log("Playing wrong particles at position: " + position);
        }
        
        // Camera shake
        StartCoroutine(CameraShake(wrongShakeIntensity, wrongShakeDuration));
        
        // Screen flash
        StartCoroutine(ScreenFlash(wrongFlashColor));
        
        // Play sound
        if (useAudioManager && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayWrongAnswerSFX();
        }
        else
        {
            PlaySound(wrongSound);
        }
        
        yield return null;
    }
    
    // Object spawn animation (NO PARTICLES)
    public IEnumerator AnimateObjectSpawn(GameObject obj, Vector3 targetScale, float delay = 0f)
    {
        yield return new WaitForSeconds(delay);
        
        // Start at scale 0
        obj.transform.localScale = Vector3.zero;
        
        // Play spawn sound
        if (useAudioManager && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayObjectSpawnSFX();
        }
        else
        {
            PlaySound(spawnSound);
        }
        
        // Animate scale up with pop effect
        float elapsed = 0f;
        while (elapsed < spawnAnimDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / spawnAnimDuration;
            float curveValue = scaleUpCurve.Evaluate(t);
            
            // Add a pop (overshoot) effect
            float popValue = 1f;
            if (t < 0.6f)
                popValue = Mathf.Lerp(1f, popInScale, t / 0.6f);
            else
                popValue = Mathf.Lerp(popInScale, 1f, (t - 0.6f) / 0.4f);
            
            obj.transform.localScale = targetScale * curveValue * popValue;
            yield return null;
        }
        
        obj.transform.localScale = targetScale;
    }
    
    // Win effect (NO PARTICLES, just camera shake)
    public void PlayWinEffect(Vector3 position)
    {
        StartCoroutine(WinSequence(position));
    }
    
    IEnumerator WinSequence(Vector3 position)
    {
        // Play win sound
        if (useAudioManager && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayGameWinSFX();
        }
        else
        {
            PlaySound(winSound);
        }
        
        // Multiple camera shakes for excitement
        for (int i = 0; i < 3; i++)
        {
            StartCoroutine(CameraShake(0.2f, 0.15f));
            yield return new WaitForSeconds(0.2f);
        }
    }
    
    // Camera shake
    IEnumerator CameraShake(float intensity, float duration)
    {
        if (mainCamera == null) yield break;
        
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * intensity;
            float y = Random.Range(-1f, 1f) * intensity;
            
            mainCamera.transform.position = cameraOriginalPos + new Vector3(x, y, 0);
            
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        mainCamera.transform.position = cameraOriginalPos;
    }
    
    // Screen flash
    IEnumerator ScreenFlash(Color color)
    {
        if (flashOverlay == null) yield break;
        
        UnityEngine.UI.Image image = flashOverlay.GetComponent<UnityEngine.UI.Image>();
        if (image == null) yield break;
        
        // Flash in
        image.color = color;
        
        // Fade out
        float elapsed = 0f;
        while (elapsed < flashDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(color.a, 0f, elapsed / flashDuration);
            image.color = new Color(color.r, color.g, color.b, alpha);
            yield return null;
        }
        
        image.color = Color.clear;
    }
    
    // Play sound
    void PlaySound(AudioClip clip)
    {
        // Use AudioManager if available and enabled
        if (useAudioManager && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(clip);
        }
        else if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip, volume);
        }
    }
    
    // Pulse animation for objects
    public IEnumerator PulseObject(GameObject obj, float scaleMult, float duration)
    {
        Vector3 originalScale = obj.transform.localScale;
        Vector3 targetScale = originalScale * scaleMult;
        
        float elapsed = 0f;
        
        // Scale up
        while (elapsed < duration / 2f)
        {
            elapsed += Time.deltaTime;
            obj.transform.localScale = Vector3.Lerp(originalScale, targetScale, elapsed / (duration / 2f));
            yield return null;
        }
        
        elapsed = 0f;
        
        // Scale back
        while (elapsed < duration / 2f)
        {
            elapsed += Time.deltaTime;
            obj.transform.localScale = Vector3.Lerp(targetScale, originalScale, elapsed / (duration / 2f));
            yield return null;
        }
        
        obj.transform.localScale = originalScale;
    }
}
}
