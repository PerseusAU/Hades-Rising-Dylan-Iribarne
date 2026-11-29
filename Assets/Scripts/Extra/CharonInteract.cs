using System.Collections; // Needed for IEnumerator and Coroutines (used for the fade timer)
using UnityEngine; // Imports core Unity engine classes
using UnityEngine.UI; // Needed to create and fade the full-screen black UI Image
using UnityEngine.SceneManagement; // Needed to load Cutscene 4
using UnityEngine.InputSystem; // Needed to detect when the E key is pressed

public class CharonInteract : MonoBehaviour
{
    [Header("Cutscene Settings")]
    public string cutsceneSceneName = "Cutscene 4"; // Exact name of the scene to load
    public string playerTag = "Player"; // Tag used to identify the player object

    [Header("Prompt Settings")]
    public GameObject eKeyPrompt; // Drag your 'E' icon GameObject above Charon's head into this slot
    public Key interactKey = Key.E; // Key the player presses to interact (defaults to E)

    [Header("Player Freeze Settings")]
    public bool freezePlayerOnInteract = true; // Toggle whether the player freezes when interacting
    public string movementScriptName = "PlayerMovement"; // Exact class name of your player's movement script

    [Header("Fade Settings")]
    public float fadeDuration = 1.0f; // How many seconds the fade-to-black takes
    public Color fadeColor = Color.black; // Color of the screen fade

    private bool playerInRange = false; // Tracks whether the player is currently standing near Charon
    private bool isTransitioning = false; // Prevents triggering the transition more than once
    private GameObject playerObject; // Stores a reference to the player so we can freeze them

    private void Start()
    {
        // Hide the 'E' key icon at the start of the level until the player walks close
        if (eKeyPrompt != null)
        {
            eKeyPrompt.SetActive(false);
        }
    }

    private void Update()
    {
        // Do nothing if already fading or if the player is not close enough
        if (isTransitioning || !playerInRange) return;

        // Check if a keyboard is connected and the E key was pressed on this frame
        if (Keyboard.current != null && Keyboard.current[interactKey].wasPressedThisFrame)
        {
            // Hide the 'E' prompt immediately once interacted with
            if (eKeyPrompt != null)
            {
                eKeyPrompt.SetActive(false);
            }

            // Freeze the player if enabled
            if (freezePlayerOnInteract && playerObject != null)
            {
                FreezePlayer(playerObject);
            }

            // Start the smooth fade into Cutscene 4
            StartCoroutine(FadeAndLoadScene());
        }
    }

    // Runs when the player enters Charon's 2D trigger zone
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            playerInRange = true; // Mark player as close enough to interact
            playerObject = other.gameObject; // Save reference to the player

            if (eKeyPrompt != null && !isTransitioning)
            {
                eKeyPrompt.SetActive(true); // Show the 'E' icon above Charon's head
            }
        }
    }

    // Runs when the player walks away from Charon's 2D trigger zone
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            playerInRange = false; // Player is no longer in range
            playerObject = null; // Clear the player reference

            if (eKeyPrompt != null)
            {
                eKeyPrompt.SetActive(false); // Hide the 'E' icon again
            }
        }
    }

    // Freezes physics velocity and disables the player's movement script
    private void FreezePlayer(GameObject player)
    {
        Rigidbody2D rb2D = player.GetComponent<Rigidbody2D>();
        if (rb2D != null)
        {
            rb2D.linearVelocity = Vector2.zero; // Stops 2D movement immediately (use 'rb2D.velocity' if on Unity 2022 or older)
            rb2D.simulated = false; // Freezes 2D physics simulation
        }

        if (!string.IsNullOrEmpty(movementScriptName))
        {
            MonoBehaviour movementScript = player.GetComponent(movementScriptName) as MonoBehaviour;
            if (movementScript != null)
            {
                movementScript.enabled = false; // Disables player input/movement script
            }
        }
    }

    // Builds a full-screen black overlay, fades alpha from 0 to 1, and loads Cutscene 4
    private IEnumerator FadeAndLoadScene()
    {
        isTransitioning = true; // Lock interaction so it only triggers once

        // 1. Create a temporary Canvas on top of everything
        GameObject fadeCanvasObj = new GameObject("FadeCanvas");
        Canvas canvas = fadeCanvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

        // 2. Create a full-screen Image inside that Canvas
        GameObject fadeImageObj = new GameObject("FadeImage");
        fadeImageObj.transform.SetParent(fadeCanvasObj.transform, false);
        Image fadeImage = fadeImageObj.AddComponent<Image>();
        fadeImage.raycastTarget = false;

        // Stretch the Image across 100% of the screen
        RectTransform rect = fadeImage.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Color currentColor = fadeColor;
        currentColor.a = 0f;
        fadeImage.color = currentColor;

        // 3. Gradually fade to solid over 'fadeDuration' seconds
        float elapsedTime = 0f;
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.unscaledDeltaTime;
            currentColor.a = Mathf.Clamp01(elapsedTime / fadeDuration);
            fadeImage.color = currentColor;
            yield return null;
        }

        currentColor.a = 1f;
        fadeImage.color = currentColor;

        // 4. Load Cutscene 4
        SceneManager.LoadScene(cutsceneSceneName);
    }
}
