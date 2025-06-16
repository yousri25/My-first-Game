using UnityEngine;

public class TeleportAndSwitchPlayer : MonoBehaviour
{
    public GameObject secondPlayer;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Teleport"))
        {
            gameObject.SetActive(false);
            secondPlayer.SetActive(true);
        }
    }
}