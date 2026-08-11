using UnityEngine;

public class AutoAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float attackInterval = 0.5f;
    [SerializeField] private float attackRange = 3f;
    [SerializeField] private float minAttackRange = 0.05f; // Reduced from 0.3 to 0.05
    [SerializeField] private Transform firePoint;
    
    [Header("Scatter Shot Settings")]
    [SerializeField] private int scatterBulletCount = 12;
    [SerializeField] private float scatterCooldown = 3f;
    
    [Header("Audio")]
    [SerializeField] private AudioClip[] playerAttackSounds; // Variations for attack
    [SerializeField] private AudioClip scattershotSound;
    
    private float attackTimer;
    private float scatterCooldownTimer = 0f;
    private AudioSource audioSource;
    
    public float ScatterCooldownRemaining => scatterCooldownTimer;
    public bool CanUseScatterShot => scatterCooldownTimer <= 0;
    
    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }
    
    private void Update()
    {
        attackTimer -= Time.deltaTime;
        scatterCooldownTimer -= Time.deltaTime;
        
        if (attackTimer <= 0)
        {
            AttackNearestEnemy();
            attackTimer = attackInterval;
        }
    }
    
    public void FireScatterShot()
    {
        if (!CanUseScatterShot || bulletPrefab == null) return;
        
        // Play scattershot sound
        if (audioSource != null && scattershotSound != null)
        {
            audioSource.PlayOneShot(scattershotSound);
        }
        
        // Start cooldown
        scatterCooldownTimer = scatterCooldown;
        
        // Fire bullets in all directions
        float angleStep = 360f / scatterBulletCount;
        Vector3 spawnPosition = firePoint != null ? firePoint.position : transform.position;
        
        for (int i = 0; i < scatterBulletCount; i++)
        {
            float angle = i * angleStep;
            float angleRad = angle * Mathf.Deg2Rad;
            Vector2 direction = new Vector2(Mathf.Cos(angleRad), Mathf.Sin(angleRad));
            
            GameObject bullet = Instantiate(bulletPrefab, spawnPosition, Quaternion.identity);
            Bullet bulletScript = bullet.GetComponent<Bullet>();
            if (bulletScript != null)
            {
                bulletScript.Initialize(direction);
            }
        }
    }
    
    private void AttackNearestEnemy()
    {
        if (bulletPrefab == null) return;
        
        // Find nearest enemy
        Enemy nearestEnemy = FindNearestEnemy();
        
        if (nearestEnemy != null)
        {
            // Play random attack sound variation
            if (audioSource != null && playerAttackSounds != null && playerAttackSounds.Length > 0)
            {
                AudioClip randomAttack = playerAttackSounds[Random.Range(0, playerAttackSounds.Length)];
                audioSource.PlayOneShot(randomAttack);
            }
            
            // Calculate direction to enemy
            Vector2 direction = (nearestEnemy.transform.position - transform.position).normalized;
            
            // Spawn bullet
            Vector3 spawnPosition = firePoint != null ? firePoint.position : transform.position;
            GameObject bullet = Instantiate(bulletPrefab, spawnPosition, Quaternion.identity);
            
            // Initialize bullet
            Bullet bulletScript = bullet.GetComponent<Bullet>();
            if (bulletScript != null)
            {
                bulletScript.Initialize(direction);
            }
        }
    }
    
    private Enemy FindNearestEnemy()
    {
        Enemy[] enemies = FindObjectsOfType<Enemy>();
        Enemy nearest = null;
        float nearestDistance = attackRange;
        
        foreach (Enemy enemy in enemies)
        {
            // Skip dead enemies
            if (enemy.IsDead()) continue;
            
            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            
            // Only target enemies within range and beyond minimum range
            if (distance <= attackRange && distance >= minAttackRange && distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = enemy;
            }
        }
        
        return nearest;
    }
}
