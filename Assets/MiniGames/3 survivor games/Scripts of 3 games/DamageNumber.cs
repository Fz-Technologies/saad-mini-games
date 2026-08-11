using UnityEngine;
using TMPro;
using DG.Tweening;

public class DamageNumber : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI damageText;
    [SerializeField] private float floatDistance = 100f; // In screen space pixels
    [SerializeField] private float duration = 1.0f;
    [SerializeField] private float scaleAmount = 1.2f;
    
    private RectTransform rectTransform;
    private Camera mainCamera;
    
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        mainCamera = Camera.main;
    }
    
    public void Initialize(int damage, Vector3 worldPosition)
    {
        // Convert world position to screen position
        Vector3 screenPos = mainCamera.WorldToScreenPoint(worldPosition);
        
        // Add slight random offset
        screenPos.x += Random.Range(-30f, 30f);
        screenPos.y += Random.Range(0f, 20f);
        
        // Set the position
        rectTransform.position = screenPos;
        
        if (damageText != null)
        {
            damageText.text = damage.ToString();
            
            // Set text properties
            damageText.fontStyle = FontStyles.Bold;
            damageText.color = Color.white;
            
            // Enable outline using material properties
            Material mat = damageText.fontMaterial;
            if (mat != null)
            {
                // Enable outline shader keyword
                mat.EnableKeyword("OUTLINE_ON");
                mat.SetColor("_OutlineColor", Color.black);
                mat.SetFloat("_OutlineWidth", 0.4f);
            }
            
            // Also set outline properties directly
            damageText.outlineWidth = 0.4f;
            damageText.outlineColor = Color.black;
            
            // Force mesh update
            damageText.ForceMeshUpdate();
        }
        
        // Make sure it's active
        gameObject.SetActive(true);
        
        // Animate the damage number
        AnimateDamageNumber();
    }
    
    private void AnimateDamageNumber()
    {
        // Create a sequence for smooth animation
        Sequence sequence = DOTween.Sequence();
        
        // Scale up then down
        sequence.Append(rectTransform.DOScale(scaleAmount, duration * 0.2f).SetEase(Ease.OutBack));
        sequence.Append(rectTransform.DOScale(1f, duration * 0.1f));
        
        // Float upward in screen space
        sequence.Join(rectTransform.DOMoveY(rectTransform.position.y + floatDistance, duration).SetEase(Ease.OutQuad));
        
        // Fade out
        if (damageText != null)
        {
            sequence.Join(damageText.DOFade(0f, duration * 0.5f).SetDelay(duration * 0.5f));
        }
        
        // Destroy after animation
        sequence.OnComplete(() => {
            Destroy(gameObject);
        });
    }
}
