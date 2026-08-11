using UnityEngine;
using System.Collections;

namespace ColorFill2
{
    /// <summary>
    /// Restart button that shows ad before restarting the level
    /// </summary>
    public class RestartButton : MonoBehaviour
    {
        private bool isRestarting = false;

        public void RestartLevel()
        {
            if (isRestarting) return;
            isRestarting = true;

            // Play ad first, then restart level
            StartCoroutine(PlayAdThenRestart());
        }

        private IEnumerator PlayAdThenRestart()
        {
            bool adFinished = false;

            if (AdManager.Instance != null)
            {
                Debug.Log("[RestartButton] Showing ad before restart");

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

            // Restart the level
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RestartLevel();
            }

            isRestarting = false;
        }
    }
}
