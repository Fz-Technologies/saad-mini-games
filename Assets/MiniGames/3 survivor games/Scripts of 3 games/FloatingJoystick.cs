using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class FloatingJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("Joystick Settings")]
    [SerializeField] private float joystickRange = 50f;
    [SerializeField] private bool hideOnRelease = true;
    
    [Header("References")]
    [SerializeField] private RectTransform joystickBackground;
    [SerializeField] private RectTransform joystickHandle;
    [SerializeField] private Canvas canvas;
    
    private Vector2 inputDirection;
    private Vector2 joystickCenter;
    private bool isDragging = false;
    
    private void Start()
    {
        if (canvas == null)
        {
            canvas = GetComponentInParent<Canvas>();
        }
        
        // Hide joystick at start
        if (hideOnRelease)
        {
            SetJoystickVisibility(false);
        }
    }
    
    public void OnPointerDown(PointerEventData eventData)
    {
        // Show joystick at touch position
        Vector2 touchPosition;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            transform as RectTransform,
            eventData.position,
            eventData.pressEventCamera,
            out touchPosition
        );
        
        joystickBackground.anchoredPosition = touchPosition;
        joystickCenter = touchPosition;
        
        SetJoystickVisibility(true);
        isDragging = true;
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging) return;
        
        Vector2 touchPosition;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            transform as RectTransform,
            eventData.position,
            eventData.pressEventCamera,
            out touchPosition
        );
        
        Vector2 direction = touchPosition - joystickCenter;
        
        // Clamp the direction to joystick range
        if (direction.magnitude > joystickRange)
        {
            direction = direction.normalized * joystickRange;
        }
        
        joystickHandle.anchoredPosition = direction;
        
        // Calculate input direction (normalized)
        inputDirection = direction / joystickRange;
    }
    
    public void OnPointerUp(PointerEventData eventData)
    {
        isDragging = false;
        inputDirection = Vector2.zero;
        joystickHandle.anchoredPosition = Vector2.zero;
        
        if (hideOnRelease)
        {
            SetJoystickVisibility(false);
        }
    }
    
    private void SetJoystickVisibility(bool visible)
    {
        joystickBackground.gameObject.SetActive(visible);
    }
    
    public Vector2 GetInputDirection()
    {
        return inputDirection;
    }
}
