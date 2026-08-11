using UnityEngine;

namespace FruitMerge
{
    /// <summary>
    /// Defines data for each fruit type
    /// </summary>
    [CreateAssetMenu(fileName = "FruitData", menuName = "Fruit Merge/Fruit Data")]
    public class FruitData : ScriptableObject
    {
        public string fruitName;
        public Sprite fruitSprite;
        public int fruitLevel; // 0 = smallest (berry), 10 = largest (watermelon)
        public float radius = 0.5f; // World space radius for physics (not used anymore - set manually on prefab)
        public int scoreValue = 10;
        public FruitData nextFruit; // What fruit this becomes when merged (null for watermelon)
        public GameObject fruitPrefab; // Specific prefab variant for this fruit type
        public Color particleColor = Color.white; // Color for particle effects when this fruit merges
    }
}
