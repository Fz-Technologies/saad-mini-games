using UnityEngine;
using System.Collections;

namespace TicTacToe
{
    /// <summary>
    /// Handles all visual effects, animations, and game juice for Tic Tac Toe
    /// </summary>
    public class TicTacToeGameJuice : MonoBehaviour
    {
        public static TicTacToeGameJuice Instance { get; private set; }

        [Header("Particle Systems")]
        public GameObject cellClickParticles;
        public GameObject winLineParticles;
        public GameObject celebrationParticles;
        public GameObject aiMoveParticles;

        [Header("Camera Shake Settings")]
        public Camera mainCamera;
        public float winShakeIntensity = 0.3f;
        public float winShakeDuration = 0.5f;
        public float cellClickShakeIntensity = 0.05f;
        public float cellClickShakeDuration = 0.1f;

        [Header("Cell Pop Animation")]
        public float popScale = 1.2f;
        public float popDuration = 0.2f;

        [Header("Turn Indicator Animation")]
        public float indicatorBounceHeight = 20f;
        public float indicatorBounceDuration = 0.3f;

        private Vector3 cameraOriginalPosition;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else if (Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            if (mainCamera == null)
            {
                mainCamera = Camera.main;
            }

            if (mainCamera != null)
            {
                cameraOriginalPosition = mainCamera.transform.position;
            }
        }

        /// <summary>
        /// Play cell click effects - particles, scale animation, camera shake
        /// </summary>
        public void PlayCellClickEffect(Vector3 worldPosition, Transform cellTransform)
        {
            // Spawn particles at cell position
            if (cellClickParticles != null)
            {
                Instantiate(cellClickParticles, worldPosition, Quaternion.identity);
            }

            // Pop scale animation
            if (cellTransform != null)
            {
                StartCoroutine(PopAnimation(cellTransform));
            }

            // Subtle camera shake
            StartCoroutine(CameraShake(cellClickShakeIntensity, cellClickShakeDuration));
        }

        /// <summary>
        /// Play AI move effect - different particle color
        /// </summary>
        public void PlayAIMoveEffect(Vector3 worldPosition, Transform cellTransform)
        {
            // Spawn AI particles
            if (aiMoveParticles != null)
            {
                Instantiate(aiMoveParticles, worldPosition, Quaternion.identity);
            }

            // Pop scale animation
            if (cellTransform != null)
            {
                StartCoroutine(PopAnimation(cellTransform));
            }
        }

        /// <summary>
        /// Play win celebration - big particles, camera shake, screen flash
        /// </summary>
        public void PlayWinCelebration(Vector3 worldPosition)
        {
            // Spawn celebration particles
            if (celebrationParticles != null)
            {
                Instantiate(celebrationParticles, worldPosition, Quaternion.identity);
            }

            // Big camera shake
            StartCoroutine(CameraShake(winShakeIntensity, winShakeDuration));

            // Screen flash effect
            StartCoroutine(ScreenFlash());
        }

        /// <summary>
        /// Animate turn indicator bounce
        /// </summary>
        public void AnimateTurnIndicator(Transform indicator)
        {
            if (indicator != null)
            {
                StartCoroutine(BounceAnimation(indicator));
            }
        }

        /// <summary>
        /// Pop scale animation for cells
        /// </summary>
        private IEnumerator PopAnimation(Transform target)
        {
            Vector3 originalScale = target.localScale;
            Vector3 targetScale = originalScale * popScale;

            float elapsed = 0f;
            float halfDuration = popDuration / 2f;

            // Scale up
            while (elapsed < halfDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / halfDuration;
                target.localScale = Vector3.Lerp(originalScale, targetScale, t);
                yield return null;
            }

            elapsed = 0f;

            // Scale back down with bounce
            while (elapsed < halfDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / halfDuration;
                // Elastic ease out
                float bounce = Mathf.Sin(t * Mathf.PI * 2f) * 0.1f;
                target.localScale = Vector3.Lerp(targetScale, originalScale, t) + Vector3.one * bounce;
                yield return null;
            }

            target.localScale = originalScale;
        }

