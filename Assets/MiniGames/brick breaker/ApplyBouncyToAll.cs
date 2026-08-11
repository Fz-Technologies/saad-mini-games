using UnityEngine;

public class ApplyBouncyToAll
{
    public static string Execute()
    {
        // Load the bouncy material
        PhysicsMaterial2D bouncyMat = null;
        #if UNITY_EDITOR
        bouncyMat = UnityEditor.AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>("Assets/Materials/BouncyMaterial.physicsMaterial2D");
        #endif
        
        if (bouncyMat == null)
        {
            return "Bouncy material not found";
        }
        
        string result = "";
        
        // Apply to walls
        string[] walls = { "WallLeft", "WallRight", "WallTop" };
        foreach (string wallName in walls)
        {
            GameObject wall = GameObject.Find(wallName);
            if (wall != null)
            {
                BoxCollider2D collider = wall.GetComponent<BoxCollider2D>();
                if (collider != null)
                {
                    collider.sharedMaterial = bouncyMat;
                    result += wallName + " updated. ";
                    #if UNITY_EDITOR
                    UnityEditor.EditorUtility.SetDirty(wall);
                    #endif
                }
            }
        }
        
        // Apply to paddle
        GameObject paddle = GameObject.Find("Paddle");
        if (paddle != null)
        {
            BoxCollider2D collider = paddle.GetComponent<BoxCollider2D>();
            if (collider != null)
            {
                collider.sharedMaterial = bouncyMat;
                result += "Paddle updated. ";
                #if UNITY_EDITOR
                UnityEditor.EditorUtility.SetDirty(paddle);
                #endif
            }
        }
        
        return result + "All colliders updated with bouncy material.";
    }
}
