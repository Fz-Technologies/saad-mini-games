using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// Button that shoots flames when pressed and can be dragged around the screen
/// </summary>
public class FlameThrowerButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    [Header("References")]
    [Tooltip("The particle system for the flame effect")]
    public ParticleSystem flameEffect;
    
    [Header("Flame Settings")]
    [Tooltip("Duration flames play after releasing button")]
    public float flameDuration = 0.5f;
    
    [Header("Button Appearance")]
    [Tooltip("Color when button is pressed")]
    public Color pressedColor = new Color(1f, 0.5f, 0f, 1f); // Orange
    
    [Tooltip("Normal button color")]
    public Color normalColor = Color.white;
    
    private Image buttonImage;
    private RectTransform rectTransform;
    private Canvas canvas;
    private bool isFlameThrowing = false;
    private float flameTimer = 0f;
    
    private void Awake()
    {
        // Get components
        buttonImage = GetComponent<Image>();
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        
        // Find flame effect if not assigned
        if (flameEffect == null)
        {
            flameEffect = GetComponentInChildren<ParticleSystem>();
        }
        
        // Setup flame effect
        if (flameEffect != null)
        {
            // Position it at the top of the button
            flameEffect.transform.localPosition = new Vector3(0, 150, 0);
            flameEffect.transform.localRotation = Quaternion.Euler(-90, 0, 0);
            
            // Stop it initially
            flameEffect.Stop();
            
            // Configure particle system for flame effect
            var main = flameEffect.main;
            main.startLifetime = 0.8f;
            main.startSpeed = 5f;
            main.startSize = 0.5f;
            main.maxParticles = 100;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            
            // Shape - cone for flame spread
            var shape = flameEffect.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 15f;
            shape.radius = 0.1f;
            
            // Color over lifetime (yellow to red to black)
            var colorOverLifetime = flameEffect.colorOverLifetime;
            colorOverLifetime.enabled = true;
            
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new GradientColorKey[] { 
                    new GradientColorKey(new Color(1f, 1f, 0.5f), 0f), // Bright yellow
                    new GradientColorKey(new Color(1f, 0.5f, 0f), 0.3f), // Orange
                    new GradientColorKey(new Color(1f, 0f, 0f), 0.7f), // Red
                    new GradientColorKey(new Color(0.2f, 0f, 0f), 1f) // Dark red
                },
                new GradientAlphaKey[] { 
                    new GradientAlphaKey(1f, 0f),
                    new GradientAlphaKey(0.8f, 0.5f),
                    new GradientAlphaKey(0f, 1f)
                }
            );
            colorOverLifetime.color = gradient;
            
            // Size over lifetime (grow then shrink)
            var sizeOverLifetime = flameEffect.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            AnimationCurve sizeCurve = new AnimationCurve();
            sizeCurve.AddKey(0f, 0.3f);
            sizeCurve.AddKey(0.3f, 1f);
            sizeCurve.AddKey(1f, 0.1f);
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, sizeCurve);
            
            // Emission
            var emission = flameEffect.emission;
            emission.rateOverTime = 50f;
        }
        
        // Set initial button color
        if (buttonImage != null)
        {
            buttonImage.color = normalColor;
        }
    }
    
    private void Update()
    {
        // Handle flame duration after release
        if (flameTimer > 0f)
        {
            flameTimer -= Time.deltaTime;
            
            if (flameTimer <= 0f)
            {
                StopFlame();
            }
        }
    }
    
    public void OnPointerDown(PointerEventData eventData)
    {
        // Start flame thrower
        Debug.Log("[FlameThrowerButton] Button pressed - starting flames!");
        StartFlame();
        
        // Change button appearance
        if (buttonImage != null)
        {
            buttonImage.color = pressedColor;
        }
    }
    
    public void OnPointerUp(PointerEventData eventData)
    {
        // Stop flame thrower after a short duration
        Debug.Log("[FlameThrowerButton] Button released - stopping flames...");
        flameTimer = flameDuration;
        
        // Reset button appearance
        if (buttonImage != null)
        {
            buttonImage.color = normalColor;
        }
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        // Move the button with the touch/mouse
        if (rectTransform != null && canvas != null)
        {
            Vector2 localPoint;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvas.transform as RectTransform,
                eventData.position,
                eventData.pressEventCamera,
                out localPoint
            );
            
            rectTransform.localPosition = localPoint;
        }
        
        // Keep flame active while dragging
        if (!isFlameThrowing)
        {
            StartFlame();
        }
    }
    
    private void StartFlame()
    {
        if (flameEffect != null && !isFlameThrowing)
        {
            flameEffect.Play();
            isFlameThrowing = true;
            flameTimer = 0f; // Reset timer
            Debug.Log("[FlameThrowerButton] 🔥 Flame started!");
        }
    }
    
    private void StopFlame()
    {
        if (flameEffect != null && isFlameThrowing)
        {
            flameEffect.Stop();
            isFlameThrowing = false;
            Debug.Log("[FlameThrowerButton] Flame stopped");
        }
    }
}
