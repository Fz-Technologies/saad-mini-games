#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using MiniGame_BrickBreaker;

public class AssignParticleEffects
{
    public static void Execute()
    {
        AssignEffectsToBrickPrefab();
        AssignEffectToPaddle();
    }

    static void AssignEffectsToBrickPrefab()
    {
        // Load the brick prefab
        GameObject brickPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Brick.prefab");
        if (brickPrefab == null)
        {
            Debug.LogError("Brick prefab not found at Assets/Prefabs/Brick.prefab");
            return;
        }

        // Load particle effect prefabs
        GameObject hitEffect = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/JMO Assets/Cartoon FX Remaster/CFXR Prefabs/Impacts/CFXR Hit D 3D (Yellow).prefab");
        GameObject destroyEffect = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/JMO Assets/Cartoon FX Remaster/CFXR Prefabs/Misc/CFXR Magic Poof.prefab");
        GameObject explosionEffect = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/JMO Assets/Cartoon FX Remaster/CFXR Prefabs/Explosions/CFXR Explosion 1.prefab");
        GameObject duplicateEffect = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/JMO Assets/Cartoon FX Remaster/CFXR Prefabs/Impacts/CFXR Impact Glowing HDR (Blue).prefab");

        // Get the BrickController component
        BrickController brickController = brickPrefab.GetComponent<BrickController>();
        if (brickController == null)
        {
            Debug.LogError("BrickController component not found on brick prefab");
            return;
        }

        // Assign the effects
        brickController.hitEffectPrefab = hitEffect;
        brickController.destroyEffectPrefab = destroyEffect;
        brickController.explosionEffectPrefab = explosionEffect;
        brickController.duplicateEffectPrefab = duplicateEffect;

        // Mark the prefab as dirty and save
        EditorUtility.SetDirty(brickPrefab);
        AssetDatabase.SaveAssets();
        
        Debug.Log("Particle effects assigned to Brick prefab successfully!");
    }

    static void AssignEffectToPaddle()
    {
        // Find the paddle in the scene
        GameObject paddle = GameObject.Find("Paddle");
        if (paddle == null)
        {
            Debug.LogError("Paddle not found in scene");
            return;
        }

        // Load particle effect prefab
        GameObject paddleHitEffect = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/JMO Assets/Cartoon FX Remaster/CFXR Prefabs/Impacts/CFXR Impact Glowing HDR (Blue).prefab");

        // Get the PaddleController component
        PaddleController paddleController = paddle.GetComponent<PaddleController>();
        if (paddleController == null)
        {
            Debug.LogError("PaddleController component not found on paddle");
            return;
        }

        // Assign the effect
        paddleController.ballHitEffectPrefab = paddleHitEffect;

        Debug.Log("Particle effect assigned to Paddle successfully!");
    }
}
#endif
