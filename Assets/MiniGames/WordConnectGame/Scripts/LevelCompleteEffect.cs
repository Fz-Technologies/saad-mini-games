namespace MiniGame_WordConnect
{
    using System.Collections;
    using UnityEngine;
    using UnityEngine.UI;

    public class LevelCompleteEffect : MonoBehaviour
    {
        [SerializeField] private Image overlayPanel;
        [SerializeField] private Text completeText;

        private Color targetColor = new Color(0.3f, 0.69f, 0.31f, 0.53f);

        void Awake()
        {
            // Use Awake instead of Start to ensure it runs before GameManager
            if (overlayPanel != null)
            {
                overlayPanel.gameObject.SetActive(false);
            }
            if (completeText != null)
            {
                completeText.gameObject.SetActive(false);
            }
        }

        public IEnumerator PlayEffect()
        {
            if (overlayPanel == null)
            {
                Debug.LogWarning("LevelCompleteEffect: overlayPanel is null!");
                yield break;
            }

            overlayPanel.gameObject.SetActive(true);

            // Fade in
            float duration = 0.3f;
            float elapsed = 0f;
            Color startColor = new Color(targetColor.r, targetColor.g, targetColor.b, 0f);

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                overlayPanel.color = Color.Lerp(startColor, targetColor, t);
                yield return null;
            }

            overlayPanel.color = targetColor;

            // Show text
            if (completeText != null)
            {
                completeText.gameObject.SetActive(true);
            }

            // Wait
            yield return new WaitForSeconds(1.2f);

            // Fade out
            elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                overlayPanel.color = Color.Lerp(targetColor, startColor, t);
                yield return null;
            }

            // Hide
            if (completeText != null)
            {
                completeText.gameObject.SetActive(false);
            }
            overlayPanel.gameObject.SetActive(false);
        }
    }
}
