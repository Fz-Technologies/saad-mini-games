using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScatterShotButton : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AutoAttack playerAutoAttack;
    [SerializeField] private Button button;
    [SerializeField] private Image buttonImage;
    [SerializeField] private TextMeshProUGUI buttonText;
    
    [Header("Colors")]
    [SerializeField] private Color readyColor = new Color(1f, 0.5f, 0f, 1f); // Orange
    [SerializeField] private Color cooldownColor = new Color(0.5f, 0.5f, 0.5f, 1f); // Gray
    
    private void Start()
    {
        // Find player if not assigned
        if (playerAutoAttack == null)
        {
            PlayerController player = FindFirstObjectByType<PlayerController>();
            if (player != null)
            {
                playerAutoAttack = player.GetComponent<AutoAttack>();
            }
        }
        
        // Get components if not assigned
        if (button == null) button = GetComponent<Button>();
        if (buttonImage == null) buttonImage = GetComponent<Image>();
        if (buttonText == null) buttonText = GetComponentInChildren<TextMeshProUGUI>();
        
        // Add button click listener
        if (button != null)
        {
            button.onClick.AddListener(OnButtonClick);
        }
    }
    
    private void Update()
    {
        if (playerAutoAttack == null) return;
        
        bool canUse = playerAutoAttack.CanUseScatterShot;
        
        // Update button interactability
        if (button != null)
        {
            button.interactable = canUse;
        }
        
        // Update button color
        if (buttonImage != null)
        {
            buttonImage.color = canUse ? readyColor : cooldownColor;
        }
        
        // Update button text
        if (buttonText != null)
        {
            if (canUse)
            {
                buttonText.text = "*";
            }
            else
            {
                float cooldown = playerAutoAttack.ScatterCooldownRemaining;
                buttonText.text = Mathf.Ceil(cooldown).ToString();
            }
        }
    }
    
    private void OnButtonClick()
    {
        if (playerAutoAttack != null)
        {
            playerAutoAttack.FireScatterShot();
        }
    }
}
