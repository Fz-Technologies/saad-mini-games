using UnityEngine;

public class TempSetInactive
{
    public static void Execute()
    {
        GameObject revivePanel = GameObject.Find("Canvas/RevivePanel");
        if (revivePanel != null)
        {
            revivePanel.SetActive(false);
            Debug.Log("RevivePanel set to inactive");
        }
    }
}
