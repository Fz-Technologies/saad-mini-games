namespace MiniGame_Chess
{
    using UnityEngine;

    /// <summary>
    /// Sets up the camera to view the chess board
    /// </summary>
    public class CameraSetup : MonoBehaviour
    {
        private Camera cam;
        
        private void Start()
        {
            SetupCamera();
        }
        
        private void Update()
        {
            // Force camera size every frame to override any other scripts
            if (cam != null)
            {
                cam.orthographicSize = 16f; // Adjusted for proper board view
            }
        }

        /// <summary>
        /// Configure camera for optimal board viewing
        /// </summary>
        private void SetupCamera()
        {
            cam = GetComponent<Camera>();
            if (cam == null)
            {
                cam = gameObject.AddComponent<Camera>();
            }

            cam.orthographic = true;
            // Adjusted for proper board view
            cam.orthographicSize = 16f;
            transform.position = new Vector3(0, 0, -10);
            cam.backgroundColor = new Color(0.1f, 0.1f, 0.15f);
        }
    }
}
