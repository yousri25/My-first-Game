using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float life = 3;

    void Awake()
    {
        Destroy(gameObject, life); // Destroy the bullet after a set lifetime
    }

    void OnCollisionEnter(Collision collision)
    {
        // Check if the bullet collides with an object tagged as "Player" or "teleport2"
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("teleport2"))
        {
            Destroy(gameObject); // Destroy the bullet
            return; // Exit the method early to avoid further checks
        }

        // Handle collision with objects that are not tagged as "MapObject"
        if (!collision.gameObject.CompareTag("MapObject"))
        {
            Destroy(collision.gameObject); // Destroy the collided object
        }

        // Handle collision with objects tagged as "Boss"
        if (collision.gameObject.CompareTag("Boss")) // Ensure the boss has the "Boss" tag
        {
            // Get the Checkpoint component from the collided object
            Checkpoint checkpoint = collision.gameObject.GetComponent<Checkpoint>();
            if (checkpoint != null)
            {
                checkpoint.KilledByPlayer(); // Call the method to notify the boss was killed by the player
            }

            Destroy(gameObject); // Destroy the bullet
        }

        Destroy(gameObject); // Destroy the bullet after any collision
    }
}