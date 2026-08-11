using UnityEngine;

namespace TowerGame
{
[RequireComponent(typeof(Light))]
public class GlowLightController : MonoBehaviour
{
    public GameManager gameManager;
    private Light glowLight;

    void Start()
    {
        glowLight = GetComponent<Light>();
        if (gameManager == null)
        {
            gameManager = FindObjectOfType<GameManager>();
        }
    }

    void Update()
    {
        if (glowLight != null && gameManager != null)
        {
            // Match the light color to current block color
            Color targetColor = gameManager.GetCurrentColor();
            glowLight.color = Color.Lerp(glowLight.color, targetColor, Time.deltaTime * 2f);
        }
    }
}
}
