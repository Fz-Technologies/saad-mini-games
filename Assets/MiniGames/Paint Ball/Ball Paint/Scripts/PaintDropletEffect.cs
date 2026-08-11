using UnityEngine;

namespace BallPaintGame
{
    /// <summary>
    /// Creates small paint droplet particle effects behind the ball
    /// </summary>
    public class PaintDropletEffect : MonoBehaviour
    {
        [Header("Particle Settings")]
        [Tooltip("Number of droplets to spawn per tile")]
        public int dropletsPerTile = 20;
        
        [Tooltip("Size of each droplet in world units (will be very small for Canvas UI)")]
        public float dropletSize = 0.08f;
        
        [Tooltip("How long droplets stay visible")]
        public float dropletLifetime = 1.5f;
        
        [Tooltip("Gravity effect on droplets")]
        public float gravity = 0.5f;
        
        [Tooltip("Random spread of droplets in world units")]
        public float spread = 0.15f;
        
        [Header("References")]
        public ParticleSystem particleSystem;
        
        private BallController ballController;
        private ParticleSystem.MainModule mainModule;
        private ParticleSystem.EmissionModule emissionModule;
        private ParticleSystem.ShapeModule shapeModule;
        private ParticleSystem.ColorOverLifetimeModule colorModule;
        
        private void Start()
        {
            // Find ball controller
            ballController = GetComponentInParent<BallController>();
            
            // Create particle system if not assigned
            if (particleSystem == null)
            {
                CreateParticleSystem();
            }
            
            ConfigureParticleSystem();
        }
        
        private void CreateParticleSystem()
        {
            // Create GameObject for particle system
            GameObject psObj = new GameObject("PaintDroplets");
            psObj.transform.SetParent(transform);
            psObj.transform.localPosition = Vector3.zero;
            psObj.transform.localRotation = Quaternion.identity;
            psObj.transform.localScale = Vector3.one;
            
            // Add particle system component
            particleSystem = psObj.AddComponent<ParticleSystem>();
            
            // Add particle system renderer
            ParticleSystemRenderer renderer = psObj.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.sortingLayerName = "Default";
            renderer.sortingOrder = 3; // Between trail (5) and tiles
            
            // Use default material or create one
            renderer.material = new Material(Shader.Find("Sprites/Default"));
        }
        
        private void ConfigureParticleSystem()
        {
            if (particleSystem == null) return;
            
            // Main module
            mainModule = particleSystem.main;
            mainModule.startLifetime = dropletLifetime;
            mainModule.startSpeed = new ParticleSystem.MinMaxCurve(0.5f, 1.5f);
            mainModule.startSize = new ParticleSystem.MinMaxCurve(dropletSize * 0.5f, dropletSize);
            mainModule.startRotation = new ParticleSystem.MinMaxCurve(0f, 360f);
            mainModule.gravityModifier = gravity;
            mainModule.simulationSpace = ParticleSystemSimulationSpace.World;
            mainModule.maxParticles = 200;
            mainModule.playOnAwake = false; // Don't play automatically
            mainModule.loop = false; // Don't loop - burst only
            
            // Emission module - use bursts instead of rate over time
            emissionModule = particleSystem.emission;
            emissionModule.rateOverTime = 0; // No continuous emission
            
            // Shape module - emit in all directions
            shapeModule = particleSystem.shape;
            shapeModule.enabled = true;
            shapeModule.shapeType = ParticleSystemShapeType.Sphere;
            shapeModule.radius = spread;
            shapeModule.radiusThickness = 1f;
            
            // Color over lifetime - fade out
            colorModule = particleSystem.colorOverLifetime;
            colorModule.enabled = true;
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new GradientColorKey[] { 
                    new GradientColorKey(Color.white, 0f),
                    new GradientColorKey(Color.white, 1f)
                },
                new GradientAlphaKey[] { 
                    new GradientAlphaKey(1f, 0f),
                    new GradientAlphaKey(0f, 1f)
                }
            );
            colorModule.color = gradient;
            
            // Size over lifetime - shrink
            var sizeModule = particleSystem.sizeOverLifetime;
            sizeModule.enabled = true;
            AnimationCurve sizeCurve = new AnimationCurve();
            sizeCurve.AddKey(0f, 1f);
            sizeCurve.AddKey(1f, 0.3f);
            sizeModule.size = new ParticleSystem.MinMaxCurve(1f, sizeCurve);
            
            // Set initial color from ball
            if (ballController != null)
            {
                SetColor(ballController.paintColor);
            }
        }
        
        /// <summary>
        /// Spawn a burst of droplets at current position (called when ball lands on a tile)
        /// </summary>
        public void SpawnBurst()
        {
            if (particleSystem == null) return;
            
            // Emit a burst of particles
            particleSystem.Emit(dropletsPerTile);
        }
        
        /// <summary>
        /// Set the color of droplets
        /// </summary>
        public void SetColor(Color color)
        {
            if (particleSystem == null) return;
            
            mainModule = particleSystem.main;
            mainModule.startColor = color;
        }
        
        /// <summary>
        /// Enable or disable droplet emission
        /// </summary>
        public void SetEnabled(bool enabled)
        {
            if (particleSystem == null) return;
            
            // For burst mode, enabled just controls whether SpawnBurst works
            this.enabled = enabled;
        }
        
        /// <summary>
        /// Clear all existing droplets
        /// </summary>
        public void Clear()
        {
            if (particleSystem != null)
            {
                particleSystem.Clear();
            }
        }
        
        private void OnDestroy()
        {
            if (particleSystem != null && particleSystem.gameObject != this.gameObject)
            {
                Destroy(particleSystem.gameObject);
            }
        }
    }
}
