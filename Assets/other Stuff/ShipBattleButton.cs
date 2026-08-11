using UnityEngine;
using UnityEngine.SceneManagement;

public class ShipBattleButton : MonoBehaviour
{
    public void LoadShipBattle()
    {
        Screen.orientation = ScreenOrientation.Portrait;
        SceneManager.LoadScene("Ship Survivor.io");
    }
}
