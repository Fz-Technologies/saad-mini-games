using UnityEngine;

namespace TowerGame
{
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 3f;
    public Vector3 offset;

    private Vector3 initialPosition;

    void Start()
    {
        initialPosition = transform.position;
        if (offset == Vector3.zero)
        {
            offset = initialPosition;
        }
    }

    void LateUpdate()
    {
        if (target != null)
        {
            Vector3 desiredPosition = new Vector3(
                initialPosition.x,
                target.position.y + offset.y,
                initialPosition.z
            );

            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
            transform.position = smoothedPosition;
        }
    }
}
}
