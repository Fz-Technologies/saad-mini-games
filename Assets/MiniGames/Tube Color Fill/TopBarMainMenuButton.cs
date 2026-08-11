using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

namespace TubeColorFill
{
    public class TopBarMainMenuButton : MonoBehaviour
    {
        private bool isLoadingMainMenu = false;
        
        public void LoadMainMenu()
        {
            if (isLoadingMainMenu) return;
            isLoadingMainMenu = true;
            
            Time.timeScale = 1f;
            
            StartCoroutine(PlayAdThenLoadMainMenu());
        }
        
        private IEnumerator PlayAdThenLoadMainMenu()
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
            
            // Stop and destroy the Tube Color Fill AudioManager before loading main menu
            var gameAudioManagers = FindObjectsOfType<TubeColorFill.AudioManager>();
            foreach (var am in gameAudioManagers)
            {
                if (am.musicAudioSource != null && am.musicAudioSource.isPlaying)
                {
                    am.musicAudioSource.Stop();
                }
                Destroy(am.gameObject);
            }
            
            Screen.orientation = ScreenOrientation.Portrait;
            
            if (LoadingManager.Instance != null)
            {
                LoadingManager.Instance.LoadSceneWithLoading("MainMenu");
            }
            else
            {
                SceneManager.LoadScene("MainMenu");
            }
        }
    }
}
