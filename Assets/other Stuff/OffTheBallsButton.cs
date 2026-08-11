using UnityEngine;
using UnityEngine.SceneManagement;

public class OffTheBallsButton : MonoBehaviour
{
    public void LoadOffTheBalls()
    {
        Debug.Log("Loading Off the balls scene...");
        Screen.orientation = ScreenOrientation.Portrait;
        SceneManager.LoadScene("Off the balls");
    }
}
