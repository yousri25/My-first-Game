using UnityEngine;

public class BossBullet : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Check if the bullet collides with the player
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.ResetGame();
            Destroy(gameObject);
        }
    }
}