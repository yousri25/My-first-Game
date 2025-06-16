using UnityEngine;

public class Checkpoint : MonoBehaviour // Renamed from Boss to Checkpoint
{
    public GameObject cubePrefab; // Reference to the cube prefab
    private bool killedByPlayer = false; // Track if the boss was killed by the player

    // Call this method when the boss is killed by the player
    public void KilledByPlayer()
    {
        killedByPlayer = true;
        Destroy(gameObject); // Destroy the boss
    }

    // This method is called when the GameObject is destroyed
    private void OnDestroy()
    {
        if (killedByPlayer && cubePrefab != null)
        {
            // Spawn the cube at the boss's position
            Instantiate(cubePrefab, transform.position, Quaternion.identity);
        }
    }
}