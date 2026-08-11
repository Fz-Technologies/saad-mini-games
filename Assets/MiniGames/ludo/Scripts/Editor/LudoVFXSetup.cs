using UnityEngine;
using UnityEditor;

/// <summary>
/// Editor tool to create particle effect prefabs for Ludo
/// </summary>
public class LudoVFXSetup : EditorWindow
{
    [MenuItem("Window/Ludo/Create VFX Prefabs")]
    public static void CreateVFXPrefabs()
    {
        string folderPath = "Assets/MiniGames/ludo/Prefabs/VFX";
        
        // Create folder if it doesn't exist
        if (!AssetDatabase.IsValidFolder(folderPath))
        {
            string[] folders = folderPath.Split('/');
            string currentPath = folders[0];
            
            for (int i = 1; i < folders.Length; i++)
            {
                string newPath = currentPath + "/" + folders[i];
                if (!AssetDatabase.IsValidFolder(newPath))
                {
                    AssetDatabase.CreateFolder(currentPath, folders[i]);
                }
                currentPath = newPath;
            }
        }

        // Create particle prefabs
        CreateDustParticle(folderPath);
        CreateSparkleParticle(folderPath);
        CreateCaptureExplosion(folderPath);
        CreateFinishConfetti(folderPath);
        CreateDiceRollPuff(folderPath);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog(
            "Success",
            "Particle effect prefabs created at:\n" + folderPath,
            "OK"
        );

        Debug.Log("[Ludo VFX] All particle prefabs created!");
    }

    private static void CreateDustParticle(string folderPath)
    {
        GameObject dustGO = new GameObject("DustParticle");
        ParticleSystem ps = dustGO.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.duration = 0.5f;
        main.startLifetime = 0.3f;
        main.startSpeed = 2f;
        main.startSize = 0.5f;
        main.startColor = new Color(0.7f, 0.6f, 0.5f, 0.5f);
        main.gravityModifier = 0.5f;
        main.maxParticles = 20;

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 15) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.3f;

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(0.5f, 0f), new GradientAlphaKey(0f, 1f) }
        );
        colorOverLifetime.color = gradient;

        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        AnimationCurve curve = new AnimationCurve(new Keyframe(0, 1), new Keyframe(1, 0));
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, curve);

        PrefabUtility.SaveAsPrefabAsset(dustGO, folderPath + "/DustParticle.prefab");
        DestroyImmediate(dustGO);
    }

    private static void CreateSparkleParticle(string folderPath)
    {
        GameObject sparkleGO = new GameObject("SparkleParticle");
        ParticleSystem ps = sparkleGO.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.duration = 0.5f;
        main.startLifetime = 0.4f;
        main.startSpeed = 1f;
        main.startSize = 0.3f;
        main.startColor = new Color(1f, 0.9f, 0.3f, 1f);
        main.maxParticles = 15;

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 10) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.2f;

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] { new GradientColorKey(Color.yellow, 0f), new GradientColorKey(Color.white, 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) }
        );
        colorOverLifetime.color = gradient;

        PrefabUtility.SaveAsPrefabAsset(sparkleGO, folderPath + "/SparkleParticle.prefab");
        DestroyImmediate(sparkleGO);
    }

    private static void CreateCaptureExplosion(string folderPath)
    {
        GameObject explosionGO = new GameObject("CaptureExplosion");
        ParticleSystem ps = explosionGO.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.duration = 0.6f;
        main.startLifetime = 0.5f;
        main.startSpeed = 5f;
        main.startSize = 0.7f;
        main.startColor = new Color(1f, 0.5f, 0.2f, 1f);
        main.maxParticles = 30;

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 25) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.1f;

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] { new GradientColorKey(Color.red, 0f), new GradientColorKey(Color.yellow, 0.5f), new GradientColorKey(Color.gray, 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) }
        );
        colorOverLifetime.color = gradient;

        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        AnimationCurve curve = new AnimationCurve(new Keyframe(0, 1), new Keyframe(1, 0.2f));
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, curve);

        PrefabUtility.SaveAsPrefabAsset(explosionGO, folderPath + "/CaptureExplosion.prefab");
        DestroyImmediate(explosionGO);
    }

    private static void CreateFinishConfetti(string folderPath)
    {
        GameObject confettiGO = new GameObject("FinishConfetti");
        ParticleSystem ps = confettiGO.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.duration = 1.5f;
        main.startLifetime = 2f;
        main.startSpeed = 6f;
        main.startSize = 0.4f;
        main.startColor = new ParticleSystem.MinMaxGradient(Color.red, Color.yellow);
        main.gravityModifier = 1f;
        main.maxParticles = 50;

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 40) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 25f;
        shape.radius = 0.1f;

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] { 
                new GradientColorKey(Color.red, 0f), 
                new GradientColorKey(Color.yellow, 0.3f), 
                new GradientColorKey(Color.green, 0.6f), 
                new GradientColorKey(Color.blue, 1f) 
            },
            new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.8f), new GradientAlphaKey(0f, 1f) }
        );
        colorOverLifetime.color = gradient;

        var rotation = ps.rotationOverLifetime;
        rotation.enabled = true;
        rotation.z = new ParticleSystem.MinMaxCurve(0, 360);

        PrefabUtility.SaveAsPrefabAsset(confettiGO, folderPath + "/FinishConfetti.prefab");
        DestroyImmediate(confettiGO);
    }

    private static void CreateDiceRollPuff(string folderPath)
    {
        GameObject puffGO = new GameObject("DiceRollPuff");
        ParticleSystem ps = puffGO.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.duration = 0.4f;
        main.startLifetime = 0.3f;
        main.startSpeed = 1.5f;
        main.startSize = 0.6f;
        main.startColor = new Color(1f, 1f, 1f, 0.3f);
        main.maxParticles = 10;

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 8) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.3f;

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(0.3f, 0f), new GradientAlphaKey(0f, 1f) }
        );
        colorOverLifetime.color = gradient;

        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        AnimationCurve curve = new AnimationCurve(new Keyframe(0, 0.5f), new Keyframe(1, 1.5f));
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, curve);

        PrefabUtility.SaveAsPrefabAsset(puffGO, folderPath + "/DiceRollPuff.prefab");
        DestroyImmediate(puffGO);
    }
}
