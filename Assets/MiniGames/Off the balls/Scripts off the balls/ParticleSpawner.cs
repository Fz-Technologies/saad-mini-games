namespace MiniGame_BallJumper
{
    using UnityEngine;

    /// <summary>
    /// Spawns beautiful particle effects with lots of juice
    /// FIXED: Reuse gradient/curve to prevent memory leaks
    /// </summary>
    public class ParticleSpawner : MonoBehaviour
    {
        [Header("Particle Settings")]
        public int particleCount = 30;
        public float particleSize = 0.1f;
        public float particleSpeed = 10f;
        public float particleLifetime = 1f;
        public Color startColor = Color.white;
        public Color endColor = Color.white;
        public bool useGradient = true;
        
        [Header("Emission")]
        public bool burstEmission = true;
        public float emissionRadius = 0.2f;
        
        private ParticleSystem ps;
        
        // FIXED: Static reusable gradient and curve to prevent memory leaks
        private static Gradient s_reusableGradient;
        private static AnimationCurve s_reusableCurve;
        
        static ParticleSpawner()
        {
            // Initialize static reusable objects once
            s_reusableGradient = new Gradient();
            s_reusableCurve = new AnimationCurve();
            s_reusableCurve.AddKey(0f, 1f);
            s_reusableCurve.AddKey(1f, 0.2f);
        }

        private void Awake()
        {
            CreateParticleSystem();
        }

        private void Start()
        {
            if (burstEmission)
            {
                ps.Play();
                Destroy(gameObject, particleLifetime + 1f);
            }
        }

        private void CreateParticleSystem()
        {
            ps = gameObject.AddComponent<ParticleSystem>();
            
            // Main module
            var main = ps.main;
            main.startLifetime = particleLifetime;
            main.startSpeed = new ParticleSystem.MinMaxCurve(particleSpeed * 0.5f, particleSpeed);
            main.startSize = new ParticleSystem.MinMaxCurve(particleSize * 0.5f, particleSize);
            main.startColor = new ParticleSystem.MinMaxGradient(startColor, endColor);
            main.gravityModifier = 1f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = particleCount;
            main.loop = false;
            main.playOnAwake = true;
            
            // Emission
            var emission = ps.emission;
            emission.rateOverTime = 0;
            if (burstEmission)
            {
                emission.SetBursts(new ParticleSystem.Burst[] {
                    new ParticleSystem.Burst(0f, particleCount)
                });
            }
            
            // Shape - sphere emission
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = emissionRadius;
            
            // Color over lifetime
            var colorOverLifetime = ps.colorOverLifetime;
            colorOverLifetime.enabled = true;
            
            // FIXED: Reuse static gradient instead of creating new one
            s_reusableGradient.SetKeys(
                new GradientColorKey[] { 
                    new GradientColorKey(startColor, 0f), 
                    new GradientColorKey(endColor, 1f) 
                },
                new GradientAlphaKey[] { 
                    new GradientAlphaKey(1f, 0f), 
                    new GradientAlphaKey(0f, 1f) 
                }
            );
            colorOverLifetime.color = new ParticleSystem.MinMaxGradient(s_reusableGradient);
            
            // Size over lifetime - shrink
            var sizeOverLifetime = ps.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            
            // FIXED: Reuse static curve instead of creating new one
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, s_reusableCurve);
            
            // Renderer
            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.material = new Material(Shader.Find("Sprites/Default"));
            renderer.sortingOrder = 100;
        }

        /// <summary>
        /// Creates a particle effect at a position with custom settings
        /// </summary>
        public static GameObject CreateParticleEffect(Vector3 position, Color color, int count = 30, float size = 0.1f)
        {
            GameObject particleObj = new GameObject("ParticleEffect");
            particleObj.transform.position = position;
            
            ParticleSpawner spawner = particleObj.AddComponent<ParticleSpawner>();
            spawner.particleCount = count;
            spawner.particleSize = size;
            spawner.startColor = color;
            spawner.endColor = new Color(color.r, color.g, color.b, 0f);
            
            return particleObj;
        }
    }
}
