using UnityEngine;
using UnityEngine.SceneManagement;

public class TestButtonScript : MonoBehaviour
{
    public void LoadWordConnect()
    {
        Debug.Log("Loading WordConnectGame scene...");
        Screen.orientation = ScreenOrientation.Portrait;
        SceneManager.LoadScene("WordConnectGame");
    }
}
