using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

namespace BullJump
{
    [RequireComponent(typeof(Button))]
    public class TopBarMainMenuButton : MonoBehaviour
    {
        private Button button;
        
        private void Awake()
        {
            button = GetComponent<Button>();
            if (button != null)
            {
                button.onClick.AddListener(LoadMainMenu);
            }
        }
        
        public void LoadMainMenu()
        {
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
            
            // Stop and destroy the Bull Jump AudioManager
            if (AudioManager.Instance != null)
            {
                AudioManager audioManager = AudioManager.Instance;
                
                AudioSource[] audioSources = audioManager.GetComponents<AudioSource>();
                foreach (AudioSource source in audioSources)
                {
                    if (source != null && source.isPlaying)
                    {
                        source.Stop();
                    }
                }
                
                Destroy(audioManager.gameObject);
            }
            
            // Reset orientation to portrait for main menu
            Screen.orientation = ScreenOrientation.Portrait;
            Screen.autorotateToPortrait = true;
            Screen.autorotateToPortraitUpsideDown = true;
            Screen.autorotateToLandscapeLeft = false;
            Screen.autorotateToLandscapeRight = false;
            
            // Reset time scale before loading
            Time.timeScale = 1f;
            
            SceneManager.LoadScene("MainMenu");
        }
        
        private void OnDestroy()
        {
            if (button != null)
            {
                button.onClick.RemoveListener(LoadMainMenu);
            }
        }
    }
}
