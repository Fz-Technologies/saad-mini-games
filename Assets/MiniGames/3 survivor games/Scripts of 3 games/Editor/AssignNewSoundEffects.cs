using UnityEngine;
using UnityEditor;

public class AssignNewSoundEffects : MonoBehaviour
{
    [MenuItem("Tools/Assign New AAA Sound Effects")]
    public static void AssignAllSounds()
    {
        // Load all audio clips
        AudioClip playerAttack = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/player_attack.wav");
        AudioClip playerAttackVar1 = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/player_attack_var1.wav");
        AudioClip playerAttackVar2 = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/player_attack_var2.wav");
        AudioClip scattershot = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/ability_scattershot.wav");
        AudioClip enemyHit = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/enemy_hit.wav");
        AudioClip playerDamage = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/player_damage.wav");
        AudioClip coinPickup = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/coin_pickup.wav");
        AudioClip coinPickupVar1 = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/coin_pickup_var1.wav");
        AudioClip coinPickupVar2 = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/coin_pickup_var2.wav");
        
        if (playerAttack == null || scattershot == null || enemyHit == null || playerDamage == null || coinPickup == null)
        {
            Debug.LogError("Failed to load one or more audio clips from Assets/Audio/");
            return;
        }
        
        // 1. Assign to Player - AutoAttack component
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            AutoAttack autoAttack = player.GetComponent<AutoAttack>();
            if (autoAttack != null)
            {
                SerializedObject so = new SerializedObject(autoAttack);
                
                // Create array for attack sound variations
                SerializedProperty attackSoundsArray = so.FindProperty("playerAttackSounds");
                attackSoundsArray.ClearArray();
                attackSoundsArray.arraySize = 3;
                attackSoundsArray.GetArrayElementAtIndex(0).objectReferenceValue = playerAttack;
                attackSoundsArray.GetArrayElementAtIndex(1).objectReferenceValue = playerAttackVar1;
                attackSoundsArray.GetArrayElementAtIndex(2).objectReferenceValue = playerAttackVar2;
                
                so.FindProperty("scattershotSound").objectReferenceValue = scattershot;
                so.ApplyModifiedProperties();
                Debug.Log("✓ Assigned attack variations and scattershot to Player AutoAttack");
            }
            
            // Assign to Player - PlayerHealth component
            PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                SerializedObject so = new SerializedObject(playerHealth);
                so.FindProperty("playerDamageSound").objectReferenceValue = playerDamage;
                so.ApplyModifiedProperties();
                Debug.Log("✓ Assigned player damage sound to PlayerHealth");
            }
        }
        
        // 2. Assign to Bullet Prefab
        GameObject bulletPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Bullet.prefab");
        if (bulletPrefab != null)
        {
            Bullet bulletComponent = bulletPrefab.GetComponent<Bullet>();
            if (bulletComponent != null)
            {
                SerializedObject so = new SerializedObject(bulletComponent);
                so.FindProperty("enemyHitSound").objectReferenceValue = enemyHit;
                so.ApplyModifiedProperties();
                EditorUtility.SetDirty(bulletPrefab);
                Debug.Log("✓ Assigned enemy hit sound to Bullet prefab");
            }
        }
        
        // 3. Assign to Gem Prefab
        GameObject gemPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Gem.prefab");
        if (gemPrefab != null)
        {
            Gem gemComponent = gemPrefab.GetComponent<Gem>();
            if (gemComponent != null)
            {
                SerializedObject so = new SerializedObject(gemComponent);
                
                // Create array for coin pickup sound variations
                SerializedProperty coinSoundsArray = so.FindProperty("coinPickupSounds");
                coinSoundsArray.ClearArray();
                coinSoundsArray.arraySize = 3;
                coinSoundsArray.GetArrayElementAtIndex(0).objectReferenceValue = coinPickup;
                coinSoundsArray.GetArrayElementAtIndex(1).objectReferenceValue = coinPickupVar1;
                coinSoundsArray.GetArrayElementAtIndex(2).objectReferenceValue = coinPickupVar2;
                
                so.ApplyModifiedProperties();
                EditorUtility.SetDirty(gemPrefab);
                Debug.Log("✓ Assigned coin pickup variations to Gem prefab");
            }
        }
        
        AssetDatabase.SaveAssets();
        Debug.Log("========================================");
        Debug.Log("✅ ALL AAA SOUND EFFECTS ASSIGNED!");
        Debug.Log("========================================");
    }
}
