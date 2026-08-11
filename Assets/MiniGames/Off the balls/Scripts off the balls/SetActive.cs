using UnityEngine;

namespace MiniGame_BallJumper
{
    [System.Serializable]
    public class SetActiveArgs
    {
    public string path;
    public bool active;
}

public class SetActive
{
    public static string Execute(string argsJson)
    {
        var args = JsonUtility.FromJson<SetActiveArgs>(argsJson);
        GameObject obj = GameObject.Find(args.path);
        if (obj == null) return "GameObject not found: " + args.path;
        
        obj.SetActive(args.active);
        return "Set " + args.path + " active to " + args.active;
    }
    }
}
