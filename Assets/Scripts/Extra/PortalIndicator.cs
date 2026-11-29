using UnityEngine; // Imports core Unity classes (MonoBehaviour, Vector3, Camera, Mathf)
using UnityEngine.UI; // Needed to control the UI Image component of the arrow

public class PortalIndicator : MonoBehaviour // Attach this script to your UI Arrow object on the Canvas
{
    [Header("References")] // Organizes target references in the Inspector
    public Transform portalTarget; // The portal Transform the arrow should point toward
    public Camera mainCamera; // The player's active camera (auto-fills if left empty)

    [Header("Screen Padding")] // Controls how close to the screen edge the arrow sits
    public float edgePadding = 60f; // Distance in pixels from the edges of the screen

    [Header("Bobbing Animation")] // NEW: Organizes bobbing animation settings in the Inspector
    public float bobSpeed = 5f; // NEW: How fast the arrow bobs back and forth
    public float bobDistance = 8f; // NEW: How far (in pixels) the arrow moves during each bob

    private RectTransform arrowRect; // Stores this UI arrow's RectTransform for moving and rotating it
    private Image arrowImage; // Stores the UI Image so we can show/hide the arrow easily

    void Awake() // Runs before Start() when the object is initialized
    {
        arrowRect = GetComponent<RectTransform>(); // Grabs the RectTransform attached to this UI element
        arrowImage = GetComponent<Image>(); // Grabs the Image component attached to this UI element

        if (mainCamera == null) // If no camera was manually assigned in the Inspector...
        {
            mainCamera = Camera.main; // Automatically finds the scene's MainCamera
        }

        // Hide the arrow at the start of the level before the portal spawns
        HideArrow();
    }

    void Update() // Runs every frame to update the arrow's position and rotation
    {
        // If there is no portal yet, do nothing
        if (portalTarget == null) return;

        // Convert the portal's 3D/2D world position into 2D screen pixel coordinates
        Vector3 screenPos = mainCamera.WorldToScreenPoint(portalTarget.position);

        // In 3D games, if screenPos.z is negative, the portal is behind the camera
        bool isBehindCamera = screenPos.z < 0f;
        if (isBehindCamera)
        {
            screenPos *= -1f; // Flips the coordinates so the arrow points toward the bottom edge instead of inverting
        }

        // Check if the portal is currently visible inside the camera's screen bounds
        bool isOnScreen = !isBehindCamera &&
                          screenPos.x > edgePadding && screenPos.x < Screen.width - edgePadding &&
                          screenPos.y > edgePadding && screenPos.y < Screen.height - edgePadding;

        Vector3 basePosition; // NEW: Stores the arrow's target screen position before adding the bob offset

        if (isOnScreen) // If the player can already see the portal on screen...
        {
            // Place the base position slightly above the portal so it hovers over it as a marker
            basePosition = screenPos + new Vector3(0f, 50f, 0f);
            arrowRect.rotation = Quaternion.Euler(0f, 0f, 180f); // Rotates arrow to point straight down at the portal
        }
        else // If the portal is off-screen...
        {
            // Find the center of the player's screen
            Vector3 screenCenter = new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0f);

            // Calculate the direction vector from the center of the screen toward the portal
            Vector3 direction = (screenPos - screenCenter).normalized;

            // Calculate the angle in degrees so the arrow rotates to point toward the portal
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            arrowRect.rotation = Quaternion.Euler(0f, 0f, angle - 90f); // '- 90f' assumes your arrow sprite points UP

            // Clamp the arrow's X and Y position so it hugs the inside border of the screen
            float clampedX = Mathf.Clamp(screenPos.x, edgePadding, Screen.width - edgePadding);
            float clampedY = Mathf.Clamp(screenPos.y, edgePadding, Screen.height - edgePadding);

            // Set the base position to that clamped edge spot
            basePosition = new Vector3(clampedX, clampedY, 0f);
        }

        // NEW: Calculate a smooth wave between -1 and +1 over time, then multiply by bobDistance
        float bobOffset = Mathf.Sin(Time.time * bobSpeed) * bobDistance;

        // NEW: Push the arrow back and forth along 'arrowRect.up' (the direction the tip is pointing)
        arrowRect.position = basePosition + (arrowRect.up * bobOffset);
    }

    // Call this public method as soon as the 4th spawner is destroyed and the portal appears
    public void ShowArrow(Transform spawnedPortal)
    {
        if (arrowImage == null)
        {
            arrowImage = GetComponent<Image>();
        }

        gameObject.SetActive(true); // Ensures the GameObject itself is active
        portalTarget = spawnedPortal; // Saves the newly spawned portal as the target to track
        arrowImage.enabled = true; // Makes the arrow visible on screen
    }

    // Hides the arrow when no portal is active
    public void HideArrow()
    {
        portalTarget = null; // Clears the target reference
        arrowImage.enabled = false; // Hides the arrow graphic
    }
}
