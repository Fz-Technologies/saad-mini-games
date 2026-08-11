using UnityEngine;
using System.Collections;

namespace TubeColorFill
{
    public class NextLevelButton : MonoBehaviour
    {
        private bool isLoadingNextLevel = false;
        
        public void LoadNextLevel()
        {
            if (isLoadingNextLevel) return;
            isLoadingNextLevel = true;
            
            StartCoroutine(PlayAdThenLoadNextLevel());
        }
        
        private IEnumerator PlayAdThenLoadNextLevel()
        {
            bool adFinished = false;
            
            if (AdManager.Instance != null)
            {
                System.Action onAdClosed = () => {
                    adFinished = true;
                };
                
                AdManager.Instance.ShowInterstitialWithCallback(onAdClosed);
                
                float timeout = 10f;
                float elapsed = 0f;
                
                while (!adFinished && elapsed < timeout)
                {
                    elapsed += Time.unscaledDeltaTime;
                    yield return null;
                }
            }
            else
            {
                yield return new WaitForSecondsRealtime(0.3f);
            }
            
            // Load next level through GameManager
            if (GameManager.Instance != null)
            {
                GameManager.Instance.NextLevel();
            }
            
            isLoadingNextLevel = false;
        }
    }
}
