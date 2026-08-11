namespace MiniGame_FlappyDragon
{
    using UnityEngine;

    /// <summary>
    /// Locks the camera position to prevent any unwanted movement for Flappy Dragon mini-game
    /// </summary>
    public class CameraLock : MonoBehaviour
    {
    [SerializeField] private Vector3 lockedPosition = new Vector3(0f, 2f, -10f);

    private void LateUpdate()
    {
        // Force camera to stay at locked position
        if (transform.position != lockedPosition)
        {
            transform.position = lockedPosition;
        }
    }
    }
}
