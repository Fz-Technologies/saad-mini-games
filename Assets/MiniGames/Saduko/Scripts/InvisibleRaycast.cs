using UnityEngine;
using UnityEngine.UI;

namespace MiniGames.Saduko
{
    /// <summary>
    /// Invisible component that can receive raycasts without rendering anything
    /// Used to make cells clickable without showing a background
    /// </summary>
    public class InvisibleRaycast : Graphic
    {
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            
            // Create a rectangle that fills the RectTransform
            // This provides geometry for raycasting even though color is (0,0,0,0)
            var rect = GetPixelAdjustedRect();
            
            var r = rect.width;
            var b = rect.height;
            
            vh.AddVert(new Vector3(0, 0), color, new Vector2(0f, 0f));
            vh.AddVert(new Vector3(0, b), color, new Vector2(0f, 1f));
            vh.AddVert(new Vector3(r, b), color, new Vector2(1f, 1f));
            vh.AddVert(new Vector3(r, 0), color, new Vector2(1f, 0f));
            
            vh.AddTriangle(0, 1, 2);
            vh.AddTriangle(2, 3, 0);
        }
    }
}
