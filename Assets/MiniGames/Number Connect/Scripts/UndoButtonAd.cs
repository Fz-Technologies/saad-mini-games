using UnityEngine;
using System.Collections;

namespace NumberConnectGame
{
    /// <summary>
    /// Undo button that shows rewarded ad before performing undo
    /// </summary>
    public class UndoButtonAd : MonoBehaviour
    {
        private bool isShowingAd = false;

        public void UndoWithAd()
        {
            if (isShowingAd) return;
            
            // Check if undo is available
            if (GameManager.Instance == null || GameManager.Instance.gridManager == null)
                return;
                
            if (!GameManager.Instance.gridManager.CanUndo())
            {
                Debug.Log("[UndoButtonAd] No undo available");
                return;
            }
            
            isShowingAd = true;

            // Play rewarded ad first, then perform undo
            StartCoroutine(PlayAdThenUndo());
        }

        private IEnumerator PlayAdThenUndo()
        {
            bool adFinished = false;
            bool adWatched = false;

            if (AdManager.Instance != null)
            {
                Debug.Log("[UndoButtonAd] Showing rewarded ad for undo");

                // Show rewarded ad with callbacks
                AdManager.Instance.ShowRewardedAd(
                    onRewarded: () => {
                        adFinished = true;
                        adWatched = true;
                        Debug.Log("[UndoButtonAd] User watched ad, performing undo");
                    },
                    onFailed: () => {
                        adFinished = true;
                        adWatched = false;
                        Debug.Log("[UndoButtonAd] User did not watch full ad, no undo");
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
                // No AdManager, perform undo anyway
                adWatched = true;
            }

            // Only perform undo if user watched the full ad
            if (adWatched && GameManager.Instance != null && GameManager.Instance.gridManager != null)
            {
                GameManager.Instance.gridManager.Undo();
            }

            isShowingAd = false;
        }
    }
}
