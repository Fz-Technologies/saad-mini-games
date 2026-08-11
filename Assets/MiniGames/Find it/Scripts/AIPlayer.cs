using UnityEngine;
using System.Collections;

namespace FindItGame
{
    public class AIPlayer : MonoBehaviour
    {
        public enum Difficulty { Easy, Normal, Hard }
        
        [Header("AI Settings")]
        public Difficulty difficulty = Difficulty.Normal;
        public bool isActive = false;
        
        [Header("AI Timing (Customizable per Difficulty)")]
        [Tooltip("Easy difficulty - min think time")]
        public float easyMinThinkTime = 6f;
        [Tooltip("Easy difficulty - max think time")]
        public float easyMaxThinkTime = 8f;
        [Tooltip("Easy difficulty - error chance (0-1)")]
        [Range(0f, 1f)]
        public float easyErrorChance = 0.3f;
        
        [Tooltip("Normal difficulty - min think time")]
        public float normalMinThinkTime = 3f;
        [Tooltip("Normal difficulty - max think time")]
        public float normalMaxThinkTime = 5f;
        [Tooltip("Normal difficulty - error chance (0-1)")]
        [Range(0f, 1f)]
        public float normalErrorChance = 0.15f;
        
        [Tooltip("Hard difficulty - min think time")]
        public float hardMinThinkTime = 2f;
        [Tooltip("Hard difficulty - max think time")]
        public float hardMaxThinkTime = 2.5f;
        [Tooltip("Hard difficulty - error chance (0-1)")]
        [Range(0f, 1f)]
        public float hardErrorChance = 0.05f;
        
        [Header("References")]
        public Transform targetPlate;
        public Sprite pointingHandSprite;
        
        private GameManager gameManager;
        private float thinkTime;
        private float errorChance;
        
        void Start()
        {
            gameManager = FindObjectOfType<GameManager>();
            
            // Load difficulty from PlayerPrefs (set by DifficultyPanelManager)
            int savedDifficulty = PlayerPrefs.GetInt("SelectedDifficulty", 1);
            switch (savedDifficulty)
            {
                case 0:
                    SetDifficulty(Difficulty.Easy);
                    break;
                case 1:
                    SetDifficulty(Difficulty.Normal);
                    break;
                case 2:
                    SetDifficulty(Difficulty.Hard);
                    break;
                default:
                    SetDifficulty(Difficulty.Normal);
                    break;
            }
        }
        
        public void SetDifficulty(Difficulty diff)
        {
            difficulty = diff;
            
            switch (difficulty)
            {
                case Difficulty.Easy:
                    thinkTime = Random.Range(easyMinThinkTime, easyMaxThinkTime);
                    errorChance = easyErrorChance;
                    break;
                case Difficulty.Normal:
                    thinkTime = Random.Range(normalMinThinkTime, normalMaxThinkTime);
                    errorChance = normalErrorChance;
                    break;
                case Difficulty.Hard:
                    thinkTime = Random.Range(hardMinThinkTime, hardMaxThinkTime);
                    errorChance = hardErrorChance;
                    break;
            }
        }
        
        public void StartThinking()
        {
            if (isActive)
            {
                StartCoroutine(ThinkAndClick());
            }
        }
        
        IEnumerator ThinkAndClick()
        {
            yield return new WaitForSeconds(thinkTime);
            
            if (targetPlate == null || targetPlate.childCount == 0) yield break;
            
            GameObject targetObject = null;
            
            // Decide if AI makes a mistake
            bool makeError = Random.value < errorChance;
            
            if (makeError)
            {
                // Click random wrong object
                int randomIndex = Random.Range(0, targetPlate.childCount);
                Transform child = targetPlate.GetChild(randomIndex);
                ObjectIdentifier id = child.GetComponent<ObjectIdentifier>();
                
                // Make sure it's NOT the matching object
                if (id != null && !id.isMatchingObject)
                {
                    targetObject = child.gameObject;
                }
            }
            
            // If no error or couldn't find wrong object, find the correct one
            if (targetObject == null)
            {
                foreach (Transform child in targetPlate)
                {
                    ObjectIdentifier id = child.GetComponent<ObjectIdentifier>();
                    if (id != null && id.isMatchingObject)
                    {
                        targetObject = child.gameObject;
                        break;
                    }
                }
            }
            
            if (targetObject != null)
            {
                // Show pointing hand
                StartCoroutine(ShowPointingHand(targetObject));
                
                // Click the object
                ObjectIdentifier identifier = targetObject.GetComponent<ObjectIdentifier>();
                if (identifier != null)
                {
                    gameManager.OnObjectTouched(false, identifier.spriteIndex, targetObject);
                }
            }
        }
        
        IEnumerator ShowPointingHand(GameObject target)
        {
            GameObject hand = new GameObject("PointingHand");
            hand.transform.position = target.transform.position;
            hand.transform.localScale = target.transform.localScale * 1.5f;
            
            GameManager gm = gameManager;
            SpriteRenderer sr = hand.AddComponent<SpriteRenderer>();
            sr.sprite = pointingHandSprite;
            sr.sortingOrder = (gm != null) ? gm.effectSortingOrder : 10;
            
            yield return new WaitForSeconds(0.5f);
            Destroy(hand);
        }
    }
}
