using UnityEngine;

public class ApplyBouncyMaterial
{
    public static string Execute()
    {
        // Find the ball
        GameObject ball = GameObject.Find("Ball");
        if (ball == null)
        {
            return "Ball not found";
        }
        
        // Load the bouncy material
        PhysicsMaterial2D bouncyMat = Resources.Load<PhysicsMaterial2D>("Materials/BouncyMaterial");
        if (bouncyMat == null)
        {
            // Try loading from Assets folder
            #if UNITY_EDITOR
            bouncyMat = UnityEditor.AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>("Assets/Materials/BouncyMaterial.physicsMaterial2D");
            #endif
        }
        
        if (bouncyMat == null)
        {
            return "Bouncy material not found";
        }
        
        // Apply to CircleCollider2D
        CircleCollider2D collider = ball.GetComponent<CircleCollider2D>();
        if (collider != null)
        {
            collider.sharedMaterial = bouncyMat;
            
            #if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(ball);
            #endif
            
            return "Bouncy material applied to Ball's CircleCollider2D";
        }
        
        return "CircleCollider2D not found on Ball";
    }
}
