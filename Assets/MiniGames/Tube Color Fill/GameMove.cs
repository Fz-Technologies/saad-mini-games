using System.Collections.Generic;

namespace TubeColorFill
{
    [System.Serializable]
    public class GameMove
    {
        public int fromTubeIndex;
        public int toTubeIndex;
        public List<ColorType> movedColors;
        
        public GameMove(int from, int to, List<ColorType> colors)
        {
            fromTubeIndex = from;
            toTubeIndex = to;
            movedColors = new List<ColorType>(colors);
        }
    }
}
