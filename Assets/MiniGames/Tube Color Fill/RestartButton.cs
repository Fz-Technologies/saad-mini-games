using UnityEngine;
using System.Collections;

namespace TubeColorFill
{
    public class RestartButton : MonoBehaviour
    {
        private bool isRestarting = false;
        
        public void RestartLevel()
        {
            if (isRestarting) return;
            isRestarting = true;
            
            StartCoroutine(PlayAdThenRestart());
        }
        
        private IEnumerator PlayAdThenRestart()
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
            
            // Restart game through GameManager
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RestartGame();
            }
            
            isRestarting = false;
        }
    }
}
