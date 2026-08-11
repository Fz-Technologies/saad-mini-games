namespace MiniGame_GrapplingHook
{
    using UnityEngine;

    public class DeathZoneFollow : MonoBehaviour
{
    public float yOffset = -5f;
    
    void Start()
    {
        // Set sprite to tile mode for infinite looping
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.drawMode = SpriteDrawMode.Tiled;
            // Use a very large size for tiling while keeping scale at 1,1,1
            sr.size = new Vector2(1000f, sr.sprite.bounds.size.y);
        }
        
        // Set position once and ensure scale stays 1,1,1
        transform.position = new Vector3(0, yOffset, 0);
        transform.localScale = Vector3.one;
    }
}

}
