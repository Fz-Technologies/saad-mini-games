using UnityEngine;

namespace BasketBallFlap
{
    public class GoalMover : MonoBehaviour
{
    private float speed = 3f;
    private float destroyXPosition = -10f;
    
    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }
    
    private void Update()
    {
        // Move goal to the left
        transform.position += Vector3.left * speed * Time.deltaTime;
        
        // Destroy when off-screen
        if (transform.position.x < destroyXPosition)
        {
            Destroy(gameObject);
        }
    }
    }
}
