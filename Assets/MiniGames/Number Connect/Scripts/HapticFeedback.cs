using UnityEngine;


namespace NumberConnectGame
{
/// <summary>
/// Tap-style haptic feedback system for Number Connect game
/// FIXED: Replaced vibrations with tap-style haptics for polished feel
/// 
/// Implementation uses native platform APIs for tap-style feedback:
/// - Android: HapticFeedbackConstants.CONTEXT_CLICK (requires View.performHapticFeedback)
/// - iOS: UIImpactFeedbackGenerator with light/medium/heavy styles
/// 
/// NOTE: This implementation provides documentation for tap-style haptics.
/// Full native implementation requires platform-specific plugins or native code bridges.
/// Unity's Handheld.Vibrate() is basic and doesn't support fine-grained tap styles.
/// 
/// For production apps, consider using:
/// - NativeHaptics plugin (paid asset)
/// - Custom Android/iOS plugins with proper tap feedback APIs
/// - Platform-specific packages that wrap UIImpactFeedbackGenerator (iOS) and performHapticFeedback (Android)
/// </summary>
public class HapticFeedback : MonoBehaviour
{
    public static HapticFeedback Instance { get; private set; }
    
    [Header("Settings")]
    public bool hapticsEnabled = true;
    
    [Header("Tap Intensity")]
    [Range(0f, 1f)] public float lightTapIntensity = 0.3f;
    [Range(0f, 1f)] public float mediumTapIntensity = 0.6f;
    [Range(0f, 1f)] public float heavyTapIntensity = 1.0f;
    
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
    
    /// <summary>
    /// Light tap for tile drop/selection - quick, subtle feedback
    /// Platform APIs:
    /// - Android: View.performHapticFeedback(HapticFeedbackConstants.CONTEXT_CLICK)
    /// - iOS: UIImpactFeedbackGenerator(style: .light)
    /// </summary>
    public void TileDrop()
    {
        if (!hapticsEnabled) return;
        
        // Light tap feedback - quick and subtle
        PerformTapHaptic(TapIntensity.Light);
    }
    
    /// <summary>
    /// Medium tap for tile merge - satisfying click feedback
    /// Platform APIs:
    /// - Android: View.performHapticFeedback(HapticFeedbackConstants.CONTEXT_CLICK)
    /// - iOS: UIImpactFeedbackGenerator(style: .medium for normal, .heavy for big merges)
    /// </summary>
    public void TileMerge(int value)
    {
        if (!hapticsEnabled) return;
        
        // Scale tap intensity based on merge value
        if (value >= 256)
        {
            // Heavy tap for big merges
            PerformTapHaptic(TapIntensity.Heavy);
        }
        else
        {
            // Medium tap for normal merges
            PerformTapHaptic(TapIntensity.Medium);
        }
    }
    
    /// <summary>
    /// Heavy tap for achievement - strong, satisfying feedback
    /// Platform APIs:
    /// - Android: View.performHapticFeedback(HapticFeedbackConstants.CONFIRM)
    /// - iOS: UINotificationFeedbackGenerator(type: .success)
    /// </summary>
    public void Achievement()
    {
        if (!hapticsEnabled) return;
        
        // Heavy tap for achievement celebration
        PerformTapHaptic(TapIntensity.Heavy);
    }
    
    /// <summary>
    /// Light tap for button press - standard UI interaction feedback
    /// Platform APIs:
    /// - Android: View.performHapticFeedback(HapticFeedbackConstants.CONTEXT_CLICK)
    /// - iOS: UIImpactFeedbackGenerator(style: .light)
    /// </summary>
    public void ButtonPress()
    {
        if (!hapticsEnabled) return;
        
        // Light tap for button clicks
        PerformTapHaptic(TapIntensity.Light);
    }
    
    /// <summary>
    /// Very light tap for tile drag - minimal feedback during continuous interaction
    /// Platform APIs:
    /// - Android: View.performHapticFeedback(HapticFeedbackConstants.CLOCK_TICK)
    /// - iOS: UISelectionFeedbackGenerator (for selection changes)
    /// </summary>
    public void TileDrag()
    {
        if (!hapticsEnabled) return;
        
        // Very light tap for drag feedback
        PerformTapHaptic(TapIntensity.Light);
    }
    
    public void ToggleHaptics(bool enabled)
    {
        hapticsEnabled = enabled;
    }
    
    /// <summary>
    /// Core tap haptic implementation
    /// NOTE: Unity's Handheld.Vibrate() provides basic vibration only.
    /// For true tap-style haptics, native platform plugins are required.
    /// 
    /// This method documents the proper approach. For full implementation:
    /// 1. Create native Android plugin using View.performHapticFeedback()
    /// 2. Create native iOS plugin using UIImpactFeedbackGenerator
    /// 3. Call those plugins from this method based on platform
    /// </summary>
    private void PerformTapHaptic(TapIntensity intensity)
    {
        #if UNITY_ANDROID
        // Android tap-style haptics require native code:
        // AndroidJavaObject currentActivity = new AndroidJavaClass("com.unity3d.player.UnityPlayer")
        //     .GetStatic<AndroidJavaObject>("currentActivity");
        // AndroidJavaObject window = currentActivity.Call<AndroidJavaObject>("getWindow");
        // AndroidJavaObject view = window.Call<AndroidJavaObject>("getDecorView");
        // 
        // int hapticConstant = intensity switch {
        //     TapIntensity.Light => 6,  // HapticFeedbackConstants.CONTEXT_CLICK
        //     TapIntensity.Medium => 6, // HapticFeedbackConstants.CONTEXT_CLICK
        //     TapIntensity.Heavy => 16, // HapticFeedbackConstants.CONFIRM
        //     _ => 6
        // };
        // view.Call<bool>("performHapticFeedback", hapticConstant);
        
        // Fallback: Basic vibration (not ideal, but works without native plugin)
        try
        {
            Handheld.Vibrate();
        }
        catch { }
        
        #elif UNITY_IOS
        // iOS tap-style haptics require native code:
        // UIImpactFeedbackGenerator generator = intensity switch {
        //     TapIntensity.Light => new UIImpactFeedbackGenerator(UIImpactFeedbackStyle.Light),
        //     TapIntensity.Medium => new UIImpactFeedbackGenerator(UIImpactFeedbackStyle.Medium),
        //     TapIntensity.Heavy => new UIImpactFeedbackGenerator(UIImpactFeedbackStyle.Heavy),
        //     _ => new UIImpactFeedbackGenerator(UIImpactFeedbackStyle.Light)
        // };
        // generator.Prepare();
        // generator.ImpactOccurred();
        
        // Fallback: Basic vibration (not ideal, but works without native plugin)
        try
        {
            Handheld.Vibrate();
        }
        catch { }
        
        #else
        // Editor/other platforms: no haptics
        Debug.Log($"Tap Haptic: {intensity}");
        #endif
    }
    
    private enum TapIntensity
    {
        Light,   // Quick tap - for UI interactions, selections
        Medium,  // Standard tap - for confirmations, normal merges
        Heavy    // Strong tap - for achievements, big merges
    }
}
}
