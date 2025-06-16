using UnityEngine;

public class DestroyOnTouch : MonoBehaviour
{
    // This method is called when another collider enters the trigger collider attached to this gameObject
    private void OnTriggerEnter(Collider other)
    {
        // Check if the other collider has the tag "Player"
        if (other.CompareTag("MapObject"))
        {
            // Destroy this gameObject
            Destroy(gameObject);
        }
    }
}
