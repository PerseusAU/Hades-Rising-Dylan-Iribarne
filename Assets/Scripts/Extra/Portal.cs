using System.Collections; // Needed for IEnumerator and Coroutines (used for the fade timer)
using UnityEngine; // Imports core Unity engine classes
using UnityEngine.UI; // Needed to create and fade the full-screen black UI Image
using UnityEngine.SceneManagement; // Needed to load the next scene after the fade finishes

public class LevelPortal : MonoBehaviour
{
    [Header("Portal Settings")]
    public string nextLevelSceneName = "Level 2"; // Name of the scene to load
    public string playerTag = "Player"; // Tag used to identify the player object

    [Header("Player Freeze Settings")] // NEW: Organizes player freeze options in the Inspector
    public bool freezePlayerOnEnter = true; // NEW: Toggle whether the player freezes when touching the portal
    public string movementScriptName = "PlayerMovement"; // NEW: Exact class name of your player's movement script

    [Header("Fade Settings")]
    public float fadeDuration = 1.0f; // How many seconds the fade-to-black takes
    public Color fadeColor = Color.black; // Color of the screen fade (defaults to solid black)

    private bool isLoading = false; // Prevents the portal from triggering twice

    // Runs when a 2D collider enters the portal trigger
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isLoading) return; // Ignore if already fading/loading

        if (other.CompareTag(playerTag)) // Check if the object touching the portal is the Player
        {
            if (freezePlayerOnEnter) FreezePlayer(other.gameObject); // NEW: Stop the player's movement
            StartCoroutine(FadeAndLoadScene()); // Start the smooth fade Coroutine
        }
    }

    // Runs when a 3D collider enters the portal trigger
    private void OnTriggerEnter(Collider other)
    {
        if (isLoading) return; // Ignore if already fading/loading

        if (other.CompareTag(playerTag)) // Check if the object touching the portal is the Player
        {
            if (freezePlayerOnEnter) FreezePlayer(other.gameObject); // NEW: Stop the player's movement
            StartCoroutine(FadeAndLoadScene()); // Start the smooth fade Coroutine
        }
    }

    // NEW: Freezes physics velocity and disables the player's movement script
    private void FreezePlayer(GameObject player)
    {
        // 1. Stop any 2D physics movement immediately so the player doesn't slide away
        Rigidbody2D rb2D = player.GetComponent<Rigidbody2D>();
        if (rb2D != null)
        {
            rb2D.linearVelocity = Vector2.zero; // Sets 2D speed to 0 (use 'rb2D.velocity' if on Unity 2022 or older)
            rb2D.simulated = false; // Freezes 2D physics simulation completely
        }

        // 2. Stop any 3D physics movement if this is a 3D game
        Rigidbody rb3D = player.GetComponent<Rigidbody>();
        if (rb3D != null)
        {
            rb3D.linearVelocity = Vector3.zero; // Sets 3D speed to 0
            rb3D.isKinematic = true; // Freezes 3D physics forces
        }

        // 3. Find and disable your movement script by its exact name
        if (!string.IsNullOrEmpty(movementScriptName))
        {
            MonoBehaviour movementScript = player.GetComponent(movementScriptName) as MonoBehaviour;
            if (movementScript != null)
            {
                movementScript.enabled = false; // Turns off the movement script so input is ignored
            }
        }
    }

    // Coroutine that builds a black screen overlay, fades its alpha from 0 to 1, and loads the next scene
    private IEnumerator FadeAndLoadScene()
    {
        isLoading = true; // Lock the trigger so it only runs once

        // 1. Create a temporary Canvas on top of everything (sortingOrder 999)
        GameObject fadeCanvasObj = new GameObject("FadeCanvas");
        Canvas canvas = fadeCanvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999; // Ensures the fade covers all other UI elements

        // 2. Create a full-screen Image inside that Canvas
        GameObject fadeImageObj = new GameObject("FadeImage");
        fadeImageObj.transform.SetParent(fadeCanvasObj.transform, false);
        Image fadeImage = fadeImageObj.AddComponent<Image>();
        fadeImage.raycastTarget = false; // Prevents the overlay from blocking anything

        // Stretch the Image to fill 100% of the screen width and height
        RectTransform rect = fadeImage.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero; // Bottom-left corner (0, 0)
        rect.anchorMax = Vector2.one;  // Top-right corner (1, 1)
        rect.offsetMin = Vector2.zero; // Zero padding on bottom-left
        rect.offsetMax = Vector2.zero; // Zero padding on top-right

        // Start completely transparent (alpha = 0)
        Color currentColor = fadeColor;
        currentColor.a = 0f;
        fadeImage.color = currentColor;

        // 3. Gradually increase alpha from 0 (clear) to 1 (solid) over 'fadeDuration' seconds
        float elapsedTime = 0f;
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.unscaledDeltaTime; // Uses unscaledDeltaTime so it works even if Time.timeScale changes
            currentColor.a = Mathf.Clamp01(elapsedTime / fadeDuration); // Calculates smooth 0-to-1 progress
            fadeImage.color = currentColor; // Applies the updated transparency to the screen
            yield return null; // Wait until the next frame before continuing the loop
        }

        // Ensure the screen is 100% solid at the end of the loop
        currentColor.a = 1f;
        fadeImage.color = currentColor;

        // 4. Load the next level now that the screen is completely black
        SceneManager.LoadScene(nextLevelSceneName);
    }
}
