using UnityEngine;
using UnityEngine.SceneManagement;

public class ChessButton : MonoBehaviour
{
    public void LoadChess()
    {
        Debug.Log("Loading ChessGame scene...");
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        SceneManager.LoadScene("ChessGame");
    }
}
