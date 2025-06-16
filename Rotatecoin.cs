using UnityEngine;

public class RotateCoin : MonoBehaviour
{
    public float rotationSpeed = 100f; // Speed of rotation in degrees per second

    private void Update()
    {
        // Rotate the coin around its Z-axis (for 2D) or Y-axis (for 3D)
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime); // For 2D (Z-axis)
        // transform.Rotate(0, rotationSpeed * Time.deltaTime, 0); // For 3D (Y-axis)
    }
}