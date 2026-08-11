namespace MiniGame_GrapplingHook
{
    using UnityEngine;

    public class PlayerDeathEffect : MonoBehaviour
    {
        public void ExplodePlayer(GameObject player)
        {
            if (player == null) return;
            
            // Simply disable the player
            player.SetActive(false);
        }
    }
}
