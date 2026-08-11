using UnityEngine;
using System.Collections;

namespace BasketBallFlap
{
    public class GoalSpawner : MonoBehaviour
{
    [Header("Spawning Settings")]
    [SerializeField] private GameObject goalPrefab;
    [SerializeField] private float spawnInterval = 2.5f;
    [SerializeField] private float spawnXPosition = 10f;
    [SerializeField] private float minYPosition = -2f;
    [SerializeField] private float maxYPosition = 2f;
    
    [Header("Goal Movement")]
    [SerializeField] private float goalSpeed = 3f;
    
    private bool isSpawning = false;
    private Coroutine spawnCoroutine;
    
    public void StartSpawning()
    {
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
        }
        
        isSpawning = true;
        spawnCoroutine = StartCoroutine(SpawnGoalsRoutine());
    }
    
    public void StopSpawning()
    {
        isSpawning = false;
        
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }
        
        // Destroy all existing goals
        GameObject[] goals = GameObject.FindGameObjectsWithTag("Goal");
        foreach (GameObject goal in goals)
        {
            Destroy(goal);
        }
    }
    
    private IEnumerator SpawnGoalsRoutine()
    {
        while (isSpawning)
        {
            SpawnGoal();
            yield return new WaitForSeconds(spawnInterval);
        }
    }
    
    private void SpawnGoal()
    {
        if (goalPrefab == null) return;
        
        float randomY = Random.Range(minYPosition, maxYPosition);
        Vector3 spawnPosition = new Vector3(spawnXPosition, randomY, 0);
        
        GameObject goal = Instantiate(goalPrefab, spawnPosition, Quaternion.identity);
        goal.tag = "Goal";
        
        // Add movement component
        GoalMover mover = goal.GetComponent<GoalMover>();
        if (mover == null)
        {
            mover = goal.AddComponent<GoalMover>();
        }
        mover.SetSpeed(goalSpeed);
    }
    }
}
