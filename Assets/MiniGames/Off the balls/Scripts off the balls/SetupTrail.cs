using UnityEngine;

namespace MiniGame_BallJumper
{
    [System.Serializable]
    public class TrailArgs
    {
    public string playerPath;
    public float time;
    public float startWidth;
    public float endWidth;
    public string startColor;
    public string endColor;
}

public class SetupTrail
{
    public static string Execute(string argsJson)
    {
        var args = JsonUtility.FromJson<TrailArgs>(argsJson);
        GameObject player = GameObject.Find(args.playerPath);
        if (player == null) return "Player not found";
        
        TrailRenderer trail = player.GetComponent<TrailRenderer>();
        if (trail == null) return "TrailRenderer not found";
        
        trail.time = args.time;
        trail.startWidth = args.startWidth;
        trail.endWidth = args.endWidth;
        
        // Parse colors
        string[] startParts = args.startColor.Split(',');
        Color startCol = new Color(
            float.Parse(startParts[0]),
            float.Parse(startParts[1]),
            float.Parse(startParts[2]),
            float.Parse(startParts[3])
        );
        
        string[] endParts = args.endColor.Split(',');
        Color endCol = new Color(
            float.Parse(endParts[0]),
            float.Parse(endParts[1]),
            float.Parse(endParts[2]),
            float.Parse(endParts[3])
        );
        
        trail.startColor = startCol;
        trail.endColor = endCol;
        
        // Set material
        trail.material = new Material(Shader.Find("Sprites/Default"));
        trail.sortingOrder = 5;
        
        return "Trail configured successfully";
    }
    }
}
