namespace MiniGame_WordConnect
{
    using UnityEngine;
    using System.Collections;

    public class JuicyTile : MonoBehaviour
    {
        private Vector3 originalScale;
        private bool isAnimating = false;

        void Start()
        {
            originalScale = transform.localScale;
        }

        public void PlaySelectAnimation()
        {
            if (!isAnimating)
            {
                StartCoroutine(ScalePulse(1.15f, 0.1f));
            }
        }

        public void PlayFoundAnimation()
        {
            if (!isAnimating)
            {
                // Play correct flash sound
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayTileFlashCorrect();
                }
                StartCoroutine(FoundSequence());
            }
        }

        public void PlayWrongAnimation()
        {
            if (!isAnimating)
            {
                // Play wrong flash sound
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayTileFlashWrong();
                }
                StartCoroutine(ShakeAnimation());
            }
        }

        private IEnumerator ScalePulse(float targetScale, float duration)
        {
            isAnimating = true;
            float elapsed = 0f;
            Vector3 startScale = transform.localScale;
            Vector3 endScale = originalScale * targetScale;

            // Scale up
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                transform.localScale = Vector3.Lerp(startScale, endScale, t);
                yield return null;
            }

            // Scale back
            elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                transform.localScale = Vector3.Lerp(endScale, originalScale, t);
                yield return null;
            }

            transform.localScale = originalScale;
            isAnimating = false;
        }

        private IEnumerator FoundSequence()
        {
            isAnimating = true;
            
            // Pop up
            float elapsed = 0f;
            float duration = 0.15f;
            Vector3 startScale = transform.localScale;
            Vector3 targetScale = originalScale * 1.3f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Sin((elapsed / duration) * Mathf.PI * 0.5f);
                transform.localScale = Vector3.Lerp(startScale, targetScale, t);
                yield return null;
            }

            // Bounce back
            elapsed = 0f;
            duration = 0.2f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                float bounce = Mathf.Sin(t * Mathf.PI);
                transform.localScale = Vector3.Lerp(targetScale, originalScale, t) + Vector3.one * bounce * 0.1f;
                yield return null;
            }

            transform.localScale = originalScale;
            isAnimating = false;
        }

        private IEnumerator ShakeAnimation()
        {
            isAnimating = true;
            Vector3 originalPos = transform.localPosition;
            float duration = 0.3f;
            float elapsed = 0f;
            float magnitude = 0.1f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float x = Random.Range(-1f, 1f) * magnitude;
                float y = Random.Range(-1f, 1f) * magnitude;
                transform.localPosition = originalPos + new Vector3(x, y, 0f);
                magnitude = Mathf.Lerp(0.1f, 0f, elapsed / duration);
                yield return null;
            }

            transform.localPosition = originalPos;
            isAnimating = false;
        }
    }
}
