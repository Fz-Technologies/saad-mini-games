using System.Collections.Generic;
using UnityEngine;

namespace ColorFill
{
    /// <summary>
    /// Data structure for a level
    /// </summary>
    [System.Serializable]
    public class LevelData
    {
        public int width;
        public int height;
        public List<Vector2Int> obstacles;
        public List<ColorStartPoint> startPoints;
        
        public LevelData(int w, int h)
        {
            width = w;
            height = h;
            obstacles = new List<Vector2Int>();
            startPoints = new List<ColorStartPoint>();
        }
    }
}
