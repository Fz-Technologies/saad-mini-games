using UnityEngine;
using System.Collections;

public class MainMenuLoader : MonoBehaviour
{
    void Start()
    {
        // Show loading panel when main menu starts
        if (LoadingManager.Instance != null)
        {
            LoadingManager.Instance.ShowLoadingPanel();
        }
    }
}
