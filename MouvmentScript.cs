using UnityEngine;

public class PlayerMovement2 : MonoBehaviour
{
    public float moveSpeed = 5f;        // Base speed of the player movement
    public float sprintSpeed = 8f;     // Speed when sprinting
    public float jumpHeight = 1.5f;    // Height of the jump
    public float gravity = -9.81f;     // Gravity applied to the player
    public Transform cameraTransform;  // Reference to the camera's transform
    public CharacterController controller; // Reference to the CharacterController component

    private Vector3 velocity;          // Stores the player's vertical velocity
    private bool isGrounded;           // Check if the player is on the ground

    void Update()
    {
        // Check if the player is grounded
        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // Reset vertical velocity when grounded
        }

        // Get input from the keyboard
        float moveX = Input.GetAxis("Horizontal"); // A/D or Left/Right Arrow
        float moveZ = Input.GetAxis("Vertical");   // W/S or Up/Down Arrow

        // Create a movement vector relative to the camera's direction
        Vector3 movement = (cameraTransform.right * moveX) + (cameraTransform.forward * moveZ);
        movement.y = 0; // Ensure no vertical movement

        // Normalize the vector to ensure consistent speed in all directions
        movement.Normalize();

        // Check if the player is sprinting (holding Left Shift)
        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : moveSpeed;

        // Move the player using the CharacterController
        controller.Move(movement * currentSpeed * Time.deltaTime);

        // Jumping
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity); // Calculate jump velocity
        }

        // Apply gravity
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // Rotate the player to face the movement direction
        if (movement.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
        }
    }
}