        /// <summary>
        /// Bounce animation for turn indicators
        /// </summary>
        private IEnumerator BounceAnimation(Transform target)
        {
            Vector3 originalPos = target.localPosition;
            Vector3 targetPos = originalPos + Vector3.up * indicatorBounceHeight;

            float elapsed = 0f;
            float halfDuration = indicatorBounceDuration / 2f;

            // Move up
            while (elapsed < halfDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Sin((elapsed / halfDuration) * Mathf.PI * 0.5f); // Ease out
                target.localPosition = Vector3.Lerp(originalPos, targetPos, t);
                yield return null;
            }

            elapsed = 0f;

            // Move down with bounce
            while (elapsed < halfDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Sin((elapsed / halfDuration) * Mathf.PI * 0.5f);
                target.localPosition = Vector3.Lerp(targetPos, originalPos, t);
                yield return null;
            }

            target.localPosition = originalPos;
        }

        /// <summary>
        /// Camera shake for impact
        /// </summary>
        private IEnumerator CameraShake(float intensity, float duration)
        {
            if (mainCamera == null) yield break;

            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float strength = intensity * (1f - (elapsed / duration)); // Fade out

                float offsetX = Random.Range(-1f, 1f) * strength;
                float offsetY = Random.Range(-1f, 1f) * strength;

                mainCamera.transform.position = cameraOriginalPosition + new Vector3(offsetX, offsetY, 0f);

                yield return null;
            }

            mainCamera.transform.position = cameraOriginalPosition;
        }

        /// <summary>
        /// Screen flash effect for big moments
        /// </summary>
        private IEnumerator ScreenFlash()
        {
            // Create a white screen overlay
            GameObject flashObj = new GameObject("ScreenFlash");
            flashObj.transform.SetParent(GameObject.Find("Canvas")?.transform);
            
            var rectTransform = flashObj.AddComponent<RectTransform>();
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.sizeDelta = Vector2.zero;
            rectTransform.anchoredPosition = Vector2.zero;
            rectTransform.SetAsLastSibling();

            var image = flashObj.AddComponent<UnityEngine.UI.Image>();
            image.color = new Color(1f, 1f, 1f, 0f);

            // Fade in quickly
            float duration = 0.15f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Lerp(0f, 0.6f, elapsed / duration);
                image.color = new Color(1f, 1f, 1f, alpha);
                yield return null;
            }

            // Fade out
            elapsed = 0f;
            duration = 0.4f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Lerp(0.6f, 0f, elapsed / duration);
                image.color = new Color(1f, 1f, 1f, alpha);
                yield return null;
            }

            Destroy(flashObj);
        }

        /// <summary>
        /// Pulse animation for panels appearing
        /// </summary>
        public void AnimatePanelAppear(Transform panel)
        {
            if (panel != null)
            {
                StartCoroutine(PanelAppearAnimation(panel));
            }
        }

        private IEnumerator PanelAppearAnimation(Transform panel)
        {
            CanvasGroup canvasGroup = panel.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = panel.gameObject.AddComponent<CanvasGroup>();
            }

            // Start from small and transparent
            panel.localScale = Vector3.one * 0.7f;
            canvasGroup.alpha = 0f;

            float duration = 0.3f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                // Ease out back (slight overshoot)
                float scale = Mathf.Lerp(0.7f, 1.05f, t);
                panel.localScale = Vector3.one * scale;
                canvasGroup.alpha = t;

                yield return null;
            }

            // Settle back to normal scale
            elapsed = 0f;
            duration = 0.15f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                float scale = Mathf.Lerp(1.05f, 1f, t);
                panel.localScale = Vector3.one * scale;
                yield return null;
            }

            panel.localScale = Vector3.one;
            canvasGroup.alpha = 1f;
        }

        /// <summary>
        /// Pulse effect for losing animation
        /// </summary>
        public void AnimateLoseEffect()
        {
            StartCoroutine(ScreenShake());
        }

        private IEnumerator ScreenShake()
        {
            // Red tint shake for losing
            yield return CameraShake(0.2f, 0.6f);
        }
    }
}
