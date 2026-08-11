using UnityEngine;
using System.Collections;

namespace ColorFill2
{
    /// <summary>
    /// Next level button that shows ad before loading the next level
    /// </summary>
    public class NextLevelButton : MonoBehaviour
    {
        private bool isLoadingNext = false;

        public void LoadNextLevel()
        {
            if (isLoadingNext) return;
            isLoadingNext = true;

            // Play ad first, then load next level
            StartCoroutine(PlayAdThenLoadNext());
        }

        private IEnumerator PlayAdThenLoadNext()
        {
            bool adFinished = false;

            if (AdManager.Instance != null)
            {
                Debug.Log("[NextLevelButton] Showing ad before next level");

                // Show ad with callback
                AdManager.Instance.ShowInterstitialWithCallback(() => {
                    adFinished = true;
                });

                // Wait for ad to finish or timeout
                float timeout = 10f;
                float elapsed = 0f;

                while (!adFinished && elapsed < timeout)
                {
                    elapsed += Time.unscaledDeltaTime;
                    yield return null;
                }
            }

            // Hide the level complete panel
            if (GameManager.Instance != null)
            {
                GameManager.Instance.HideLevelCompletePanel();
                
                // Load next level
                GameManager.Instance.currentLevel++;
                GameManager.Instance.LoadLevel();
            }

            isLoadingNext = false;
        }
    }
}
