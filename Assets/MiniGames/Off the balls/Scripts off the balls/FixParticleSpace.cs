using UnityEngine;

namespace MiniGame_BallJumper
{
    public class FixParticleSpace
    {
    public static string Execute(string particlePath)
    {
        GameObject particleObj = GameObject.Find(particlePath);
        if (particleObj == null) return "Particle not found: " + particlePath;
        
        ParticleSystem ps = particleObj.GetComponent<ParticleSystem>();
        if (ps == null) return "ParticleSystem not found";
        
        var main = ps.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        
        // Make sure it's set to not loop and not play on awake
        main.loop = false;
        main.playOnAwake = false;
        
        return "Fixed particle space for: " + particlePath;
    }
    }
}
