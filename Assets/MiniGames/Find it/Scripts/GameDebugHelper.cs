using UnityEngine;

namespace FindItGame
{
    public class GameDebugHelper : MonoBehaviour
{
    private GameManager gameManager;
    
    void Start()
    {
        gameManager = GetComponent<GameManager>();
    }
    
    void Update()
    {
        // Press R to restart game
        if (Input.GetKeyDown(KeyCode.R))
        {
            gameManager.RestartGame();
            Debug.Log("Game restarted!");
        }
        
        // Press Escape to quit
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
            Debug.Log("Quitting game...");
        }
    }
    
    void OnGUI()
    {
        // Debug text disabled - remove on-screen instructions
        /*
        GUIStyle style = new GUIStyle();
        style.fontSize = 20;
        style.normal.textColor = Color.white;
        
        GUI.Label(new Rect(10, Screen.height - 80, 400, 30), "Press R to Restart", style);
        GUI.Label(new Rect(10, Screen.height - 50, 400, 30), "Press ESC to Quit", style);
        */
    }
    }
}
