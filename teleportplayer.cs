using UnityEngine;

public class PlayerSwitcher : MonoBehaviour
{
    public GameObject player1; // Reference to the first player GameObject
    public GameObject player2; // Reference to the second player GameObject

    private bool isPlayer1Active = true; // Tracks which player is currently active

    void Start()
    {
        // Ensure only Player 1 is active at the start
        player1.SetActive(true);
        player2.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        // Check if the collided object has the tag "Teleport2"
        if (other.CompareTag("Teleport2"))
        {
            SwitchPlayers();
        }
    }

    void SwitchPlayers()
    {
        // Toggle between players
        if (isPlayer1Active)
        {
            player1.SetActive(false);
            player2.SetActive(true);
        }
        else
        {
            player1.SetActive(true);
            player2.SetActive(false);
        }

        // Flip the active player flag
        isPlayer1Active = !isPlayer1Active;
    }
}