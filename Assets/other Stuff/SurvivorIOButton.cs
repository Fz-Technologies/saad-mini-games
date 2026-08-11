using UnityEngine;
using UnityEngine.SceneManagement;

public class SurvivorIOButton : MonoBehaviour
{
    public void LoadSurvivorIO()
    {
        Screen.orientation = ScreenOrientation.Portrait;
        SceneManager.LoadScene("survivor.io");
    }
}
