using UnityEngine;

namespace MiniGame_BallJumper
{
    public class SetupAdvancedParticles
    {
    // FIXED: Reusable curves and gradient to prevent memory leaks
    private static AnimationCurve s_velocityCurve;
    private static AnimationCurve s_sizeCurve;
    private static AnimationCurve s_widthCurve;
    private static Gradient s_gradient;
    
    static SetupAdvancedParticles()
    {
        // Initialize reusable objects once
        s_velocityCurve = new AnimationCurve();
        s_velocityCurve.AddKey(0f, 1f);
        s_velocityCurve.AddKey(1f, 0.2f);
        
        s_sizeCurve = new AnimationCurve();
        s_sizeCurve.AddKey(0f, 1f);
        s_sizeCurve.AddKey(1f, 0.1f);
        
        s_widthCurve = new AnimationCurve();
        s_widthCurve.AddKey(0f, 1.2f);
        s_widthCurve.AddKey(1f, 0.05f);
        
        s_gradient = new Gradient();
    }
    
    public static string Execute(string particleType)
    {
        GameObject particleObj = GameObject.Find(particleType);
        if (particleObj == null) return "Particle object not found: " + particleType;
        
        ParticleSystem ps = particleObj.GetComponent<ParticleSystem>();
        if (ps == null) return "ParticleSystem not found";
        
        var main = ps.main;
        main.loop = false;
        main.playOnAwake = false;
        main.startLifetime = 1.0f;
        main.startSpeed = new ParticleSystem.MinMaxCurve(5f, 10f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.04f, 0.08f); // Even smaller!
        main.gravityModifier = 2.5f; // Stronger gravity
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        
        // Random colors - white, light blue, light gray
        main.startColor = new ParticleSystem.MinMaxGradient(
            new Color(0.85f, 0.92f, 1f, 1f),
            new Color(1f, 1f, 1f, 1f)
        );
        
        // Emission
        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[] {
            new ParticleSystem.Burst(0f, 6, 10) // Even fewer particles
        });
        
        // Shape - emit in all directions
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.05f;
        
        // Velocity over lifetime - slow down
        var velocityOverLifetime = ps.velocityOverLifetime;
        velocityOverLifetime.enabled = true;
        velocityOverLifetime.space = ParticleSystemSimulationSpace.World;
        velocityOverLifetime.speedModifier = new ParticleSystem.MinMaxCurve(1f, s_velocityCurve);
        
        // Rotation over lifetime
        var rotationOverLifetime = ps.rotationOverLifetime;
        rotationOverLifetime.enabled = true;
        rotationOverLifetime.z = new ParticleSystem.MinMaxCurve(-360f, 360f);
        
        // Size over lifetime - shrink
        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, s_sizeCurve);
        
        // Color over lifetime - fade out
        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        s_gradient.SetKeys(
            new GradientColorKey[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) }
        );
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(s_gradient);
        
        // Trails - short and thick at top, thin at bottom
        var trails = ps.trails;
        trails.enabled = true;
        trails.ratio = 1f;
        trails.lifetime = 0.12f; // Even shorter trails
        trails.minVertexDistance = 0.04f;
        trails.worldSpace = true;
        trails.dieWithParticles = true;
        trails.sizeAffectsWidth = true;
        trails.inheritParticleColor = true;
        
        // Trail width curve - thick at top, thin at bottom
        trails.widthOverTrail = new ParticleSystem.MinMaxCurve(1f, s_widthCurve);
        
        // Renderer
        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.material = new Material(Shader.Find("Sprites/Default"));
        renderer.sortingOrder = 10;
        renderer.trailMaterial = new Material(Shader.Find("Sprites/Default"));
        
        return "Advanced particle system configured: " + particleType;
    }
    }
}
