namespace MiniGame_WordConnect
{
    using UnityEngine;
    using System.Collections.Generic;

    public class SelectionTrail : MonoBehaviour
    {
        [SerializeField] private LineRenderer lineRenderer;
        [SerializeField] private float lineWidth = 0.15f;
        [SerializeField] private Color lineColor = new Color(1f, 0.84f, 0f, 0.8f);

        private List<Vector3> trailPositions = new List<Vector3>();
        private Material lineMaterial; // Cache material

        void Start()
        {
            if (lineRenderer == null)
            {
                lineRenderer = gameObject.AddComponent<LineRenderer>();
            }

            SetupLineRenderer();
        }

        private void SetupLineRenderer()
        {
            // Create material once and cache it
            if (lineMaterial == null)
            {
                lineMaterial = new Material(Shader.Find("Sprites/Default"));
            }
            
            lineRenderer.startWidth = lineWidth;
            lineRenderer.endWidth = lineWidth;
            lineRenderer.material = lineMaterial;
            lineRenderer.startColor = lineColor;
            lineRenderer.endColor = lineColor;
            lineRenderer.sortingOrder = 5;
            lineRenderer.positionCount = 0;
            lineRenderer.useWorldSpace = true;
            
            // Performance optimizations
            lineRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lineRenderer.receiveShadows = false;
            lineRenderer.allowOcclusionWhenDynamic = false;
        }

        public void UpdateTrail(List<TileView> selectedTiles)
        {
            if (selectedTiles == null || selectedTiles.Count == 0)
            {
                ClearTrail();
                return;
            }

            // Reuse list instead of clearing
            int count = selectedTiles.Count;
            if (trailPositions.Capacity < count)
            {
                trailPositions.Capacity = count;
            }
            
            trailPositions.Clear();
            for (int i = 0; i < count; i++)
            {
                Vector3 pos = selectedTiles[i].transform.position;
                pos.z = -1f; // Render in front of tiles
                trailPositions.Add(pos);
            }

            lineRenderer.positionCount = count;
            lineRenderer.SetPositions(trailPositions.ToArray());
        }

        public void ClearTrail()
        {
            trailPositions.Clear();
            lineRenderer.positionCount = 0;
        }
        
        void OnDestroy()
        {
            // Clean up material
            if (lineMaterial != null)
            {
                Destroy(lineMaterial);
            }
        }
    }
}
