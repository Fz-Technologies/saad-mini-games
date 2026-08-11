namespace MiniGame_BrickBreaker
{
    using UnityEngine;

    public class SimpleParticleSpawner : MonoBehaviour
    {
        // Reusable static instances to avoid garbage allocation
        private static Material particleMaterial;
        private static Gradient dustGradient;
        private static Gradient sparkGradient;
        private static AnimationCurve dustSizeCurve;
        private static AnimationCurve sparkSizeCurve;
        private static AnimationCurve tinyDustSizeCurve;
        
        private static Material GetParticleMaterial()
        {
            if (particleMaterial == null)
            {
                particleMaterial = new Material(Shader.Find("Sprites/Default"));
            }
            return particleMaterial;
        }
        
        private static void InitializeReusableObjects()
        {
            if (dustGradient == null)
            {
                dustGradient = new Gradient();
                dustGradient.SetKeys(
                    new GradientColorKey[] { new GradientColorKey(Color.white, 0.0f), new GradientColorKey(Color.white, 1.0f) },
                    new GradientAlphaKey[] { new GradientAlphaKey(1.0f, 0.0f), new GradientAlphaKey(0.0f, 1.0f) }
                );
            }
            
            if (sparkGradient == null)
            {
                sparkGradient = new Gradient();
                sparkGradient.SetKeys(
                    new GradientColorKey[] { new GradientColorKey(Color.white, 0.0f), new GradientColorKey(Color.white, 1.0f) },
                    new GradientAlphaKey[] { new GradientAlphaKey(1.0f, 0.0f), new GradientAlphaKey(0.0f, 1.0f) }
                );
            }
            
            if (dustSizeCurve == null)
            {
                dustSizeCurve = new AnimationCurve();
                dustSizeCurve.AddKey(0.0f, 1.0f);
                dustSizeCurve.AddKey(1.0f, 0.0f);
            }
            
            if (sparkSizeCurve == null)
            {
                sparkSizeCurve = new AnimationCurve();
                sparkSizeCurve.AddKey(0.0f, 1.0f);
                sparkSizeCurve.AddKey(1.0f, 0.2f);
            }
            
            if (tinyDustSizeCurve == null)
            {
                tinyDustSizeCurve = new AnimationCurve();
                tinyDustSizeCurve.AddKey(0.0f, 0.5f);
                tinyDustSizeCurve.AddKey(0.5f, 1.0f);
                tinyDustSizeCurve.AddKey(1.0f, 0.0f);
            }
        }
        
        // REDUCED particle counts to fix lag (was 80, now 30)
        public static GameObject CreateDustParticles(Vector3 position, Color color, int particleCount = 30, float size = 0.06f)
        {
            InitializeReusableObjects();
            
            GameObject particleObj = ParticlePool.Instance.GetDustParticle();
            particleObj.transform.position = position;
            
            ParticleSystem ps = particleObj.GetComponent<ParticleSystem>();
            if (ps == null)
            {
                ps = particleObj.AddComponent<ParticleSystem>();
            }
            
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            
            var main = ps.main;
            main.duration = 0.3f; // Reduced from 0.4f
            main.startLifetime = 0.3f;
            main.startSpeed = 2.5f;
            main.startSize = size;
            main.startColor = color;
            main.gravityModifier = 0.5f;
            main.maxParticles = particleCount * 2; // Reduced multiplier
            main.loop = false;
            main.playOnAwake = false;
            
            var emission = ps.emission;
            emission.rateOverTime = 0;
            emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, particleCount) });
            
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.15f;
            
            var velocityOverLifetime = ps.velocityOverLifetime;
            velocityOverLifetime.enabled = true;
            velocityOverLifetime.space = ParticleSystemSimulationSpace.World;
            velocityOverLifetime.x = new ParticleSystem.MinMaxCurve(-1f, 1f);
            velocityOverLifetime.y = new ParticleSystem.MinMaxCurve(-1f, 1f);
            velocityOverLifetime.z = new ParticleSystem.MinMaxCurve(0f, 0f);
            
            var colorOverLifetime = ps.colorOverLifetime;
            colorOverLifetime.enabled = true;
            // Reuse static gradient, just multiply by color
            colorOverLifetime.color = new ParticleSystem.MinMaxGradient(color, color * 0.5f);
            
            var sizeOverLifetime = ps.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, dustSizeCurve);
            
            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.material = GetParticleMaterial();
            
            ps.Clear();
            ps.Play();
            
            return particleObj;
        }
        
        // REDUCED spark particles (was 70, now 25)
        public static GameObject CreateSparkParticles(Vector3 position, Color color, int particleCount = 25, float size = 0.04f)
        {
            InitializeReusableObjects();
            
            GameObject particleObj = ParticlePool.Instance.GetSparkParticle();
            particleObj.transform.position = position;
            
            ParticleSystem ps = particleObj.GetComponent<ParticleSystem>();
            if (ps == null)
            {
                ps = particleObj.AddComponent<ParticleSystem>();
            }
            
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            
            var main = ps.main;
            main.duration = 0.25f; // Reduced from 0.3f
            main.startLifetime = 0.25f;
            main.startSpeed = 4f;
            main.startSize = size;
            main.startColor = color;
            main.gravityModifier = 1.5f;
            main.maxParticles = particleCount * 2;
            main.loop = false;
            main.playOnAwake = false;
            
            var emission = ps.emission;
            emission.rateOverTime = 0;
            emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, particleCount) });
            
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 45f;
            shape.radius = 0.05f;
            
            var colorOverLifetime = ps.colorOverLifetime;
            colorOverLifetime.enabled = true;
            colorOverLifetime.color = new ParticleSystem.MinMaxGradient(color, color * 0.5f);
            
            var sizeOverLifetime = ps.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, sparkSizeCurve);
            
            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.material = GetParticleMaterial();
            
            ps.Clear();
            ps.Play();
            
            return particleObj;
        }
        
        // REDUCED tiny dust (was 60, now 20)
        public static GameObject CreateTinyDustPuff(Vector3 position, Color color, int particleCount = 20)
        {
            InitializeReusableObjects();
            
            GameObject particleObj = ParticlePool.Instance.GetTinyDustParticle();
            particleObj.transform.position = position;
            
            ParticleSystem ps = particleObj.GetComponent<ParticleSystem>();
            if (ps == null)
            {
                ps = particleObj.AddComponent<ParticleSystem>();
            }
            
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            
            var main = ps.main;
            main.duration = 0.2f; // Reduced from 0.25f
            main.startLifetime = 0.2f;
            main.startSpeed = 1f;
            main.startSize = 0.04f;
            main.startColor = color;
            main.gravityModifier = 0.2f;
            main.maxParticles = particleCount * 2;
            main.loop = false;
            main.playOnAwake = false;
            
            var emission = ps.emission;
            emission.rateOverTime = 0;
            emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, particleCount) });
            
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.12f;
            
            var colorOverLifetime = ps.colorOverLifetime;
            colorOverLifetime.enabled = true;
            colorOverLifetime.color = new ParticleSystem.MinMaxGradient(color * 0.5f, color * 0.2f);
            
            var sizeOverLifetime = ps.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, tinyDustSizeCurve);
            
            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.material = GetParticleMaterial();
            
            ps.Clear();
            ps.Play();
            
            return particleObj;
        }
    }
}
