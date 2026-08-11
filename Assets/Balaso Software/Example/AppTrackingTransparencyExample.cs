using System.Collections;
using Balaso;
using UnityEngine;

public class AppTrackingTransparencyExample : MonoBehaviour
{
    IEnumerator Start()
    {
#if UNITY_IOS

        // Wait until Unity fully initializes
        yield return new WaitForSeconds(1.5f);

        AppTrackingTransparency.RegisterAppForAdNetworkAttribution();
        AppTrackingTransparency.UpdateConversionValue(3);

        AppTrackingTransparency.OnAuthorizationRequestDone += OnAuthorizationRequestDone;

        AppTrackingTransparency.AuthorizationStatus currentStatus =
            AppTrackingTransparency.TrackingAuthorizationStatus;

        Debug.Log("Current authorization status: " + currentStatus);

        if (currentStatus != AppTrackingTransparency.AuthorizationStatus.AUTHORIZED)
        {
            Debug.Log("Requesting authorization...");

            AppTrackingTransparency.RequestTrackingAuthorization();
        }

#endif
    }

#if UNITY_IOS

    private void OnAuthorizationRequestDone(
        AppTrackingTransparency.AuthorizationStatus status)
    {
        Debug.Log("Authorization Status: " + status);

        Debug.Log("IDFA: " +
            AppTrackingTransparency.IdentifierForAdvertising());
    }

#endif
}