using UnityEngine;

public class SetupGameOver
{
    public static void Execute()
    {
        GameObject panel = GameObject.Find("GameOverPanel");
        if (panel != null)
        {
            panel.SetActive(false);
        }
        Debug.Log("Game Over panel deactivated");
    }
}
