using UnityEngine;
using UnityEngine.SceneManagement;

public class BrickBreakerButton : MonoBehaviour
{
    public void LoadBrickBreaker()
    {
        Debug.Log("Loading BrickBreaker scene...");
        Screen.orientation = ScreenOrientation.Portrait;
        SceneManager.LoadScene("BrickBreaker");
    }
}
