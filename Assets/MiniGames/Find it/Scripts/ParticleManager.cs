using UnityEngine;

namespace FindItGame
{
    public class ParticleManager : MonoBehaviour
    {
        public static ParticleManager Instance { get; private set; }
        
        [Header("Auto-Setup")]
        public bool createParticlesOnStart = true;
        
        [Header("Particle References")]
        public ParticleSystem correctParticles;
        public ParticleSystem wrongParticles;
        
        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }
        
        void Start()
        {
            if (createParticlesOnStart)
            {
                CreateAllParticles();
            }
        }
        
        public void CreateAllParticles()
        {
            // Create correct answer particles (green dust around item)
            correctParticles = CreateDustParticles("CorrectParticles", new Color(0f, 1f, 0f, 1f), 20, 0.8f);
            
            // Create wrong answer particles (red dust around item)
            wrongParticles = CreateDustParticles("WrongParticles", new Color(1f, 0f, 0f, 1f), 15, 0.6f);
        }
        
        ParticleSystem CreateDustParticles(string name, Color color, int maxParticles, float lifetime)
        {
            GameObject particleObj = new GameObject(name);
            particleObj.transform.SetParent(transform);
            particleObj.transform.position = Vector3.zero;
            
            ParticleSystem ps = particleObj.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = lifetime;
            main.startSpeed = 2f;
            main.startSize = 0.05f;
            main.startColor = color;
            main.maxParticles = maxParticles;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.playOnAwake = false;
            main.loop = false;
            
            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0;
            emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, maxParticles) });
            
            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.5f;
            shape.radiusThickness = 1f;
            shape.arc = 360f;
            shape.arcMode = ParticleSystemShapeMultiModeValue.Random;
            
            var colorOverLifetime = ps.colorOverLifetime;
            colorOverLifetime.enabled = true;
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new GradientColorKey[] { new GradientColorKey(color, 0f), new GradientColorKey(color, 1f) },
                new GradientAlphaKey[] { new GradientAlphaKey(0.8f, 0f), new GradientAlphaKey(0f, 1f) }
            );
            colorOverLifetime.color = gradient;
            
            var sizeOverLifetime = ps.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            AnimationCurve curve = new AnimationCurve();
            curve.AddKey(0f, 1f);
            curve.AddKey(1f, 0.3f);
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, curve);
            
            var renderer = particleObj.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.sortingOrder = 100;
            renderer.material = new Material(Shader.Find("Sprites/Default"));
            renderer.material.color = color;
            
            return ps;
        }
        
        public void PlayCorrectEffect(Vector3 position)
        {
            if (correctParticles != null)
            {
                ParticleSystem.MainModule main = correctParticles.main;
                main.simulationSpace = ParticleSystemSimulationSpace.World;
                correctParticles.transform.position = position;
                correctParticles.Clear();
                correctParticles.Play();
            }
        }
        
        public void PlayWrongEffect(Vector3 position)
        {
            if (wrongParticles != null)
            {
                ParticleSystem.MainModule main = wrongParticles.main;
                main.simulationSpace = ParticleSystemSimulationSpace.World;
                wrongParticles.transform.position = position;
                wrongParticles.Clear();
                wrongParticles.Play();
            }
        }
    }
}
