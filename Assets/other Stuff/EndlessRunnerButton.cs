using UnityEngine;
using UnityEngine.SceneManagement;

public class EndlessRunnerButton : MonoBehaviour
{
    public void LoadEndlessRunner()
    {
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        SceneManager.LoadScene("EndlessRunner");
    }
}
