using UnityEngine;

public class SetupHitParticles
{
    public static void Execute()
    {
        GameObject particleObj = GameObject.Find("HitParticles");
        if (particleObj == null) return;
        
        ParticleSystem ps = particleObj.GetComponent<ParticleSystem>();
        if (ps == null) return;
        
        // Main module
        var main = ps.main;
        main.startLifetime = 0.5f;
        main.startSpeed = 3f;
        main.startSize = 0.1f;
        main.startColor = Color.white;
        main.maxParticles = 20;
        main.loop = false;
        main.playOnAwake = false;
        
        // Emission
        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[] {
            new ParticleSystem.Burst(0f, 15, 20)
        });
        
        // Shape
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.3f;
        
        // Renderer
        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.material = new Material(Shader.Find("Sprites/Default"));
        
        Debug.Log("Hit particles configured!");
    }
}
