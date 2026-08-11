namespace MiniGame_WordConnect
{
    using UnityEngine;
    using UnityEngine.UI;
    using System.Collections;

    public class FloatingText : MonoBehaviour
    {
        [SerializeField] private Canvas canvas;
        [SerializeField] private GameObject floatingTextPrefab;
        
        private GameObject[] textPool;
        private int poolSize = 10;
        private int currentIndex = 0;

        void Start()
        {
            if (canvas == null)
            {
                canvas = FindAnyObjectByType<Canvas>();
            }

            InitializePool();
        }

        private void InitializePool()
        {
            textPool = new GameObject[poolSize];
            for (int i = 0; i < poolSize; i++)
            {
                GameObject textObj = new GameObject($"FloatingText_{i}");
                textObj.transform.SetParent(canvas.transform);
                
                Text text = textObj.AddComponent<Text>();
                text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                text.fontSize = 40;
                text.alignment = TextAnchor.MiddleCenter;
                text.color = Color.white;
                
                RectTransform rt = textObj.GetComponent<RectTransform>();
                rt.sizeDelta = new Vector2(200, 100);
                
                textObj.SetActive(false);
                textPool[i] = textObj;
            }
        }

        public void ShowFloatingText(string message, Vector3 worldPosition, Color color)
        {
            GameObject textObj = GetPooledText();
            if (textObj == null) return;

            // Convert world position to screen position
            Vector3 screenPos = Camera.main.WorldToScreenPoint(worldPosition);
            
            textObj.transform.position = screenPos;
            textObj.SetActive(true);

            Text text = textObj.GetComponent<Text>();
            text.text = message;
            text.color = color;

            StartCoroutine(AnimateFloatingText(textObj, screenPos));
        }

        private IEnumerator AnimateFloatingText(GameObject textObj, Vector3 startPos)
        {
            float duration = 1.5f;
            float elapsed = 0f;
            Text text = textObj.GetComponent<Text>();
            Vector3 endPos = startPos + Vector3.up * 100f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;

                // Move up
                textObj.transform.position = Vector3.Lerp(startPos, endPos, t);

                // Fade out
                Color color = text.color;
                color.a = Mathf.Lerp(1f, 0f, t);
                text.color = color;

                // Scale
                float scale = Mathf.Lerp(1f, 1.5f, t);
                textObj.transform.localScale = Vector3.one * scale;

                yield return null;
            }

            textObj.SetActive(false);
            textObj.transform.localScale = Vector3.one;
        }

        private GameObject GetPooledText()
        {
            for (int i = 0; i < poolSize; i++)
            {
                currentIndex = (currentIndex + 1) % poolSize;
                if (!textPool[currentIndex].activeInHierarchy)
                {
                    return textPool[currentIndex];
                }
            }
            return textPool[currentIndex];
        }
    }
}
