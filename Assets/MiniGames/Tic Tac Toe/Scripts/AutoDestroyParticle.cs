using UnityEngine;

namespace TicTacToe
{
    /// <summary>
    /// Auto-destroys particle system GameObject after it finishes playing
    /// </summary>
    public class AutoDestroyParticle : MonoBehaviour
    {
        private void Start()
        {
            ParticleSystem ps = GetComponent<ParticleSystem>();
            if (ps != null)
            {
                // Destroy after duration + max lifetime
                float destroyTime = ps.main.duration + ps.main.startLifetime.constantMax + 0.5f;
                Destroy(gameObject, destroyTime);
            }
            else
            {
                // No particle system, destroy immediately
                Destroy(gameObject, 0.1f);
            }
        }

        /// <summary>
        /// Fix all particle prefabs - make them smaller, more particles, no loop, fix pink
        /// </summary>
        public static void FixAllParticles()
        {
            FixParticlePrefab("Assets/MiniGames/Tic Tac Toe/Prefabs/CellClickParticles.prefab", 
                new Color(0.3f, 0.7f, 1f), 50, 0.08f);
            FixParticlePrefab("Assets/MiniGames/Tic Tac Toe/Prefabs/AIMoveParticles.prefab", 
                new Color(1f, 0.4f, 0.3f), 50, 0.08f);
            FixCelebrationPrefab("Assets/MiniGames/Tic Tac Toe/Prefabs/CelebrationParticles.prefab");
            
            Debug.Log("✅ All particles fixed: No loop, smaller size (0.08), more particles (50/120), colors fixed!");
        }

        private static void FixParticlePrefab(string path, Color color, int count, float size)
        {
            GameObject prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) return;

            GameObject instance = UnityEditor.PrefabUtility.InstantiatePrefab(prefab) as GameObject;
            ParticleSystem ps = instance.GetComponent<ParticleSystem>();
            
            if (ps != null)
            {
                var main = ps.main;
                main.loop = false; // NO LOOPING
                main.startSize = size; // SMALLER
                main.maxParticles = count; // MORE PARTICLES
                main.stopAction = ParticleSystemStopAction.Destroy;
                
                // Fix renderer (pink issue)
                var renderer = ps.GetComponent<ParticleSystemRenderer>();
                Material mat = new Material(Shader.Find("Particles/Standard Unlit"));
                mat.SetColor("_Color", color);
                renderer.material = mat;
            }

            UnityEditor.PrefabUtility.SaveAsPrefabAsset(instance, path);
            Object.DestroyImmediate(instance);
        }

        private static void FixCelebrationPrefab(string path)
        {
            GameObject prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) return;

            GameObject instance = UnityEditor.PrefabUtility.InstantiatePrefab(prefab) as GameObject;
            ParticleSystem ps = instance.GetComponent<ParticleSystem>();
            
            if (ps != null)
            {
                var main = ps.main;
                main.loop = false; // NO LOOPING
                main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.12f); // MUCH SMALLER
                main.maxParticles = 120; // MORE PARTICLES
                main.stopAction = ParticleSystemStopAction.Destroy;
                
                // Fix renderer (pink issue)
                var renderer = ps.GetComponent<ParticleSystemRenderer>();
                Material mat = new Material(Shader.Find("Particles/Standard Unlit"));
                mat.SetColor("_Color", Color.white);
                renderer.material = mat;
            }

            UnityEditor.PrefabUtility.SaveAsPrefabAsset(instance, path);
            Object.DestroyImmediate(instance);
        }
    }
}
