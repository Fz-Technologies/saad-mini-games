using UnityEngine;
using TMPro;
using System.Collections;

public class FloatingText : MonoBehaviour
{
    [SerializeField] private float floatSpeed = 1f;
    [SerializeField] private float lifetime = 1f;
    [SerializeField] private float fadeSpeed = 1f;
    
    private TextMeshProUGUI textMesh;
    private RectTransform rectTransform;
    private Color originalColor;
    
    private void Awake()
    {
        textMesh = GetComponent<TextMeshProUGUI>();
        rectTransform = GetComponent<RectTransform>();
        
        if (textMesh != null)
        {
            originalColor = textMesh.color;
        }
    }
    
    private void Start()
    {
        StartCoroutine(FloatAndFade());
    }
    
    private IEnumerator FloatAndFade()
    {
        float elapsed = 0f;
        Vector2 startPos = rectTransform.anchoredPosition;
        
        while (elapsed < lifetime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / lifetime;
            
            // Float upward
            rectTransform.anchoredPosition = startPos + Vector2.up * (floatSpeed * elapsed * 100f);
            
            // Fade out
            if (textMesh != null)
            {
                Color color = originalColor;
                color.a = Mathf.Lerp(1f, 0f, t);
                textMesh.color = color;
            }
            
            yield return null;
        }
        
        Destroy(gameObject);
    }
    
    public void SetText(string text)
    {
        if (textMesh != null)
        {
            textMesh.text = text;
        }
    }
    
    public void SetColor(Color color)
    {
        if (textMesh != null)
        {
            originalColor = color;
            textMesh.color = color;
        }
    }
}
