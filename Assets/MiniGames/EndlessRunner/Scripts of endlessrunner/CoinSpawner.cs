namespace MiniGame_FlappyDragon
{
    using UnityEngine;

    /// <summary>
    /// Spawns coins in the gaps between pipes
    /// </summary>
    public class CoinSpawner : MonoBehaviour
    {
        [Header("Coin Settings")]
        [SerializeField] private GameObject coinPrefab;
        
        [Header("Manager References")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private ParticleEffectsManager particleManager;
        [SerializeField] private GameJuice gameJuice;

        /// <summary>
        /// Spawns a coin at the specified world position
        /// </summary>
        public void SpawnCoin(Vector3 worldPosition)
        {
            if (coinPrefab == null) return;
            
            // Instantiate coin at world position
            GameObject coinObj = Instantiate(coinPrefab, worldPosition, Quaternion.identity);
            
            // Ensure CoinIdentifier exists
            if (coinObj.GetComponent<CoinIdentifier>() == null)
            {
                coinObj.AddComponent<CoinIdentifier>();
            }
            
            // Setup coin script references
            Coin coin = coinObj.GetComponent<Coin>();
            if (coin != null)
            {
                coin.SetReferences(gameManager, particleManager, gameJuice);
            }
        }
    }
}
