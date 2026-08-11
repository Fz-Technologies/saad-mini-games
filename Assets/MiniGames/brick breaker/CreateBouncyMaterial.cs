using UnityEngine;

public class CreateBouncyMaterial
{
    public static string Execute()
    {
        PhysicsMaterial2D bouncyMat = new PhysicsMaterial2D("BouncyMaterial");
        bouncyMat.friction = 0f;
        bouncyMat.bounciness = 1f;
        
        #if UNITY_EDITOR
        UnityEditor.AssetDatabase.CreateAsset(bouncyMat, "Assets/Materials/BouncyMaterial.physicsMaterial2D");
        UnityEditor.AssetDatabase.SaveAssets();
        #endif
        
        return "Bouncy Physics Material 2D created at Assets/Materials/BouncyMaterial.physicsMaterial2D";
    }
}
