using UnityEngine;


namespace NumberMergeGame
{
public class HapticFeedback : MonoBehaviour
{
    public static HapticFeedback Instance { get; private set; }
    
    [Header("Settings")]
    public bool hapticsEnabled = true;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    
    // Light haptic for tile drop - SELECTION type (light tap)
    public void TileDrop()
    {
        if (!hapticsEnabled) return;
        
        #if UNITY_ANDROID || UNITY_IOS
        // Use light impact - like iOS UIImpactFeedbackGenerator.light
        Handheld.Vibrate(); // Unity doesn't support advanced haptics, this is basic vibration
        // TODO: Integrate native Android/iOS plugin for proper haptic types (HapticFeedbackConstants.CONTEXT_CLICK)
        #endif
    }
    
    // Medium haptic for tile merge - SUCCESS type (medium tap)
    public void TileMerge(int value)
    {
        if (!hapticsEnabled) return;
        
        #if UNITY_ANDROID || UNITY_IOS
        // For high-value merges, use heavier impact
        // Unity's Handheld.Vibrate() is very limited - all vibrations are same strength
        // For proper Android haptics: use HapticFeedbackConstants.CONTEXT_CLICK or CLOCK_TICK
        // For proper iOS haptics: use UIImpactFeedbackGenerator with .medium or .heavy style
        Handheld.Vibrate();
        
        // Note: To get proper tap-style haptics like polished apps:
        // - Android: Use native plugin with HapticFeedbackConstants (CONTEXT_CLICK, KEYBOARD_TAP, CLOCK_TICK)
        // - iOS: Use native plugin with UIImpactFeedbackGenerator (light, medium, heavy styles)
        #endif
    }
    
    // Strong haptic for achievement - NOTIFICATION type (success pattern)
    public void Achievement()
    {
        if (!hapticsEnabled) return;
        
        #if UNITY_ANDROID || UNITY_IOS
        // Achievement should use NOTIFICATION type feedback
        // Android: HapticFeedbackConstants.CONFIRM or custom pattern
        // iOS: UINotificationFeedbackGenerator.success
        Handheld.Vibrate();
        #endif
    }
    
    // Soft haptic for button press - SELECTION type (lightest tap)
    public void ButtonPress()
    {
        if (!hapticsEnabled) return;
        
        #if UNITY_ANDROID || UNITY_IOS
        // Button press should be very subtle
        // Android: HapticFeedbackConstants.KEYBOARD_TAP or VIRTUAL_KEY
        // iOS: UISelectionFeedbackGenerator
        Handheld.Vibrate();
        #endif
    }
    
    // Tiny haptic for tile drag - SELECTION type (very light tap)
    public void TileDrag()
    {
        if (!hapticsEnabled) return;
        
        #if UNITY_ANDROID || UNITY_IOS
        // Drag should be very light, almost imperceptible
        // Android: HapticFeedbackConstants.CLOCK_TICK (lightest)
        // iOS: UISelectionFeedbackGenerator
        Handheld.Vibrate();
        #endif
    }
    
    public void ToggleHaptics(bool enabled)
    {
        hapticsEnabled = enabled;
    }
}
}
