using UnityEngine;

public class Dashing : MonoBehaviour
{
    public float dashSpeed = 40f; // Speed of the dash
    public float dashDuration = 0.2f; // How long the dash lasts

    private CharacterController controller;
    private bool isDashing = false;
    private float dashTimeLeft;
    private Vector3 dashDirection;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // Check for dash input (Q key)
        if (Input.GetKeyDown(KeyCode.Q) && !isDashing)
        {
            StartDash();
        }

        // Handle the dash movement
        if (isDashing)
        {
            if (dashTimeLeft > 0)
            {
                controller.Move(dashDirection * dashSpeed * Time.deltaTime);
                dashTimeLeft -= Time.deltaTime;
            }
            else
            {
                isDashing = false; // End the dash
            }
        }
    }

    void StartDash()
    {
        isDashing = true;
        dashTimeLeft = dashDuration;

        // Get the dash direction based on player input
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        dashDirection = new Vector3(moveX, 0,0 ).normalized;

        // If no input, dash forward based on the player's facing direction
        if (dashDirection == Vector3.zero)
        {
            dashDirection = transform.forward; // Dash in the direction the player is facing
        }
    }
}