using UnityEngine;

public class respawnthirdperson : MonoBehaviour
{
    [SerializeField] private float respawnHeight = -1f; // Height at which the player respawns
    [SerializeField] private Vector3 spawnPosition = new Vector3(9f, 22f, -22f); // Respawn position

    private CharacterController characterController;

    private void Start()
    {
        // Get the CharacterController component attached to the player
        characterController = GetComponent<CharacterController>();
    }

    private void FixedUpdate()
    {
        // Check if the player has fallen below the respawn height
        if (transform.position.y < respawnHeight)
        {
            RespawnPlayer();
        }
    }

    /*private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Check if the player collided with an object tagged as "lava"
        if (hit.gameObject.CompareTag("lava"))
        {
            Debug.Log("Player touched Lava.");
            RespawnPlayer();
        }
    }*/

    private void RespawnPlayer()
    {
        // Disable the CharacterController before moving the player
        characterController.enabled = false;

        // Move the player to the spawn position
        transform.position = spawnPosition;

        // Re-enable the CharacterController after moving
        characterController.enabled = true;
    }
}