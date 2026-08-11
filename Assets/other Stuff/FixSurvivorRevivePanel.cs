using UnityEngine;

public class FixSurvivorRevivePanel
{
    public static void Execute()
    {
        // Find and set RevivePanel inactive
        GameObject revivePanel = GameObject.Find("Canvas/RevivePanel");
        if (revivePanel != null)
        {
            revivePanel.SetActive(false);
            Debug.Log("Survivor.io RevivePanel set to inactive");
        }
        else
        {
            Debug.LogError("RevivePanel not found!");
        }
    }
}
