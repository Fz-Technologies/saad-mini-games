using UnityEngine;
using System.Collections;

namespace ColorFill2
{
    /// <summary>
    /// Hint button that shows rewarded ad before giving hint
    /// </summary>
    public class HintButton : MonoBehaviour
    {
        private bool isShowingAd = false;

        public void ShowHint()
        {
            if (isShowingAd) return;
            isShowingAd = true;

            // Play rewarded ad first, then give hint
            StartCoroutine(PlayAdThenShowHint());
        }

        private IEnumerator PlayAdThenShowHint()
        {
            bool adFinished = false;
            bool adWatched = false;

            if (AdManager.Instance != null)
            {
                Debug.Log("[HintButton] Showing rewarded ad for hint");

                // Show rewarded ad with callbacks
                AdManager.Instance.ShowRewardedAd(
                    onRewarded: () => {
                        adFinished = true;
                        adWatched = true;
                        Debug.Log("[HintButton] User watched ad, giving hint");
                    },
                    onFailed: () => {
                        adFinished = true;
                        adWatched = false;
                        Debug.Log("[HintButton] User did not watch full ad, no hint given");
                    }
                );

                // Wait for ad to finish or timeout
                float timeout = 120f; // Rewarded ads can be longer
                float elapsed = 0f;

                while (!adFinished && elapsed < timeout)
                {
                    elapsed += Time.unscaledDeltaTime;
                    yield return null;
                }
            }
            else
            {
                // No AdManager, give hint anyway
                adWatched = true;
            }

            // Only give hint if user watched the full ad
            if (adWatched && GameManager.Instance != null)
            {
                GameManager.Instance.UseHint();
            }

            isShowingAd = false;
        }
    }
}
