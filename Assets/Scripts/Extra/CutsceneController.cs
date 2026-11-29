using System.Collections; // Needed for IEnumerator and Coroutines (used for the typewriter timer)
using UnityEngine; // Imports core Unity engine classes (MonoBehaviour, GameObject, WaitForSeconds, etc.)
using UnityEngine.UI; // Needed to control UI elements like Image
using UnityEngine.SceneManagement; // Needed to load the next scene when the cutscene finishes
using UnityEngine.InputSystem; // Needed to read button presses from Unity's newer Input System package
using TMPro; // Needed to control TextMeshPro text components (TMP_Text)

public class CutsceneController : MonoBehaviour // MonoBehaviour allows this script to be attached to a GameObject in a scene
{
    [Header("Cutscene Content")] // Adds a bold title header in the Unity Inspector for organization
    public CutsceneData currentCutscene; // Slot to drag and drop the CutsceneData asset you want to play
    public string nextSceneName; // The exact name of the scene to load after the last line finishes

    [Header("Input")] // Adds a header for input settings
    public InputActionReference advanceAction; // Reference to the button/key action (e.g., Space or Click) that advances dialogue

    [Header("UI References")] // Adds a header for UI slots
    public Image backgroundDisplay; // Slot for the UI Image that displays the background art
    public Image portraitDisplay; // Slot for the UI Image that displays the speaking character's face
    public TMP_Text speakerNameText; // Slot for the TextMeshPro object that displays the speaker's name
    public TMP_Text dialogueText; // Slot for the TextMeshPro object where the dialogue gets typed out
    public float typingSpeed = 0.03f; // Time delay (in seconds) between each letter appearing

    private int currentLineIndex = 0; // Tracks which step in the cutscene array we are currently on (starts at 0)
    private bool isTyping = false; // Tracks whether letters are currently being typed out one by one
    private Coroutine typingCoroutine; // Stores a reference to the active typing timer so we can stop it early if needed

    void OnEnable() // Runs automatically whenever this GameObject becomes active in the scene
    {
        if (advanceAction != null) // Checks that an input action was actually assigned in the Inspector
        {
            advanceAction.action.Enable(); // Turns on listening for this input button
            advanceAction.action.performed += OnAdvancePerformed; // Subscribes our OnAdvancePerformed method to run when the button is pressed
        }
    }

    void OnDisable() // Runs automatically whenever this GameObject is disabled or destroyed
    {
        if (advanceAction != null) // Checks that an input action exists
        {
            advanceAction.action.performed -= OnAdvancePerformed; // Unsubscribes our method to prevent memory leaks or errors
            advanceAction.action.Disable(); // Turns off listening for this input button
        }
    }

    void Start() // Runs once on the very first frame when the scene starts
    {
        if (currentCutscene != null) // Checks if a cutscene asset was assigned in the Inspector
        {
            StartCutscene(currentCutscene); // Starts playing that cutscene immediately
        }
    }

    // Automatically called by the Input System when the advance button is pressed
    private void OnAdvancePerformed(InputAction.CallbackContext context)
    {
        HandleInput(); // Calls our main logic for advancing or skipping text
    }

    public void StartCutscene(CutsceneData data) // Public method so other scripts can also trigger a cutscene
    {
        currentCutscene = data; // Sets the active cutscene data to the one passed in
        currentLineIndex = 0; // Resets progress back to the very first step (index 0)
        DisplayLine(); // Shows the first step on screen
    }

    private void HandleInput() // Decides what happens when the player presses the advance button
    {
        if (isTyping) // If the typewriter effect is still in the middle of typing out the sentence...
        {
            StopCoroutine(typingCoroutine); // Immediately halts the letter-by-letter timer
            dialogueText.text = currentCutscene.steps[currentLineIndex].dialogueLine; // Instantly displays the full line of text
            isTyping = false; // Marks typing as finished
            return; // Exits the method early so we don't skip to the next slide yet
        }

        currentLineIndex++; // Moves forward to the next step index (e.g., from 0 to 1)

        if (currentLineIndex < currentCutscene.steps.Length) // Checks if there are still more steps left in the array
        {
            DisplayLine(); // Displays the new step
        }
        else // If we have gone past the last step in the array...
        {
            EndCutscene(); // Finishes the cutscene and loads the next scene
        }
    }

    private void DisplayLine() // Updates all visuals and starts typing for the current step
    {
        CutsceneStep currentStep = currentCutscene.steps[currentLineIndex]; // Grabs the data for the current step

        if (currentStep.backgroundImage != null) // Only changes the background if a new image was provided for this step
        {
            backgroundDisplay.sprite = currentStep.backgroundImage; // Swaps the UI background sprite
        }

        if (speakerNameText != null) // Checks that the speaker name UI slot was assigned
        {
            speakerNameText.text = currentStep.speakerName; // Updates the UI text with the current speaker's name
        }

        if (portraitDisplay != null) // Checks that the portrait UI slot was assigned
        {
            if (currentStep.portraitImage != null) // If this step has a portrait image assigned...
            {
                portraitDisplay.sprite = currentStep.portraitImage; // Sets the portrait UI image to that character's sprite
                portraitDisplay.gameObject.SetActive(true); // Makes sure the portrait UI object is visible
            }
            else // If no portrait image was provided for this step (e.g., for narration)...
            {
                portraitDisplay.gameObject.SetActive(false); // Hides the portrait UI object
            }
        }

        // Starts the TypeText timer routine and saves a reference to it in typingCoroutine
        typingCoroutine = StartCoroutine(TypeText(currentStep.dialogueLine));
    }

    private IEnumerator TypeText(string line) // A Coroutine that types out a string one character at a time
    {
        isTyping = true; // Flags that typing is currently happening
        dialogueText.text = ""; // Clears any old text from the dialogue box

        foreach (char letter in line.ToCharArray()) // Breaks the sentence into individual characters and loops through each one
        {
            dialogueText.text += letter; // Adds the single letter onto the end of the visible UI text
            yield return new WaitForSeconds(typingSpeed); // Pauses the loop for 'typingSpeed' seconds before adding the next letter
        }

        isTyping = false; // Flags that the entire sentence has finished typing
    }

    private void EndCutscene() // Handles what happens after the final line is finished
    {
        if (!string.IsNullOrEmpty(nextSceneName)) // Checks that a scene name was actually typed into the Inspector
        {
            SceneManager.LoadScene(nextSceneName); // Loads the specified Unity scene
        }
    }
}
