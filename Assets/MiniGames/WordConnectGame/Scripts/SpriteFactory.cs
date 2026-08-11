namespace MiniGame_WordConnect
{
    using UnityEngine;

    public static class SpriteFactory
    {
        public static Sprite CreateSquareSprite(Color color, int size = 64)
        {
            Texture2D texture = new Texture2D(size, size);
            Color[] pixels = new Color[size * size];

            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = color;
            }

            texture.SetPixels(pixels);
            texture.Apply();

            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            return sprite;
        }

        public static Sprite CreateRoundedSquareSprite(Color color, int size = 64, int cornerRadius = 10)
        {
            Texture2D texture = new Texture2D(size, size);
            Color[] pixels = new Color[size * size];
            Color transparent = new Color(0, 0, 0, 0);

            float center = size / 2f;
            float radiusSquared = cornerRadius * cornerRadius;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int index = y * size + x;
                    
                    // Check if pixel is in corner region
                    bool inCorner = false;
                    float dx = 0, dy = 0;

                    // Top-left corner
                    if (x < cornerRadius && y < cornerRadius)
                    {
                        dx = cornerRadius - x;
                        dy = cornerRadius - y;
                        inCorner = true;
                    }
                    // Top-right corner
                    else if (x >= size - cornerRadius && y < cornerRadius)
                    {
                        dx = x - (size - cornerRadius - 1);
                        dy = cornerRadius - y;
                        inCorner = true;
                    }
                    // Bottom-left corner
                    else if (x < cornerRadius && y >= size - cornerRadius)
                    {
                        dx = cornerRadius - x;
                        dy = y - (size - cornerRadius - 1);
                        inCorner = true;
                    }
                    // Bottom-right corner
                    else if (x >= size - cornerRadius && y >= size - cornerRadius)
                    {
                        dx = x - (size - cornerRadius - 1);
                        dy = y - (size - cornerRadius - 1);
                        inCorner = true;
                    }

                    if (inCorner)
                    {
                        float distSquared = dx * dx + dy * dy;
                        pixels[index] = distSquared <= radiusSquared ? color : transparent;
                    }
                    else
                    {
                        pixels[index] = color;
                    }
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();

            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            return sprite;
        }
    }
}
