using UnityEngine;
using UnityEngine.SceneManagement;

public class TankRushButton : MonoBehaviour
{
    public void LoadTankRush()
    {
        Screen.orientation = ScreenOrientation.Portrait;
        SceneManager.LoadScene("Tank Survivor.io");
    }
}
