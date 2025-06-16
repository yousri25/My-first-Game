using UnityEngine;

public class GrapplingGun : MonoBehaviour
{
    [Header("Grappling Hook Settings")]
    public Transform gunTip; // The point where the grappling hook is shot from
    public LayerMask grappleableMask; // Layers the grappling hook can attach to
    public float maxDistance = 100f; // Maximum distance the grappling hook can reach
    public float grappleSpeed = 10f; // Speed at which the player is pulled toward the hook
    public GameObject grapplingHookPrefab; // The grappling hook prefab

    private GameObject currentGrapplingHook;
    private LineRenderer lineRenderer;
    private bool isGrappling = false;
    private Vector3 grapplePoint;

    private CharacterController characterController; // Reference to the player's CharacterController

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.enabled = false;

        // Find the player's CharacterController
        characterController = transform.root.GetComponent<CharacterController>();

        // If the CharacterController is not found, log an error
        if (characterController == null)
        {
            Debug.LogError("No CharacterController found on the player!");
        }
    }

    void Update()
    {
        // Check for right mouse button click
        if (Input.GetMouseButtonDown(1)) // Right mouse button
        {
            StartGrapple();
        }

        if (Input.GetMouseButtonUp(1)) // Right mouse button released
        {
            StopGrapple();
        }

        // Draw the grappling rope
        if (isGrappling)
        {
            lineRenderer.SetPosition(0, gunTip.position);
            lineRenderer.SetPosition(1, grapplePoint);
        }
    }

    void FixedUpdate()
    {
        // Pull the player toward the grapple point
        if (isGrappling)
        {
            Vector3 direction = (grapplePoint - transform.position).normalized;
            characterController.Move(direction * grappleSpeed * Time.fixedDeltaTime);
        }
    }

    void StartGrapple()
    {
        // Raycast to find a grapple point
        RaycastHit hit;
        if (Physics.Raycast(gunTip.position, gunTip.forward, out hit, maxDistance, grappleableMask))
        {
            grapplePoint = hit.point;
            isGrappling = true;

            // Instantiate the grappling hook
            currentGrapplingHook = Instantiate(grapplingHookPrefab, gunTip.position, gunTip.rotation);
            currentGrapplingHook.GetComponent<Rigidbody>().angularVelocity = gunTip.forward * grappleSpeed;

            // Enable the line renderer
            lineRenderer.enabled = true;
        }
    }

    void StopGrapple()
    {
        isGrappling = false;
        lineRenderer.enabled = false;

        // Destroy the grappling hook
        if (currentGrapplingHook != null)
        {
            Destroy(currentGrapplingHook);
        }
    }
}