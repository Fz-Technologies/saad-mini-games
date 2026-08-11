using UnityEngine;

namespace MiniGame_BrickBreaker
{
    public class GameOverPanelController : MonoBehaviour
    {
        void Awake()
        {
            // Hide the panel on awake
            gameObject.SetActive(false);
        }
    }
}
