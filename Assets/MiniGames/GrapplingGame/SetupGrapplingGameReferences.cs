namespace MiniGame_GrapplingHook
{
    using UnityEngine;
    using UnityEngine.UI;
    using UnityEngine.EventSystems;
    using UnityEngine.Rendering;
    using UnityEngine.Rendering.Universal;

    public class SetupGrapplingGameReferences : MonoBehaviour
    {
        public static void Execute()
        {
            Debug.Log("Starting GrapplingGame setup...");
            
            // Find all GameObjects
            GameObject player = GameObject.Find("Player");
            GameObject mainCamera = GameObject.Find("Main Camera");
            GameObject pickupSpawner = GameObject.Find("PickupSpawner");
            GameObject platformSpawner = GameObject.Find("PlatformSpawner");
            GameObject scoreManager = GameObject.Find("ScoreManager");
            GameObject audioManager = GameObject.Find("AudioManager");
            GameObject particleSpawner = GameObject.Find("ParticleSpawner");
            GameObject deathEffect = GameObject.Find("PlayerDeathEffect");
            GameObject eventSystem = GameObject.Find("EventSystem");
            GameObject ground = GameObject.Find("Ground");
            GameObject deathZoneVisual = GameObject.Find("GameObject/DeathZoneVisual");
            
            // Setup Player
            if (player != null)
            {
                EnsureComponent<GrapplingHook>(player);
                EnsureComponent<PlayerSquash>(player);
                EnsureComponent<DeathZone>(player);
                EnsureComponent<Rigidbody2D>(player);
                EnsureComponent<BoxCollider2D>(player);
                EnsureComponent<SpriteRenderer>(player);
                EnsureComponent<Volume>(player);
                Debug.Log("Player components added");
            }
            
            // Setup Main Camera
            if (mainCamera != null)
            {
                EnsureComponent<Camera>(mainCamera);
                EnsureComponent<AudioListener>(mainCamera);
                EnsureComponent<UniversalAdditionalCameraData>(mainCamera);
                EnsureComponent<CameraFollow>(mainCamera);
                EnsureComponent<CameraShake>(mainCamera);
                Debug.Log("Camera components added");
            }
            
            // Setup PickupSpawner
            if (pickupSpawner != null)
            {
                EnsureComponent<PickupSpawner>(pickupSpawner);
                Debug.Log("PickupSpawner component added");
            }
            
            // Setup PlatformSpawner
            if (platformSpawner != null)
            {
                EnsureComponent<PlatformSpawner>(platformSpawner);
                Debug.Log("PlatformSpawner component added");
            }
            
            // Setup ScoreManager
            if (scoreManager != null)
            {
                EnsureComponent<ScoreManager>(scoreManager);
                Debug.Log("ScoreManager component added");
            }
            
            // Setup AudioManager
            if (audioManager != null)
            {
                EnsureComponent<AudioManager>(audioManager);
                EnsureComponent<AudioSource>(audioManager);
                Debug.Log("AudioManager component added");
            }
            
            // Setup ParticleSpawner
            if (particleSpawner != null)
            {
                EnsureComponent<ParticleSpawner>(particleSpawner);
                Debug.Log("ParticleSpawner component added");
            }
            
            // Setup PlayerDeathEffect
            if (deathEffect != null)
            {
                EnsureComponent<PlayerDeathEffect>(deathEffect);
                Debug.Log("PlayerDeathEffect component added");
            }
            
            // Setup EventSystem
            if (eventSystem != null)
            {
                EnsureComponent<EventSystem>(eventSystem);
                EnsureComponent<StandaloneInputModule>(eventSystem);
                Debug.Log("EventSystem components added");
            }
            
            // Setup Ground
            if (ground != null)
            {
                EnsureComponent<BoxCollider2D>(ground);
                EnsureComponent<SpriteRenderer>(ground);
                EnsureComponent<Rigidbody2D>(ground);
                EnsureComponent<Volume>(ground);
                Debug.Log("Ground components added");
            }
            
            // Setup DeathZoneVisual
            if (deathZoneVisual != null)
            {
                EnsureComponent<SpriteRenderer>(deathZoneVisual);
                EnsureComponent<Volume>(deathZoneVisual);
                EnsureComponent<DeathZoneFollow>(deathZoneVisual);
                EnsureComponent<Animator>(deathZoneVisual);
                Debug.Log("DeathZoneVisual components added");
            }
            
            // Setup UI components
            SetupUIComponents();
            
            Debug.Log("GrapplingGame setup complete!");
        }
        
        static void SetupUIComponents()
        {
            // Setup Canvas
            GameObject canvas = GameObject.Find("Canvas");
            if (canvas != null)
            {
                EnsureComponent<Canvas>(canvas);
                EnsureComponent<CanvasScaler>(canvas);
                EnsureComponent<GraphicRaycaster>(canvas);
            }
            
            // Setup Main Camera Canvas
            GameObject cameraCanvas = GameObject.Find("Main Camera/Canvas");
            if (cameraCanvas != null)
            {
                EnsureComponent<Canvas>(cameraCanvas);
                EnsureComponent<CanvasScaler>(cameraCanvas);
                EnsureComponent<GraphicRaycaster>(cameraCanvas);
            }
            
            // Setup MainMenuButton
            GameObject mainMenuBtn = GameObject.Find("MainMenuButton");
            if (mainMenuBtn != null)
            {
                EnsureComponent<Button>(mainMenuBtn);
                EnsureComponent<Image>(mainMenuBtn);
                EnsureComponent<BackToMenuButton>(mainMenuBtn);
                
                GameObject btnText = GameObject.Find("MainMenuButton/Text");
                if (btnText != null)
                {
                    EnsureComponent<Text>(btnText);
                }
            }
            
            // Setup UI Images and Text
            GameObject sc = GameObject.Find("Canvas/sc");
            if (sc != null)
            {
                EnsureComponent<Image>(sc);
                GameObject scoreText = GameObject.Find("Canvas/sc/ScoreText");
                if (scoreText != null)
                {
                    EnsureComponent<Text>(scoreText);
                }
            }
            
            // Setup GameOverPanel
            GameObject gameOverPanel = GameObject.Find("Canvas/sc/GameOverPanel");
            if (gameOverPanel != null)
            {
                EnsureComponent<Image>(gameOverPanel);
                
                GameObject gameOverText = GameObject.Find("Canvas/sc/GameOverPanel/GameOverText");
                if (gameOverText != null)
                {
                    EnsureComponent<Text>(gameOverText);
                }
                
                GameObject scoreTextGO = GameObject.Find("Canvas/sc/GameOverPanel/ScoreText");
                if (scoreTextGO != null)
                {
                    EnsureComponent<Text>(scoreTextGO);
                }
                
                GameObject restartBtn = GameObject.Find("Canvas/sc/GameOverPanel/RestartButton");
                if (restartBtn != null)
                {
                    EnsureComponent<Button>(restartBtn);
                    EnsureComponent<Image>(restartBtn);
                    
                    GameObject restartText = GameObject.Find("Canvas/sc/GameOverPanel/RestartButton/Text");
                    if (restartText != null)
                    {
                        EnsureComponent<Text>(restartText);
                    }
                }
            }
            
            // Setup Global Light 2D
            GameObject globalLight = GameObject.Find("Global Light 2D");
            if (globalLight != null)
            {
                EnsureComponent<Light2D>(globalLight);
            }
            
            Debug.Log("UI components setup complete");
        }
        
        static T EnsureComponent<T>(GameObject go) where T : Component
        {
            T component = go.GetComponent<T>();
            if (component == null)
            {
                component = go.AddComponent<T>();
                Debug.Log($"Added {typeof(T).Name} to {go.name}");
            }
            return component;
        }
    }
}
