using UnityEngine;

namespace TubeColorFill
{
    public class HintButton : MonoBehaviour
    {
        private bool isRequestingHint = false;
        
        public void RequestHint()
        {
            if (isRequestingHint) return;
            
            if (GameManager.Instance == null || GameManager.Instance.hintsRemaining <= 0)
            {
                return;
            }
            
            isRequestingHint = true;
            
            // Show rewarded ad
            if (AdManager.Instance != null)
            {
                AdManager.Instance.ShowRewardedAd(
                    onRewarded: OnAdWatchedSuccessfully,
                    onFailed: OnAdFailed
                );
            }
            else
            {
                // No ad manager, give hint anyway
                GiveHint();
                isRequestingHint = false;
            }
        }
        
        private void OnAdWatchedSuccessfully()
        {
            GiveHint();
            isRequestingHint = false;
        }
        
        private void OnAdFailed()
        {
            isRequestingHint = false;
        }
        
        private void GiveHint()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ShowHint();
            }
        }
    }
}
