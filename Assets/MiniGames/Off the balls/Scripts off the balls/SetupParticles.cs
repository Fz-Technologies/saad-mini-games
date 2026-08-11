using UnityEngine;

namespace MiniGame_BallJumper
{
    public class SetupParticles
    {
    public static string Execute(string argsJson)
    {
        var args = JsonUtility.FromJson<ParticleArgs>(argsJson);
        
        GameObject particleObj = GameObject.Find(args.particlePath);
        if (particleObj == null) return "Particle object not found";
        
        ParticleSystem ps = particleObj.GetComponent<ParticleSystem>();
        if (ps == null) return "ParticleSystem component not found";
        
        var main = ps.main;
        main.duration = args.duration;
        main.startSize = args.startSize;
        main.startSpeed = args.startSpeed;
        main.loop = false;
        main.playOnAwake = true;
        
        string[] colorParts = args.color.Split(',');
        Color color = new Color(
            float.Parse(colorParts[0]),
            float.Parse(colorParts[1]),
            float.Parse(colorParts[2]),
            float.Parse(colorParts[3])
        );
        main.startColor = color;
        
        var emission = ps.emission;
        emission.rateOverTime = args.emissionRate;
        
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.5f;
        
        // Auto destroy
        var destroyScript = particleObj.AddComponent<ParticleSystemAutoDestroy>();
        
        return "Particle system configured successfully";
    }
}

[System.Serializable]
public class ParticleArgs
{
    public string particlePath;
    public string color;
    public float duration;
    public float startSize;
    public float startSpeed;
    public int emissionRate;
}

public class ParticleSystemAutoDestroy : MonoBehaviour
{
    private ParticleSystem ps;
    
    void Start()
    {
        ps = GetComponent<ParticleSystem>();
    }
    
    void Update()
    {
        if (ps != null && !ps.IsAlive())
        {
            Destroy(gameObject);
        }
    }
    }
}
