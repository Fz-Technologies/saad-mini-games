using UnityEngine;

public class InfiniteBackgroundQuad : MonoBehaviour
{
    [Header("Scrolling Settings")]
    [Tooltip("Speed of texture scrolling (higher = faster)")]
    [SerializeField] private float scrollSpeedX = 0.5f;
    [SerializeField] private float scrollSpeedY = 0.3f;
    
    [Header("Texture Tiling")]
    [Tooltip("How many times the texture repeats")]
    [SerializeField] private Vector2 textureTiling = new Vector2(4f, 4f);
    
    private Material material;
    private Vector2 offset;
    
    private void Start()
    {
        // Get material
        MeshRenderer renderer = GetComponent<MeshRenderer>();
        if (renderer != null)
        {
            material = renderer.material;
            
            // Set texture tiling for seamless repeat
            material.mainTextureScale = textureTiling;
            
            Debug.Log("[Ship Survivor] InfiniteBackgroundQuad initialized - Background stays in place, texture scrolls");
        }
        else
        {
            Debug.LogError("[Ship Survivor] No MeshRenderer found on InfiniteBackgroundQuad!");
        }
    }
    
    private void Update()
    {
        if (material == null) return;
        
        // Continuously scroll the texture offset (background stays in place)
        offset.x += scrollSpeedX * Time.deltaTime;
        offset.y += scrollSpeedY * Time.deltaTime;
        
        // Apply offset (wraps automatically due to texture repeat mode)
        material.mainTextureOffset = offset;
    }
}
