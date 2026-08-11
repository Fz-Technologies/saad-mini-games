using UnityEngine;
using UnityEngine.UI;

namespace MiniGames.Saduko
{
    /// <summary>
    /// A simple graphic that uses RectTransform bounds for raycasting
    /// This works when Image bounds are zero due to sprite issues
    /// </summary>
    public class RectTransformRaycaster : Graphic
    {
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            // Don't draw anything - we just need the raycast functionality
            vh.Clear();
        }

        public override bool Raycast(Vector2 sp, Camera eventCamera)
        {
            // Use RectTransform bounds for raycast instead of sprite bounds
            RectTransform rt = GetComponent<RectTransform>();
            if (rt == null) return false;

            Vector2 local;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, sp, eventCamera, out local);

            Rect rect = rt.rect;
            return rect.Contains(local);
        }
    }
}
