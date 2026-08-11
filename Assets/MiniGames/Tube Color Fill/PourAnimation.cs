using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace TubeColorFill
{

public class PourAnimation : MonoBehaviour
{
    public static PourAnimation Instance;
    
    [Header("Liquid Stream")]
    public GameObject liquidStreamPrefab;
    private GameObject currentLiquidStream;
    
    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }
    
    void Start()
    {
        CreateLiquidStreamPrefab();
    }
    
    void CreateLiquidStreamPrefab()
    {
        // Create liquid stream prefab if it doesn't exist
        if (liquidStreamPrefab == null)
        {
            GameObject canvas = GameObject.Find("Canvas");
            if (canvas != null)
            {
                liquidStreamPrefab = new GameObject("LiquidStreamPrefab");
                liquidStreamPrefab.transform.SetParent(canvas.transform, false);
                
                RectTransform rt = liquidStreamPrefab.AddComponent<RectTransform>();
                rt.sizeDelta = new Vector2(20, 100);
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                
                Image img = liquidStreamPrefab.AddComponent<Image>();
                img.color = Color.white;
                
                liquidStreamPrefab.SetActive(false);
            }
        }
    }
    
    public IEnumerator AnimatePour(TestTubeController from, TestTubeController to, System.Action onComplete)
    {
        Vector3 fromOriginalPos = from.transform.localPosition;
        Vector3 toOriginalPos = to.transform.localPosition;
        Quaternion fromOriginalRot = from.transform.localRotation;
        
        // Determine direction (left or right)
        bool pourToRight = to.transform.localPosition.x > from.transform.localPosition.x;
        float direction = pourToRight ? 1f : -1f;
        
        Debug.Log("Pouring from " + from.name + " to " + to.name + " | Direction: " + (pourToRight ? "RIGHT" : "LEFT"));
        
        float totalDuration = 1.0f;
        float elapsed = 0f;
        
        // Calculate where the source tube needs to be positioned
        // Position BESIDE target, RAISED UP for better pouring angle
        float horizontalOffset = direction * 180f; // Distance to side of target
        float verticalOffset = 290f; // Raised up significantly above target
        
        // Add offset based on tilt direction
        // When tilting right (positive angle), push right
        // When tilting left (negative angle), push left
        float fineAdjustX = (pourToRight ? -50f : 50f); // Opposite of pour direction
        
        Vector3 targetPosition = new Vector3(
            to.transform.localPosition.x - horizontalOffset + fineAdjustX, 
            to.transform.localPosition.y + verticalOffset, // Much higher above
            from.transform.localPosition.z
        );
        
        Debug.Log("Target tube at: " + to.transform.localPosition + " | Moving pouring tube to: " + targetPosition);
        
        // Phase 1: Move source tube beside target tube at same height (0.3s)
        float phase1Duration = totalDuration * 0.3f;
        
        while (elapsed < phase1Duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / phase1Duration;
            t = Mathf.SmoothStep(0f, 1f, t);
            
            from.transform.localPosition = Vector3.Lerp(fromOriginalPos, targetPosition, t);
            
            yield return null;
        }
        
        from.transform.localPosition = targetPosition;
        
        // Phase 2: Tilt tube TOWARD target (0.2s)
        elapsed = 0f;
        float phase2Duration = totalDuration * 0.2f;
        
        // Tilt toward the target - INVERTED LOGIC
        // If target is to the RIGHT, tilt LEFT (negative angle) to pour into it
        // If target is to the LEFT, tilt RIGHT (positive angle) to pour into it
        float tiltAngle = pourToRight ? -85f : 85f; // Opposite direction
        
        Debug.Log("Tilting angle: " + tiltAngle + " degrees | pourToRight: " + pourToRight);
        
        while (elapsed < phase2Duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / phase2Duration;
            t = Mathf.SmoothStep(0f, 1f, t);
            
            float angle = Mathf.Lerp(0, tiltAngle, t);
            from.transform.localRotation = Quaternion.Euler(0, 0, angle);
            
            yield return null;
        }
        
        // Phase 3: Pour liquid with stream (0.4s)
        elapsed = 0f;
        float phase3Duration = totalDuration * 0.4f;
        
        // Create liquid stream
        GameObject liquidStream = CreateLiquidStream(from, to, direction);
        Image streamImage = liquidStream.GetComponent<Image>();
        
        // Get the top color being poured
        ColorType pourColor = from.GetTopColor();
        streamImage.color = GetColorFromType(pourColor);
        
        while (elapsed < phase3Duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / phase3Duration;
            
            // Animate liquid stream length
            UpdateLiquidStream(liquidStream, from, to, direction, t, tiltAngle);
            
            yield return null;
        }
        
        // Destroy liquid stream
        if (liquidStream != null)
            Destroy(liquidStream);
        
        // Phase 4: Un-tilt and return to original position (0.3s)
        elapsed = 0f;
        float phase4Duration = totalDuration * 0.3f;
        
        while (elapsed < phase4Duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / phase4Duration;
            t = Mathf.SmoothStep(0f, 1f, t);
            
            from.transform.localRotation = Quaternion.Lerp(Quaternion.Euler(0, 0, tiltAngle), fromOriginalRot, t);
            from.transform.localPosition = Vector3.Lerp(targetPosition, fromOriginalPos, t);
            
            yield return null;
        }
        
        // Reset to original state
        from.transform.localRotation = fromOriginalRot;
        from.transform.localPosition = fromOriginalPos;
        
        if (onComplete != null)
            onComplete();
    }
    
    GameObject CreateLiquidStream(TestTubeController from, TestTubeController to, float direction)
    {
        if (liquidStreamPrefab == null)
        {
            CreateLiquidStreamPrefab();
        }
        
        GameObject stream = Instantiate(liquidStreamPrefab, from.transform.parent);
        stream.SetActive(true);
        stream.name = "LiquidStream";
        
        RectTransform rt = stream.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 1f);
        
        return stream;
    }
    
    void UpdateLiquidStream(GameObject stream, TestTubeController from, TestTubeController to, float direction, float progress, float tiltAngle)
    {
        if (stream == null) return;
        
        RectTransform streamRT = stream.GetComponent<RectTransform>();
        
        // Get positions
        Vector3 fromPos = from.transform.localPosition;
        Vector3 toPos = to.transform.localPosition;
        
        // Calculate where liquid pours out from the tilted tube opening
        float tiltRadians = tiltAngle * Mathf.Deg2Rad;
        
        // Tube length (from center to opening) - we want the MOUTH (top opening)
        float tubeLength = 235f;
        
        // When tube tilts, we need to find the mouth position
        // The mouth moves in the OPPOSITE direction of the tilt
        // If tilting left (negative), mouth goes right and up
        // If tilting right (positive), mouth goes left and up
        float xOffset = -Mathf.Sin(tiltRadians) * tubeLength; // NEGATIVE to get mouth side
        float yOffset = Mathf.Cos(tiltRadians) * tubeLength; // POSITIVE for upward
        
        // Stream starts from the tilted tube's opening (mouth)
        Vector3 streamStart = new Vector3(
            fromPos.x + xOffset, 
            fromPos.y + yOffset, 
            fromPos.z
        );
        
        // Calculate the target liquid level (where stream should end)
        // Each layer is approximately 117 pixels high (235 total / 2 visible sections)
        float layerHeight = 58.75f; // Height per layer (235 / 4 layers)
        int targetLiquidCount = to.colors.Count; // Number of layers already in target
        float targetLiquidTop = toPos.y - 117.5f + (targetLiquidCount * layerHeight); // Bottom of tube + filled height
        
        // Stream ends at the top of the target tube's liquid (or bottom if empty)
        Vector3 streamEnd = new Vector3(toPos.x, targetLiquidTop, toPos.z);
        
        // If target is empty, stream goes to bottom of tube
        if (targetLiquidCount == 0)
        {
            streamEnd = new Vector3(toPos.x, toPos.y - 117.5f, toPos.z);
        }
        
        // Calculate vertical distance for stream length
        float verticalDistance = streamStart.y - streamEnd.y; // Start minus end (going down)
        float fullStreamLength = Mathf.Abs(verticalDistance);
        
        // Animate stream growth - grows to full length then disappears instantly
        float currentLength;
        if (progress < 0.7f)
        {
            // Growing phase - stream extends down
            currentLength = fullStreamLength * (progress / 0.7f);
        }
        else
        {
            // Instant disappear after reaching full length
            currentLength = 0f;
        }
        
        // Position stream at the pour point
        streamRT.sizeDelta = new Vector2(18, currentLength);
        streamRT.localPosition = streamStart;
        streamRT.pivot = new Vector2(0.5f, 1f); // Pivot at top
        
        // Keep stream perfectly vertical (0 rotation)
        streamRT.localRotation = Quaternion.Euler(0, 0, 0);
        
        Debug.Log("Stream from: " + streamStart.y + " to: " + streamEnd.y + " | Length: " + currentLength + " | Progress: " + progress);
    }
    
    Color GetColorFromType(ColorType colorType)
    {
        switch (colorType)
        {
            case ColorType.Blue: return new Color(0.2f, 0.5f, 1f);
            case ColorType.Green: return new Color(0.2f, 1f, 0.3f);
            case ColorType.Orange: return new Color(1f, 0.6f, 0.2f);
            case ColorType.Pink: return new Color(1f, 0.2f, 0.6f);
            case ColorType.Yellow: return new Color(1f, 1f, 0.2f);
            default: return Color.white;
        }
    }
}
}
