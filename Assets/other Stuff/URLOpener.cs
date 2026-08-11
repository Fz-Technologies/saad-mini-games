using UnityEngine;

/// <summary>
/// Simple script to open URLs in the browser
/// Attach to buttons and call OpenURL() with the URL as parameter
/// </summary>
public class URLOpener : MonoBehaviour
{
    /// <summary>
    /// Open a URL in the default browser
    /// </summary>
    public void OpenURL(string url)
    {
        if (!string.IsNullOrEmpty(url))
        {
            Debug.Log($"[URLOpener] Opening URL: {url}");
            Application.OpenURL(url);
        }
        else
        {
            Debug.LogError("[URLOpener] URL is null or empty!");
        }
    }
    
    /// <summary>
    /// Open Terms of Use page
    /// </summary>
    public void OpenTermsOfUse()
    {
        OpenURL("https://www.fshglobal.my.id/conditions");
    }
    
    /// <summary>
    /// Open Privacy Policy page
    /// </summary>
    public void OpenPrivacyPolicy()
    {
        OpenURL("https://www.fshglobal.my.id/privacy-policy");
    }
}
