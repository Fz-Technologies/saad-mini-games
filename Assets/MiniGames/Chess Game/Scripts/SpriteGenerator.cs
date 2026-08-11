namespace MiniGame_Chess
{
    using UnityEngine;
    using System.Collections.Generic;

    /// <summary>
    /// Generates chess piece sprites programmatically using Texture2D
    /// </summary>
    public static class SpriteGenerator
    {
        private static Dictionary<string, Sprite> spriteCache = new Dictionary<string, Sprite>();
        private const int TEXTURE_SIZE = 64;

        /// <summary>
        /// Generate a sprite for a chess piece
        /// </summary>
        public static Sprite GenerateSprite(PieceType type, PieceColor color)
        {
            string key = $"{color}_{type}";
            if (spriteCache.ContainsKey(key))
            {
                return spriteCache[key];
            }

            Texture2D texture = new Texture2D(TEXTURE_SIZE, TEXTURE_SIZE);
            texture.filterMode = FilterMode.Point;

            // Clear texture to transparent
            Color[] pixels = new Color[TEXTURE_SIZE * TEXTURE_SIZE];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = Color.clear;
            }
            texture.SetPixels(pixels);

            // Determine colors
            Color fillColor = color == PieceColor.White ? Color.white : new Color(0.2f, 0.2f, 0.2f);
            Color outlineColor = color == PieceColor.White ? Color.black : new Color(0.78f, 0.78f, 0.78f);

            // Draw the piece shape
            DrawPieceShape(texture, type, fillColor, outlineColor);

            texture.Apply();

            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, TEXTURE_SIZE, TEXTURE_SIZE), new Vector2(0.5f, 0.5f), TEXTURE_SIZE);
            spriteCache[key] = sprite;

            return sprite;
        }

        private static void DrawPieceShape(Texture2D texture, PieceType type, Color fillColor, Color outlineColor)
        {
            switch (type)
            {
                case PieceType.King:
                    DrawKing(texture, fillColor, outlineColor);
                    break;
                case PieceType.Queen:
                    DrawQueen(texture, fillColor, outlineColor);
                    break;
                case PieceType.Rook:
                    DrawRook(texture, fillColor, outlineColor);
                    break;
                case PieceType.Bishop:
                    DrawBishop(texture, fillColor, outlineColor);
                    break;
                case PieceType.Knight:
                    DrawKnight(texture, fillColor, outlineColor);
                    break;
                case PieceType.Pawn:
                    DrawPawn(texture, fillColor, outlineColor);
                    break;
            }
        }

        private static void DrawKing(Texture2D texture, Color fillColor, Color outlineColor)
        {
            FillRect(texture, 20, 10, 24, 6, fillColor);
            DrawRectOutline(texture, 20, 10, 24, 6, outlineColor, 2);
            FillRect(texture, 24, 16, 16, 20, fillColor);
            DrawRectOutline(texture, 24, 16, 16, 20, outlineColor, 2);
            FillRect(texture, 26, 36, 12, 6, fillColor);
            DrawRectOutline(texture, 26, 36, 12, 6, outlineColor, 2);
            FillRect(texture, 24, 42, 16, 10, fillColor);
            DrawRectOutline(texture, 24, 42, 16, 10, outlineColor, 2);
            FillRect(texture, 30, 52, 4, 8, fillColor);
            FillRect(texture, 27, 55, 10, 3, fillColor);
            DrawRectOutline(texture, 30, 52, 4, 8, outlineColor, 1);
            DrawRectOutline(texture, 27, 55, 10, 3, outlineColor, 1);
        }

        private static void DrawQueen(Texture2D texture, Color fillColor, Color outlineColor)
        {
            FillRect(texture, 20, 10, 24, 6, fillColor);
            DrawRectOutline(texture, 20, 10, 24, 6, outlineColor, 2);
            FillRect(texture, 24, 16, 16, 22, fillColor);
            DrawRectOutline(texture, 24, 16, 16, 22, outlineColor, 2);
            FillRect(texture, 26, 38, 12, 6, fillColor);
            DrawRectOutline(texture, 26, 38, 12, 6, outlineColor, 2);
            FillRect(texture, 24, 44, 16, 6, fillColor);
            DrawRectOutline(texture, 24, 44, 16, 6, outlineColor, 2);
            FillRect(texture, 24, 50, 3, 8, fillColor);
            FillRect(texture, 29, 50, 3, 10, fillColor);
            FillRect(texture, 34, 50, 3, 8, fillColor);
            DrawRectOutline(texture, 24, 50, 3, 8, outlineColor, 1);
            DrawRectOutline(texture, 29, 50, 3, 10, outlineColor, 1);
            DrawRectOutline(texture, 34, 50, 3, 8, outlineColor, 1);
        }

        private static void DrawRook(Texture2D texture, Color fillColor, Color outlineColor)
        {
            FillRect(texture, 20, 10, 24, 6, fillColor);
            DrawRectOutline(texture, 20, 10, 24, 6, outlineColor, 2);
            FillRect(texture, 24, 16, 16, 28, fillColor);
            DrawRectOutline(texture, 24, 16, 16, 28, outlineColor, 2);
            FillRect(texture, 22, 44, 20, 8, fillColor);
            DrawRectOutline(texture, 22, 44, 20, 8, outlineColor, 2);
            FillRect(texture, 26, 48, 4, 4, Color.clear);
            FillRect(texture, 34, 48, 4, 4, Color.clear);
            DrawRectOutline(texture, 26, 48, 4, 4, outlineColor, 1);
            DrawRectOutline(texture, 34, 48, 4, 4, outlineColor, 1);
        }

        private static void DrawBishop(Texture2D texture, Color fillColor, Color outlineColor)
        {
            FillRect(texture, 20, 10, 24, 6, fillColor);
            DrawRectOutline(texture, 20, 10, 24, 6, outlineColor, 2);
            FillRect(texture, 24, 16, 16, 8, fillColor);
            FillRect(texture, 26, 24, 12, 10, fillColor);
            FillRect(texture, 28, 34, 8, 10, fillColor);
            DrawRectOutline(texture, 24, 16, 16, 8, outlineColor, 2);
            DrawRectOutline(texture, 26, 24, 12, 10, outlineColor, 2);
            DrawRectOutline(texture, 28, 34, 8, 10, outlineColor, 2);
            FillCircle(texture, 32, 48, 6, fillColor);
            DrawCircleOutline(texture, 32, 48, 6, outlineColor, 2);
            FillCircle(texture, 32, 56, 2, outlineColor);
        }

        private static void DrawKnight(Texture2D texture, Color fillColor, Color outlineColor)
        {
            FillRect(texture, 20, 10, 24, 6, fillColor);
            DrawRectOutline(texture, 20, 10, 24, 6, outlineColor, 2);
            FillRect(texture, 24, 16, 12, 20, fillColor);
            DrawRectOutline(texture, 24, 16, 12, 20, outlineColor, 2);
            FillRect(texture, 28, 36, 12, 12, fillColor);
            DrawRectOutline(texture, 28, 36, 12, 12, outlineColor, 2);
            FillRect(texture, 36, 40, 6, 6, fillColor);
            DrawRectOutline(texture, 36, 40, 6, 6, outlineColor, 2);
            FillRect(texture, 30, 48, 4, 6, fillColor);
            DrawRectOutline(texture, 30, 48, 4, 6, outlineColor, 1);
            FillCircle(texture, 34, 44, 1, outlineColor);
        }

        private static void DrawPawn(Texture2D texture, Color fillColor, Color outlineColor)
        {
            FillRect(texture, 22, 10, 20, 6, fillColor);
            DrawRectOutline(texture, 22, 10, 20, 6, outlineColor, 2);
            FillRect(texture, 26, 16, 12, 16, fillColor);
            DrawRectOutline(texture, 26, 16, 12, 16, outlineColor, 2);
            FillRect(texture, 28, 32, 8, 6, fillColor);
            DrawRectOutline(texture, 28, 32, 8, 6, outlineColor, 2);
            FillCircle(texture, 32, 44, 6, fillColor);
            DrawCircleOutline(texture, 32, 44, 6, outlineColor, 2);
        }

        private static void FillRect(Texture2D texture, int x, int y, int width, int height, Color color)
        {
            for (int i = x; i < x + width && i < TEXTURE_SIZE; i++)
            {
                for (int j = y; j < y + height && j < TEXTURE_SIZE; j++)
                {
                    if (i >= 0 && j >= 0)
                        texture.SetPixel(i, j, color);
                }
            }
        }

        private static void DrawRectOutline(Texture2D texture, int x, int y, int width, int height, Color color, int thickness)
        {
            for (int t = 0; t < thickness; t++)
            {
                for (int i = x - t; i < x + width + t; i++)
                {
                    if (i >= 0 && i < TEXTURE_SIZE)
                    {
                        if (y - t >= 0) texture.SetPixel(i, y - t, color);
                        if (y + height + t < TEXTURE_SIZE) texture.SetPixel(i, y + height + t, color);
                    }
                }
                for (int j = y - t; j < y + height + t; j++)
                {
                    if (j >= 0 && j < TEXTURE_SIZE)
                    {
                        if (x - t >= 0) texture.SetPixel(x - t, j, color);
                        if (x + width + t < TEXTURE_SIZE) texture.SetPixel(x + width + t, j, color);
                    }
                }
            }
        }

        private static void FillCircle(Texture2D texture, int centerX, int centerY, int radius, Color color)
        {
            for (int x = centerX - radius; x <= centerX + radius; x++)
            {
                for (int y = centerY - radius; y <= centerY + radius; y++)
                {
                    if (x >= 0 && x < TEXTURE_SIZE && y >= 0 && y < TEXTURE_SIZE)
                    {
                        int dx = x - centerX;
                        int dy = y - centerY;
                        if (dx * dx + dy * dy <= radius * radius)
                        {
                            texture.SetPixel(x, y, color);
                        }
                    }
                }
            }
        }

        private static void DrawCircleOutline(Texture2D texture, int centerX, int centerY, int radius, Color color, int thickness)
        {
            for (int t = 0; t < thickness; t++)
            {
                int r = radius + t;
                for (int x = centerX - r; x <= centerX + r; x++)
                {
                    for (int y = centerY - r; y <= centerY + r; y++)
                    {
                        if (x >= 0 && x < TEXTURE_SIZE && y >= 0 && y < TEXTURE_SIZE)
                        {
                            int dx = x - centerX;
                            int dy = y - centerY;
                            int distSq = dx * dx + dy * dy;
                            if (distSq >= (r - 1) * (r - 1) && distSq <= r * r)
                            {
                                texture.SetPixel(x, y, color);
                            }
                        }
                    }
                }
            }
        }
    }
}
