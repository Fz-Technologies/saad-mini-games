using UnityEngine;

namespace FindItGame
{
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Movement Settings")]
        public float moveSpeed = 5f;
        public KeyCode upKey = KeyCode.W;
        public KeyCode downKey = KeyCode.S;
        public KeyCode leftKey = KeyCode.A;
        public KeyCode rightKey = KeyCode.D;
        
        [Header("Boundaries")]
        public float minX = -8f;
        public float maxX = 8f;
        public float minY = -4f;
        public float maxY = 4f;
        
        void Update()
        {
            Vector3 movement = Vector3.zero;
            
            if (Input.GetKey(upKey))
                movement.y += 1;
            if (Input.GetKey(downKey))
                movement.y -= 1;
            if (Input.GetKey(leftKey))
                movement.x -= 1;
            if (Input.GetKey(rightKey))
                movement.x += 1;
            
            if (movement != Vector3.zero)
            {
                movement.Normalize();
                transform.position += movement * moveSpeed * Time.deltaTime;
                
                // Clamp position to boundaries
                Vector3 pos = transform.position;
                pos.x = Mathf.Clamp(pos.x, minX, maxX);
                pos.y = Mathf.Clamp(pos.y, minY, maxY);
                transform.position = pos;
            }
        }
    }
}
