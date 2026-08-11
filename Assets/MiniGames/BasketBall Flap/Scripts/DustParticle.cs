using UnityEngine;

namespace BasketBallFlap
{
    public class DustParticle : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private float lifetime;
    private float maxLifetime;
    private Vector3 velocity;
    private Color startColor;
    
    public void Initialize(Vector3 vel, float life, float size)
    {
        spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        
        // Create a simple white circle sprite
        Texture2D texture = new Texture2D(32, 32);
        Color[] pixels = new Color[32 * 32];
        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                float dx = x - 16f;
                float dy = y - 16f;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = dist < 14f ? 1f : 0f;
                if (dist >= 14f && dist < 16f)
                {
                    alpha = 1f - (dist - 14f) / 2f;
                }
                pixels[y * 32 + x] = new Color(1f, 1f, 1f, alpha);
            }
        }
        texture.SetPixels(pixels);
        texture.Apply();
        
        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 100f);
        spriteRenderer.sprite = sprite;
        spriteRenderer.sortingOrder = 5;
        
        velocity = vel;
        maxLifetime = life;
        lifetime = 0f;
        startColor = new Color(1f, 1f, 1f, 1f);
        
        transform.localScale = Vector3.one * size;
        spriteRenderer.color = Color.white;
    }
    
    private void Update()
    {
        lifetime += Time.deltaTime;
        
        if (lifetime >= maxLifetime)
        {
            Destroy(gameObject);
            return;
        }
        
        transform.position += velocity * Time.deltaTime;
        
        float alpha = 1f - (lifetime / maxLifetime);
        spriteRenderer.color = new Color(1f, 1f, 1f, alpha);
    }
    }
}
