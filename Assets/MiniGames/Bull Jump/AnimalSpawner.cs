using UnityEngine;

namespace BullJump
{
public class AnimalSpawner : MonoBehaviour
{
    public GameObject cow;
    public GameObject eagle;
    public float minSpawnDelay = 3f;
    public float maxSpawnDelay = 7f;
    
    private float nextSpawnTime;
    
    void Start()
    {
        // Deactivate both at start
        if (cow != null) cow.SetActive(false);
        if (eagle != null) eagle.SetActive(false);
        
        ScheduleNextSpawn();
    }
    
    void Update()
    {
        if (Time.time >= nextSpawnTime)
        {
            SpawnRandomAnimal();
            ScheduleNextSpawn();
        }
    }
    
    void SpawnRandomAnimal()
    {
        // Stop any playing animal sounds first
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopAnimalSound();
        }
        
        // Deactivate both first
        if (cow != null) cow.SetActive(false);
        if (eagle != null) eagle.SetActive(false);
        
        // Randomly choose cow or eagle
        bool spawnCow = Random.value > 0.5f;
        GameObject spawnedAnimal = null;
        
        if (spawnCow && cow != null)
        {
            cow.SetActive(true);
            spawnedAnimal = cow;
            SplineMovement cowMovement = cow.GetComponent<SplineMovement>();
            if (cowMovement != null)
            {
                cowMovement.moveLeftToRight = Random.value > 0.5f;
                cowMovement.ResetPosition();
            }
            
            // Play bull running sound
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayBullRunning();
            }
            
            // Trigger camera shake for cow
            CameraShake cameraShake = Camera.main.GetComponent<CameraShake>();
            if (cameraShake != null)
            {
                cameraShake.StartShake();
            }
        }
        else if (eagle != null)
        {
            eagle.SetActive(true);
            spawnedAnimal = eagle;
            SplineMovement eagleMovement = eagle.GetComponent<SplineMovement>();
            if (eagleMovement != null)
            {
                eagleMovement.moveLeftToRight = Random.value > 0.5f;
                eagleMovement.ResetPosition();
            }
            
            // Play eagle flying sound
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayEagleFlying();
            }
        }
        
        // Notify AI about the spawned animal
        if (spawnedAnimal != null && GameManager.Instance != null)
        {
            AIController blueAI = GameManager.Instance.GetBlueAI();
            if (blueAI != null && blueAI.enabled)
            {
                blueAI.OnAnimalSpawned(spawnedAnimal);
            }
        }
    }
    
    void ScheduleNextSpawn()
    {
        nextSpawnTime = Time.time + Random.Range(minSpawnDelay, maxSpawnDelay);
    }
}
}
