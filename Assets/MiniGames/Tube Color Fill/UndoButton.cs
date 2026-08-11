using UnityEngine;

namespace TubeColorFill
{
    public class UndoButton : MonoBehaviour
    {
        private bool isRequestingUndo = false;
        
        public void RequestUndo()
        {
            if (isRequestingUndo) return;
            
            if (GameManager.Instance == null)
            {
                return;
            }
            
            // Check if there are moves to undo
            // Note: We can't directly access moveHistory, so we'll attempt undo anyway
            
            isRequestingUndo = true;
            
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
                // No ad manager, perform undo anyway
                PerformUndo();
                isRequestingUndo = false;
            }
        }
        
        private void OnAdWatchedSuccessfully()
        {
            PerformUndo();
            isRequestingUndo = false;
        }
        
        private void OnAdFailed()
        {
            isRequestingUndo = false;
        }
        
        private void PerformUndo()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.UndoMove();
            }
        }
    }
}
