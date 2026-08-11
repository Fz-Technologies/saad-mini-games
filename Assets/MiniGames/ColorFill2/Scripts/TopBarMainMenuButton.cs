using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

namespace ColorFill2
{
    /// <summary>
    /// Main menu button in the top bar that shows ad before going to main menu
    /// </summary>
    public class TopBarMainMenuButton : MonoBehaviour
    {
        private bool isLoadingMainMenu = false;

        public void LoadMainMenu()
        {
            if (isLoadingMainMenu) return;
            isLoadingMainMenu = true;

            // Reset time scale
            Time.timeScale = 1f;

            // Play ad first, then load main menu
            StartCoroutine(PlayAdThenLoadMainMenu());
        }

        private IEnumerator PlayAdThenLoadMainMenu()
        {
            bool adFinished = false;

            if (AdManager.Instance != null)
            {
                Debug.Log("[TopBarMainMenuButton] Showing ad before main menu");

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

            // Load main menu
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
