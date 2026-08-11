using UnityEngine;
using UnityEngine.SceneManagement;

public class GrapplingGunButton : MonoBehaviour
{
    public void LoadGrapplingGun()
    {
        Debug.Log("Loading GrapplingGame scene...");
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        SceneManager.LoadScene("GrapplingGame");
    }
}
