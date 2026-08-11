using UnityEngine;
using MiniGame_BrickBreaker;

public class AssignBrickSprites : MonoBehaviour
{
    public static void Execute()
    {
        // Load all brick sprites
        Sprite normalSprite = Resources.Load<Sprite>("Sprites/NormalBrick");
        Sprite mediumSprite = Resources.Load<Sprite>("Sprites/MediumBrick");
        Sprite hardSprite = Resources.Load<Sprite>("Sprites/HardBrick");
        Sprite unbreakableSprite = Resources.Load<Sprite>("Sprites/UnbreakableBrick");
        Sprite explosiveSprite = Resources.Load<Sprite>("Sprites/ExplosiveBrick");
        Sprite duplicateBallSprite = Resources.Load<Sprite>("Sprites/DuplicateBallBrick");
        
        // Load brick prefab
        GameObject brickPrefab = Resources.Load<GameObject>("Prefabs/Brick");
        
        if (brickPrefab != null)
        {
            BrickController brickController = brickPrefab.GetComponent<BrickController>();
            if (brickController != null)
            {
                brickController.normalSprite = normalSprite;
                brickController.mediumSprite = mediumSprite;
                brickController.hardSprite = hardSprite;
                brickController.unbreakableSprite = unbreakableSprite;
                brickController.explosiveSprite = explosiveSprite;
                brickController.duplicateBallSprite = duplicateBallSprite;
                
                Debug.Log("Brick sprites assigned successfully!");
            }
        }
        else
        {
            Debug.LogError("Brick prefab not found in Resources/Prefabs/");
        }
    }
}
