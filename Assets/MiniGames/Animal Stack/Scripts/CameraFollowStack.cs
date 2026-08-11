using UnityEngine;

namespace AnimalStack
{
    public class CameraFollowStack : MonoBehaviour
    {
        [Header("Follow Settings")]
        [Tooltip("How smoothly the camera follows the stack")]
        public float smoothSpeed = 2f;
        
        [Tooltip("Offset above the highest animal")]
        public float verticalOffset = 3f;
        
        [Tooltip("Minimum Y position for the camera")]
        public float minY = 0f;
        
        [Tooltip("Tag to identify stacked animals")]
        public string animalTag = "Animal";
        
        private float targetY;
        private Vector3 initialPosition;
        private float highestEverY; // Track highest point camera has reached
        
        void Start()
        {
            initialPosition = transform.position;
            targetY = initialPosition.y;
            highestEverY = initialPosition.y;
            
            // Set minY to initial camera position if not manually set
            if (minY == 0f)
            {
                minY = initialPosition.y;
            }
        }
        
        void LateUpdate()
        {
            // Find the highest animal in the scene
            GameObject[] animals = GameObject.FindGameObjectsWithTag(animalTag);
            
            if (animals.Length > 0)
            {
                float highestY = float.MinValue;
                
                foreach (GameObject animal in animals)
                {
                    if (animal.transform.position.y > highestY)
                    {
                        highestY = animal.transform.position.y;
                    }
                }
                
                // Set target Y to highest animal + offset
                float desiredY = highestY + verticalOffset;
                
                // Camera only moves UP, never down (until game restarts)
                targetY = Mathf.Max(desiredY, highestEverY, minY);
                
                // Update highest ever Y
                if (targetY > highestEverY)
                {
                    highestEverY = targetY;
                }
            }
            
            // Smoothly move camera to target position (upward only)
            Vector3 targetPosition = new Vector3(
                transform.position.x, 
                targetY, 
                transform.position.z
            );
            
            // Only lerp if target is above current position
            if (targetPosition.y > transform.position.y)
            {
                transform.position = Vector3.Lerp(
                    transform.position, 
                    targetPosition, 
                    Time.deltaTime * smoothSpeed
                );
            }
        }
    }
}
