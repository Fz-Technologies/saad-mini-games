using UnityEngine;
using System.Collections;

namespace FindItGame
{
    public class NextLevelButton : MonoBehaviour
    {
        private bool isLoadingNext = false;
        
        public void LoadNextLevel()
        {
            if (isLoadingNext) return;
            isLoadingNext = true;
            
            StartCoroutine(PlayAdThenLoadNext());
        }
        
        private IEnumerator PlayAdThenLoadNext()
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
            GameManager gm = FindObjectOfType<GameManager>();
            if (gm != null)
            {
                gm.RestartGame(); // Next level = restart with new objects
            }
            
            isLoadingNext = false;
        }
    }
}
