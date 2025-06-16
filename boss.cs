using UnityEngine;

public class Boss : MonoBehaviour
{
    public Transform player; // Reference to the player
    public float rotationSpeed = 5f; // Speed at which the boss rotates to face the player
    public float shootInterval = 2f; // Time between shots
    public GameObject projectilePrefab; // Prefab for the projectile
    public Transform[] firePoints; // Array of fire points
    public float shootspeed = 100f;

    private float nextShootTime;

    void Start()
    {
        // Initialize the next shoot time
        nextShootTime = Time.time + shootInterval;

        // Check if firePoints are assigned
        if (firePoints == null || firePoints.Length == 0)
        {
            Debug.LogError("Fire points not assigned!");
        }
    }

    void Update()
    {
        if (player == null)
        {
            Debug.LogWarning("Player not assigned!");
            return;
        }

        // Rotate the boss to face the player
        RotateTowardsPlayer();

        // Shoot at the player at regular intervals
        if (Time.time >= nextShootTime)
        {
            ShootAtPlayer();
            nextShootTime = Time.time + shootInterval;
        }
    }

    void RotateTowardsPlayer()
    {
        // Calculate the direction to the player
        Vector3 direction = (player.position - transform.position).normalized;

        // Ensure the boss only rotates on the Y axis (to face the player horizontally)
        direction.y = 0;

        // Rotate the boss towards the player
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    void ShootAtPlayer()
    {
        if (projectilePrefab == null || firePoints == null || firePoints.Length == 0)
        {
            Debug.LogWarning("Projectile prefab or fire points not assigned!");
            return;
        }

        // Randomly select a fire point
        Transform selectedFirePoint = firePoints[Random.Range(0, firePoints.Length)];

        // Instantiate the projectile at the selected fire point
        GameObject projectile = Instantiate(projectilePrefab, selectedFirePoint.position, selectedFirePoint.rotation);

        // Calculate the direction to the player
        Vector3 shootDirection = (player.position - selectedFirePoint.position).normalized;

        // Set the projectile's velocity
        if (projectile.GetComponent<Rigidbody>() != null)
        {
            projectile.GetComponent<Rigidbody>().linearVelocity = shootDirection * shootspeed; // Adjust speed as needed
        }
        else
        {
            Debug.LogWarning("Projectile prefab does not have a Rigidbody component!");
        }
    }
}