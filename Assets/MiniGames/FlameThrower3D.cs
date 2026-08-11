using UnityEngine;

/// <summary>
/// 3D button that shoots flames when clicked/touched and can be dragged around
/// </summary>
public class FlameThrower3D : MonoBehaviour
{
    [Header("References")]
    public ParticleSystem flameEffect;
    
    [Header("Flame Settings")]
    public float flameDuration = 0.5f;
    
    [Header("Colors")]
    public Color normalColor = Color.gray;
    public Color pressedColor = new Color(1f, 0.5f, 0f); // Orange
    
    private Renderer buttonRenderer;
    private Camera mainCamera;
    private bool isDragging = false;
    private bool isFlameThrowing = false;
    private float flameTimer = 0f;
    private Vector3 dragOffset;
    private float dragDistance = 10f; // Distance from camera when dragging
    
    private void Awake()
    {
        buttonRenderer = GetComponent<Renderer>();
        mainCamera = Camera.main;
        
        // Find flame effect if not assigned
        if (flameEffect == null)
        {
            flameEffect = GetComponentInChildren<ParticleSystem>();
        }
        
        // Setup button color
        if (buttonRenderer != null)
        {
            buttonRenderer.material.color = normalColor;
        }
        
        // Setup flame effect
        if (flameEffect != null)
        {
            flameEffect.Stop();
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
        
        // Handle input
        if (Input.GetMouseButtonDown(0))
        {
            OnMouseDown();
        }
        else if (Input.GetMouseButton(0) && isDragging)
        {
            OnMouseDrag();
        }
        else if (Input.GetMouseButtonUp(0) && isDragging)
        {
            OnMouseUp();
        }
    }
    
    private void OnMouseDown()
    {
        // Check if we clicked on this object
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        
        if (Physics.Raycast(ray, out hit) && hit.collider.gameObject == gameObject)
        {
            Debug.Log("[FlameThrower3D] Button pressed!");
            isDragging = true;
            
            // Calculate drag offset
            dragDistance = Vector3.Distance(transform.position, mainCamera.transform.position);
            Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, dragDistance));
            dragOffset = transform.position - mouseWorldPos;
            
            // Start flame
            StartFlame();
            
            // Change color
            if (buttonRenderer != null)
            {
                buttonRenderer.material.color = pressedColor;
            }
        }
    }
    
    private void OnMouseDrag()
    {
        if (!isDragging) return;
        
        // Move button with mouse/touch
        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, dragDistance));
        transform.position = mouseWorldPos + dragOffset;
        
        // Keep flame active
        if (!isFlameThrowing)
        {
            StartFlame();
        }
    }
    
    private void OnMouseUp()
    {
        if (!isDragging) return;
        
        Debug.Log("[FlameThrower3D] Button released!");
        isDragging = false;
        
        // Schedule flame stop
        flameTimer = flameDuration;
        
        // Reset color
        if (buttonRenderer != null)
        {
            buttonRenderer.material.color = normalColor;
        }
    }
    
    private void StartFlame()
    {
        if (flameEffect != null && !isFlameThrowing)
        {
            flameEffect.Play();
            isFlameThrowing = true;
            flameTimer = 0f;
            Debug.Log("[FlameThrower3D] 🔥 Flame started!");
        }
    }
    
    private void StopFlame()
    {
        if (flameEffect != null && isFlameThrowing)
        {
            flameEffect.Stop();
            isFlameThrowing = false;
            Debug.Log("[FlameThrower3D] Flame stopped");
        }
    }
}
