namespace MiniGame_GrapplingHook
{
    using UnityEngine;

    public class GrapplingHook : MonoBehaviour
{
    public float grappleRange = 20f;
    public float pullForce = 15f;
    public float swingDamping = 0.95f;
    public LineRenderer lineRenderer;
    
    [Header("Tutorial Boost")]
    public int tutorialSwings = 3;
    public float tutorialPullForceMultiplier = 2.5f;
    public float tutorialSwingForceMultiplier = 2.0f;
    
    private Rigidbody2D rb;
    private bool isGrappling = false;
    private Vector2 grapplePoint;
    private GameObject currentGrappleTarget;
    private DistanceJoint2D joint;
    private Camera mainCamera;
    private int swingCount = 0;
    
    // Rope retraction
    private bool isRetracting = false;
    private float retractProgress = 0f;
    private float retractSpeed = 5f;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
        
        // Create line renderer for rope visual
        if (lineRenderer == null)
        {
            lineRenderer = gameObject.AddComponent<LineRenderer>();
            lineRenderer.startWidth = 0.1f;
            lineRenderer.endWidth = 0.05f;
            lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
            lineRenderer.startColor = new Color(0.8f, 0.8f, 0.8f, 1f);
            lineRenderer.endColor = new Color(0.6f, 0.6f, 0.6f, 1f);
            lineRenderer.sortingOrder = 10;
            lineRenderer.positionCount = 10; // More points for curved rope
            lineRenderer.numCapVertices = 5;
            lineRenderer.numCornerVertices = 5;
        }
        lineRenderer.enabled = false;
    }
    
    void Update()
    {
        // Left click to grapple
        if (Input.GetMouseButtonDown(0) && !isGrappling && !isRetracting)
        {
            TryGrapple();
        }
        
        // Release grapple
        if (Input.GetMouseButtonUp(0) && isGrappling)
        {
            ReleaseGrapple();
        }
        
        // Check if grapple target was destroyed
        if (isGrappling && currentGrappleTarget == null)
        {
            ReleaseGrapple();
        }
        
        // Update rope visual
        if (isGrappling)
        {
            DrawRope();
        }
        else if (isRetracting)
        {
            DrawRetractingRope();
        }
    }
    
    void FixedUpdate()
    {
        if (isGrappling)
        {
            // Apply pull force towards grapple point
            Vector2 directionToGrapple = (grapplePoint - (Vector2)transform.position).normalized;
            float distanceToGrapple = Vector2.Distance(transform.position, grapplePoint);
            
            // Calculate pull force with tutorial boost
            float currentPullForce = pullForce;
            if (swingCount < tutorialSwings)
            {
                currentPullForce *= tutorialPullForceMultiplier;
            }
            
            // Pull player towards grapple point initially
            if (distanceToGrapple > 0.5f)
            {
                rb.AddForce(directionToGrapple * currentPullForce, ForceMode2D.Force);
            }
            
            // Apply slight damping for realistic swing
            rb.linearVelocity *= swingDamping;
        }
    }
    
    void TryGrapple()
    {
        // Get mouse position in world space
        Vector2 mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        
        // Find closest grapple point using component-based detection
        GrapplePointCollect[] grapplePoints = FindObjectsByType<GrapplePointCollect>(FindObjectsSortMode.None);
        GrapplePointCollect closest = null;
        float closestDistance = grappleRange;
        
        foreach (GrapplePointCollect point in grapplePoints)
        {
            // Check distance from mouse to grapple point
            float distanceFromMouse = Vector2.Distance(mousePos, point.transform.position);
            
            // Also check if player is within range of the grapple point
            float distanceFromPlayer = Vector2.Distance(transform.position, point.transform.position);
            
            if (distanceFromMouse < closestDistance && distanceFromPlayer < grappleRange)
            {
                closest = point;
                closestDistance = distanceFromMouse;
            }
        }
        
        if (closest != null)
        {
            AttachGrapple(closest.gameObject);
        }
    }
    
    void AttachGrapple(GameObject target)
    {
        currentGrappleTarget = target;
        grapplePoint = target.transform.position;
        isGrappling = true;
        isRetracting = false;
        retractProgress = 0f;
        
        // Increment swing count
        swingCount++;
        
        // Create distance joint for swinging
        joint = gameObject.AddComponent<DistanceJoint2D>();
        joint.connectedAnchor = grapplePoint;
        joint.autoConfigureDistance = false;
        joint.distance = Vector2.Distance(transform.position, grapplePoint);
        joint.maxDistanceOnly = true;
        joint.enableCollision = true;
        
        // Calculate perpendicular swing direction
        Vector2 directionToGrapple = (grapplePoint - (Vector2)transform.position).normalized;
        
        // Get perpendicular direction (rotate 90 degrees)
        // If grapple is to the right, swing right; if left, swing left
        Vector2 perpendicularDir = new Vector2(-directionToGrapple.y, directionToGrapple.x);
        
        // Determine swing direction based on grapple position relative to player
        float horizontalDir = grapplePoint.x - transform.position.x;
        if (horizontalDir > 0)
        {
            perpendicularDir = -perpendicularDir; // Reverse if grapple is on right
        }
        
        // Apply strong initial swing force with tutorial boost
        float swingForce = 8f;
        if (swingCount <= tutorialSwings)
        {
            swingForce *= tutorialSwingForceMultiplier;
        }
        rb.linearVelocity += perpendicularDir * swingForce;
        
        // Also add slight upward momentum with tutorial boost
        float upwardForce = 2f;
        if (swingCount <= tutorialSwings)
        {
            upwardForce *= tutorialSwingForceMultiplier;
        }
        rb.linearVelocity += Vector2.up * upwardForce;
        
        lineRenderer.enabled = true;
    }
    
    void ReleaseGrapple()
    {
        if (joint != null)
        {
            // Add release momentum in the direction of current velocity
            Vector2 releaseBoost = rb.linearVelocity.normalized * 3f;
            rb.linearVelocity += releaseBoost;
            
            Destroy(joint);
        }
        
        isGrappling = false;
        isRetracting = true;
        retractProgress = 0f;
        currentGrappleTarget = null;
    }
    
    void DrawRope()
    {
        int segments = lineRenderer.positionCount;
        Vector2 start = transform.position;
        Vector2 end = grapplePoint;
        
        // Create a curved rope effect
        for (int i = 0; i < segments; i++)
        {
            float t = i / (float)(segments - 1);
            Vector2 point = Vector2.Lerp(start, end, t);
            
            // Add sag to the rope (parabolic curve)
            float sag = Mathf.Sin(t * Mathf.PI) * 0.5f;
            point.y -= sag;
            
            lineRenderer.SetPosition(i, point);
        }
    }
    
    void DrawRetractingRope()
    {
        retractProgress += Time.deltaTime * retractSpeed;
        
        if (retractProgress >= 1f)
        {
            lineRenderer.enabled = false;
            isRetracting = false;
            return;
        }
        
        int segments = lineRenderer.positionCount;
        Vector2 start = transform.position;
        Vector2 end = Vector2.Lerp(grapplePoint, start, retractProgress);
        
        // Create retracting rope effect
        for (int i = 0; i < segments; i++)
        {
            float t = i / (float)(segments - 1);
            Vector2 point = Vector2.Lerp(start, end, t);
            
            // Add sag that decreases as rope retracts
            float sag = Mathf.Sin(t * Mathf.PI) * 0.5f * (1f - retractProgress);
            point.y -= sag;
            
            lineRenderer.SetPosition(i, point);
        }
    }
}

}
