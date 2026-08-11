using UnityEngine;

[CreateAssetMenu(fileName = "NewMiniGame", menuName = "Mini Games Hub/Game Data")]
public class MiniGameData : ScriptableObject
{
    public string gameName;
    public Sprite thumbnail;
    public string sceneName;
}
