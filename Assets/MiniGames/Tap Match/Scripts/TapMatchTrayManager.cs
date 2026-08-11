using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace TapMatch
{
    public class TapMatchTrayManager : MonoBehaviour
    {
        [Header("Settings")]
        public int maxSlots = 7;
        public float slotSpacing = 1.4f;
        
        [Header("References")]
        public Transform trayContainer;
        
        private List<TapMatchTile> tilesInTray = new List<TapMatchTile>();
        private TapMatchGameManager gameManager;
        
        void Start()
        {
            gameManager = TapMatchGameManager.Instance;
        }
        
        public bool AddTileToTray(TapMatchTile tile)
        {
            if (tilesInTray.Count >= maxSlots)
            {
                gameManager.OnTrayFull();
                return false;
            }
            
            tile.StoreOriginalPosition();
            tilesInTray.Add(tile);
            tile.transform.SetParent(trayContainer);
            tile.transform.localScale = Vector3.one;
            
            Vector3 targetPosition = GetTraySlotLocalPosition(tilesInTray.Count - 1);
            
            tile.MoveToTray(targetPosition, () =>
            {
                CheckForMatches();
            });
            
            return true;
        }
        
        Vector3 GetTraySlotLocalPosition(int slotIndex)
        {
            Vector3[] slotPositions = new Vector3[]
            {
                new Vector3(-444.299988f, 11.2f, 0),
                new Vector3(-296f, 11.2f, 0),
                new Vector3(-147.899994f, 11.2f, 0),
                new Vector3(1.1f, 11.2f, 0),
                new Vector3(148.600006f, 11.2f, 0),
                new Vector3(296.899994f, 11.2f, 0),
                new Vector3(445.899994f, 11.2f, 0)
            };
            
            if (slotIndex >= 0 && slotIndex < slotPositions.Length)
            {
                return slotPositions[slotIndex];
            }
            
            return Vector3.zero;
        }
        
        void CheckForMatches()
        {
            var groups = tilesInTray.GroupBy(t => t.fruitName).ToList();
            
            foreach (var group in groups)
            {
                if (group.Count() >= 3)
                {
                    var tilesToRemove = group.Take(3).ToList();
                    RemoveMatchedTiles(tilesToRemove);
                    return;
                }
            }
        }
        
        void RemoveMatchedTiles(List<TapMatchTile> tiles)
        {
            if (TapMatchAudioManager.Instance != null)
            {
                TapMatchAudioManager.Instance.PlayMatchSuccess();
            }
            
            foreach (var tile in tiles)
            {
                tilesInTray.Remove(tile);
                tile.AnimateMatch(() => { });
            }
            
            gameManager.AddScore(tiles.Count);
            StartCoroutine(RearrangeTilesCoroutine());
        }
        
        System.Collections.IEnumerator RearrangeTilesCoroutine()
        {
            yield return new WaitForSeconds(0.3f);
            
            for (int i = 0; i < tilesInTray.Count; i++)
            {
                Vector3 targetPos = GetTraySlotLocalPosition(i);
                RectTransform rectTransform = tilesInTray[i].GetComponent<RectTransform>();
                if (rectTransform != null)
                {
                    rectTransform.anchoredPosition = new Vector2(targetPos.x, targetPos.y);
                }
            }
        }
        
        public int GetTileCount()
        {
            return tilesInTray.Count;
        }
        
        public void ClearTray()
        {
            foreach (var tile in tilesInTray)
            {
                if (tile != null)
                {
                    Destroy(tile.gameObject);
                }
            }
            tilesInTray.Clear();
        }
        
        public TapMatchTile RemoveLastTile()
        {
            if (tilesInTray.Count == 0)
                return null;
            
            int lastIndex = tilesInTray.Count - 1;
            TapMatchTile lastTile = tilesInTray[lastIndex];
            tilesInTray.RemoveAt(lastIndex);
            
            return lastTile;
        }
    }
}
