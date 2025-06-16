using UnityEngine;

public class gunscript : MonoBehaviour
{
    public Transform bulletspawnpoit; // Point where bullets spawn
    public GameObject bulletprefab;   // Bullet prefab
    public float bulletspeed = 40;    // Speed of the bullet
    public int bulletCount = 0;      // Current bullet count
    public int bulletLimit = 5;      // Number of bullets before rotation

    public float rotationSpeed = 90f; // Degrees per second for rotation
    private bool isRotating = false;  // Flag to check if rotating
    private float totalRotation = 0f; // Track how much the gun has rotated
    private Quaternion initialRotation; // Store the initial rotation
    public AudioSource source;
    public AudioClip clip;

    private void Start()
    {
        initialRotation = transform.rotation; // Store the initial rotation
    }

    void Update()
    {
        // Check for mouse click
        if (Input.GetKeyUp(KeyCode.Mouse0) && !isRotating)
        {
            // Spawn bullet
            var bullet = Instantiate(bulletprefab, bulletspawnpoit.position, bulletspawnpoit.rotation);
            bullet.GetComponent<Rigidbody>().linearVelocity = bulletspawnpoit.forward * bulletspeed;

            // Increment bullet count
            IncrementBulletCount();
            shotsound();
        }

        // Check if bullet limit is reached
        /*if (bulletCount >= bulletLimit && !isRotating)
        {
            StartRotation();
        }

        // Smoothly rotate the gun if rotating
        if (isRotating)
        {
            RotateGun();
        }*/
    }

    void StartRotation()
    {
        Debug.Log("Starting 360-degree rotation");
        isRotating = true;
        bulletCount = 0; // Reset the counter
        totalRotation = 0f; // Reset rotation tracking
    }

    void RotateGun()
    {
        // Calculate how much to rotate this frame
        float rotationThisFrame = rotationSpeed * Time.deltaTime;
        transform.Rotate(0, rotationThisFrame, 0, Space.World);

        // Track total rotation
        totalRotation += rotationThisFrame;

        // Check if the gun has completed a full 360-degree rotation
        if (totalRotation >= 360f)
        {
            // Snap to exact initial rotation
            transform.rotation = initialRotation;
            isRotating = false; // Stop rotating
            Debug.Log("360-degree rotation complete and returned to initial position");
        }
    }

    public void IncrementBulletCount()
    {
        bulletCount++;
        Debug.Log("Bullet Count: " + bulletCount); // Debug bullet count
    }
    void shotsound()
    {
        source.PlayOneShot(clip);
    }
}