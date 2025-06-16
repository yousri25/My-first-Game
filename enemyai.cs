using UnityEngine;

public class enemyAI : MonoBehaviour
{
    public float moveSpeed = 3f;           // Speed of the enemy movement
    public float minIdleTime = 1f;        // Minimum time to idle before changing direction
    public float maxIdleTime = 3f;        // Maximum time to idle before changing direction
    public float wanderRadius = 5f;       // Radius within which the enemy can wander
    public float detectionRange = 10f;    // Range within which the enemy detects the player
    public float collisionCheckRadius = 1f; // Radius to check for collisions with the player
    public Transform player;              // Reference to the player's transform

    private Vector3 targetPosition;       // Target position to move towards
    private float idleTimer;              // Timer to track idle time
    private bool isMoving;                // Check if the enemy is currently moving
    private bool isChasingPlayer;         // Check if the enemy is chasing the player
    private CharacterController controller; // Reference to the CharacterController component

    void Start()
    {
        // Get the CharacterController component
        controller = GetComponent<CharacterController>();

        // Set an initial random target position
        SetNewRandomTarget();

        // If the player reference is not set, try to find it by tag
        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                player = playerObject.transform;
            }
            else
            {
                Debug.LogError("Player not found! Make sure the player has the 'Player' tag.");
            }
        }
    }

    void Update()
    {
        // Check if the player is within detection range
        if (player != null && Vector3.Distance(transform.position, player.position) <= detectionRange)
        {
            isChasingPlayer = true;
            targetPosition = player.position; // Set the target position to the player's position
        }
        else
        {
            isChasingPlayer = false;
        }

        if (isChasingPlayer)
        {
            // Move towards the player
            MoveTowardsTarget(targetPosition);
        }
        else
        {
            // Idle and wander behavior
            if (isMoving)
            {
                MoveTowardsTarget(targetPosition);

                // Check if the enemy has reached the target position
                if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
                {
                    isMoving = false;
                    idleTimer = Random.Range(minIdleTime, maxIdleTime); // Set a random idle time
                }
            }
            else
            {
                // Count down the idle timer
                idleTimer -= Time.deltaTime;

                // When the idle timer reaches zero, set a new random target position
                if (idleTimer <= 0)
                {
                    SetNewRandomTarget();
                    isMoving = true;
                }
            }
        }

        // Check for collisions with the player
        CheckForPlayerCollision();
    }

    // Move towards a target position
    private void MoveTowardsTarget(Vector3 target)
    {
        // Calculate the direction to the target
        Vector3 direction = (target - transform.position).normalized;

        // Move the enemy using the CharacterController
        controller.Move(direction * moveSpeed * Time.deltaTime);

        // Rotate towards the target position
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
        }
    }

    // Set a new random target position within the wander radius
    private void SetNewRandomTarget()
    {
        // Generate a random point within a circle on the XZ plane
        Vector2 randomDirection = Random.insideUnitCircle * wanderRadius;
        targetPosition = new Vector3(
            transform.position.x + randomDirection.x,
            transform.position.y, // Keep the same Y position (assuming movement is on a flat plane)
            transform.position.z + randomDirection.y
        );
    }

    // Check for collisions with the player
    private void CheckForPlayerCollision()
    {
        // Check for overlapping colliders within a sphere
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, collisionCheckRadius);
        foreach (Collider collider in hitColliders)
        {
            if (collider.CompareTag("Player"))
            {
                Debug.Log("Enemy caught the player! Resetting game...");
                GameManager.Instance.ResetGame(); // Use the GameManager to reset the game
                break; // Exit the loop once the player is found
            }
        }
    }

    // Optional: Draw the wander radius, detection range, and collision check radius in the editor for debugging
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, wanderRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, collisionCheckRadius);
    }
}