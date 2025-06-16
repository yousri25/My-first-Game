using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public float wanderRange = 10f; // Range for random wandering
    public float chaseSpeed = 5f; // Speed when chasing the player
    public float fireRange = 7f; // Range to start shooting
    public float fireRate = 1f; // Rate of fire (shots per second)
    public GameObject bulletPrefab; // Prefab for the bullet
    public Transform firePoint; // Point from where bullets are fired
    public LayerMask groundLayer; // Layer for the ground

    private Transform player;
    private Vector3 wanderTarget;
    private float nextFireTime;
    private bool isChasing = false;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        SetNewWanderTarget();
    }

    void Update()
    {
        // Find the active player
        FindActivePlayer();

        // If no player is found, wander and exit
        if (player == null)
        {
            Debug.Log("No active player found. Wandering.");
            Wander();
            return;
        }

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= fireRange)
        {
            Debug.Log("Shooting at Player. Position: " + transform.position);
            ShootAtPlayer();
            isChasing = false;
        }
        else if (distanceToPlayer <= wanderRange)
        {
            Debug.Log("Chasing Player. Position: " + transform.position);
            ChasePlayer();
            isChasing = true;
        }
        else
        {
            Debug.Log("Wandering. Position: " + transform.position);
            Wander();
            isChasing = false;
        }

        StayGrounded();
    }

    void FindActivePlayer()
    {
        // Find all objects with the "Player" tag
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");

        // Check which player is active
        foreach (GameObject p in players)
        {
            if (p.activeInHierarchy)
            {
                player = p.transform;
                return;
            }
        }

        // If no active player is found, set player to null
        player = null;
    }

    void SetNewWanderTarget()
    {
        // Set a new random target within the wander range
        wanderTarget = transform.position + new Vector3(Random.Range(-wanderRange, wanderRange), 0, Random.Range(-wanderRange, wanderRange));
    }

    void Wander()
    {
        // Calculate direction to the wander target
        Vector3 direction = (wanderTarget - transform.position).normalized;
        if (float.IsNaN(direction.x)) // Check for invalid direction
        {
            Debug.LogError("Invalid direction detected during wandering!");
            SetNewWanderTarget();
            return;
        }

        // Apply linear velocity for movement
        rb.linearVelocity = new Vector3(direction.x * chaseSpeed, rb.linearVelocity.y, direction.z * chaseSpeed);

        // Rotate towards the wander target
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
        }

        // If the enemy reaches the target, set a new one
        if (Vector3.Distance(transform.position, wanderTarget) < 0.5f)
        {
            SetNewWanderTarget();
        }
    }

    void ChasePlayer()
    {
        // Calculate direction to the player
        Vector3 direction = (player.position - transform.position).normalized;
        if (float.IsNaN(direction.x)) // Check for invalid direction
        {
            Debug.LogError("Invalid direction detected during chasing!");
            return;
        }

        // Apply linear velocity for movement
        rb.linearVelocity = new Vector3(direction.x * chaseSpeed, rb.linearVelocity.y, direction.z * chaseSpeed);

        // Rotate towards the player
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
        }
    }

    void ShootAtPlayer()
    {
        // Check if it's time to fire
        if (Time.time >= nextFireTime)
        {
            // Instantiate a bullet and set its direction
            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            bullet.GetComponent<Rigidbody>().linearVelocity = (player.position - firePoint.position).normalized * 10f;

            // Set the next fire time
            nextFireTime = Time.time + 1f / fireRate;
        }
    }

    void StayGrounded()
    {
        // Raycast to check if the enemy is grounded
        RaycastHit hit;
        if (!Physics.Raycast(transform.position, Vector3.down, out hit, 1.1f, groundLayer))
        {
            // If not grounded, apply downward force
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, -5f, rb.linearVelocity.z);
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Draw the wander range in the editor
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, wanderRange);

        // Draw the fire range in the editor
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, fireRange);
    }
}