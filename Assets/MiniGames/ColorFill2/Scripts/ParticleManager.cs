using UnityEngine;
using System.Collections.Generic;

namespace ColorFill2
{
    /// <summary>
    /// Manages all particle effects for juicy feedback
    /// </summary>
    public class ParticleManager : MonoBehaviour
{
    public static ParticleManager Instance { get; private set; }
    
    [Header("Particle Prefabs")]
    public GameObject fillParticlePrefab;
    public GameObject victoryParticlePrefab;
    
    [Header("Particle Pool")]
    private List<ParticleSystem> particlePool = new List<ParticleSystem>();
    private int poolSize = 20;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        
        InitializeParticlePool();
    }
    
    private void InitializeParticlePool()
    {
        // Create fill particle prefab if it doesn't exist
        if (fillParticlePrefab == null)
        {
            fillParticlePrefab = CreateFillParticlePrefab();
        }
        
        // Create victory particle prefab if it doesn't exist
        if (victoryParticlePrefab == null)
        {
            victoryParticlePrefab = CreateVictoryParticlePrefab();
        }
        
        // Pool fill particles
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(fillParticlePrefab, transform);
            obj.SetActive(false);
            ParticleSystem ps = obj.GetComponent<ParticleSystem>();
            particlePool.Add(ps);
        }
    }
    
    private GameObject CreateFillParticlePrefab()
    {
        GameObject obj = new GameObject("FillParticle");
        obj.transform.SetParent(transform);
        obj.SetActive(false); // Start inactive to prevent auto-play
        
        ParticleSystem ps = obj.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startLifetime = 0.5f;
        main.startSpeed = 2f;
        main.startSize = 0.15f;
        main.maxParticles = 15;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.loop = false; // Don't loop!
        main.playOnAwake = false; // Don't play automatically
        main.stopAction = ParticleSystemStopAction.Disable; // Disable when stopped
        
        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[] {
            new ParticleSystem.Burst(0f, 15)
        });
        
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.3f;
        
        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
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
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(gradient);
        
        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));
        
        // Renderer
        var renderer = obj.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.material = new Material(Shader.Find("Sprites/Default"));
        
        return obj;
    }
    
    private GameObject CreateVictoryParticlePrefab()
    {
        GameObject obj = new GameObject("VictoryParticle");
        obj.transform.SetParent(transform);
        obj.SetActive(false); // Start inactive to prevent auto-play
        
        // Create multiple particle systems for layered effect
        for (int i = 0; i < 3; i++)
        {
            GameObject child = new GameObject($"Layer{i}");
            child.transform.SetParent(obj.transform);
            child.transform.localPosition = Vector3.zero;
            
            ParticleSystem ps = child.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = 1.5f;
            main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 6f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.2f, 0.4f);
            main.maxParticles = 100;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.loop = false; // Don't loop!
            main.playOnAwake = false; // Don't play automatically
            main.stopAction = ParticleSystemStopAction.Disable; // Disable when stopped
            main.startColor = new ParticleSystem.MinMaxGradient(
                new Color(1f, 0.8f, 0.3f),
                new Color(1f, 0.3f, 0.8f)
            );
            
            var emission = ps.emission;
            emission.rateOverTime = 0;
            emission.SetBursts(new ParticleSystem.Burst[] {
                new ParticleSystem.Burst(0f, 50),
                new ParticleSystem.Burst(0.1f, 30),
                new ParticleSystem.Burst(0.2f, 20)
            });
            
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.5f;
            
            var velocityOverLifetime = ps.velocityOverLifetime;
            velocityOverLifetime.enabled = true;
            velocityOverLifetime.space = ParticleSystemSimulationSpace.World;
            velocityOverLifetime.y = new ParticleSystem.MinMaxCurve(-2f);
            
            var colorOverLifetime = ps.colorOverLifetime;
            colorOverLifetime.enabled = true;
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new GradientColorKey[] { 
                    new GradientColorKey(Color.white, 0f),
                    new GradientColorKey(new Color(1f, 0.9f, 0.5f), 0.5f),
                    new GradientColorKey(Color.white, 1f)
                },
                new GradientAlphaKey[] {
                    new GradientAlphaKey(1f, 0f),
                    new GradientAlphaKey(0.8f, 0.5f),
                    new GradientAlphaKey(0f, 1f)
                }
            );
            colorOverLifetime.color = new ParticleSystem.MinMaxGradient(gradient);
            
            // Renderer
            var renderer = child.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.material = new Material(Shader.Find("Sprites/Default"));
        }
        
        return obj;
    }
    
    public void PlayFillParticle(Vector3 position, Color color)
    {
        ParticleSystem ps = GetAvailableParticle();
        
        if (ps != null)
        {
            ps.transform.position = position;
            ps.gameObject.SetActive(true);
            
            var main = ps.main;
            main.startColor = new ParticleSystem.MinMaxGradient(color, Color.white);
            
            ps.Play();
            
            // Auto-deactivate after playing
            LeanTween.delayedCall(ps.gameObject, main.startLifetime.constant + 0.1f, () => {
                if (ps != null && ps.gameObject != null)
                {
                    ps.gameObject.SetActive(false);
                }
            });
        }
    }
    
    public void PlayVictoryParticles()
    {
        // DISABLED - No victory particles as requested
        // Victory should just show stars briefly then auto-advance to next level
    }
    
    private ParticleSystem GetAvailableParticle()
    {
        foreach (var ps in particlePool)
        {
            if (!ps.gameObject.activeInHierarchy)
            {
                return ps;
            }
        }
        
        // Pool exhausted, create new one
        GameObject obj = Instantiate(fillParticlePrefab, transform);
        ParticleSystem newPs = obj.GetComponent<ParticleSystem>();
        particlePool.Add(newPs);
        return newPs;
    }
    }
}
