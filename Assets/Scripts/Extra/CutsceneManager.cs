using UnityEngine; // Imports core Unity engine classes
using UnityEngine.UI; // Needed to control UI Image components
using UnityEngine.SceneManagement; // Needed to switch scenes at the end of the cutscene
using UnityEngine.InputSystem; // Needed to detect direct keyboard and mouse presses
using TMPro; // Needed to control TextMeshPro text components

[System.Serializable] // Allows this custom class to appear and be edited inside the Unity Inspector
public class DialogueLine // Holds all data for a single line of dialogue
{
    public string speakerName; // Name of the character speaking
    [TextArea(2, 5)] // Makes the text field in the Inspector a multi-line box (2 to 5 lines tall)
    public string text; // The dialogue text to show
    public Sprite portrait; // The character's portrait sprite
    public Sprite background; // Background sprite (leave blank in Inspector to keep the previous background)
}

public class CutsceneManager : MonoBehaviour // Attached to a GameObject in the scene to run the cutscene
{
    [Header("UI References")] // Organizes UI slots under a header in the Inspector
    public Image backgroundImage; // UI Image component for the background
    public Image portraitImage; // UI Image component for the character portrait
    public TMP_Text nameText; // TextMeshPro component for the speaker's name
    public TMP_Text dialogueText; // TextMeshPro component for the dialogue text

    [Header("Story Content")] // Organizes story data under a header in the Inspector
    public DialogueLine[] lines; // Array holding all dialogue lines directly inside this component
    public string nextSceneName = "Level2"; // Name of the scene to load when finished (defaults to "Level2")

    private int currentIndex = 0; // Tracks which line in the 'lines' array is currently active

    private void Start() // Runs once when the scene starts
    {
        ShowLine(0); // Immediately displays the very first line (index 0)
    }

    private void Update() // Runs every single frame while the scene is active
    {
        if (Keyboard.current == null) return; // Safety check: stops here if no keyboard is connected

        // Checks if Spacebar, Enter, OR Left Mouse Button was just pressed down on this exact frame
        if (Keyboard.current.spaceKey.wasPressedThisFrame ||
            Keyboard.current.enterKey.wasPressedThisFrame ||
            (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame))
        {
            NextLine(); // Advances to the next line of dialogue
        }
    }

    public void NextLine() // Moves forward in the dialogue list
    {
        currentIndex++; // Increases the index counter by 1

        if (currentIndex < lines.Length) // Checks if the new index is still within the bounds of the array
        {
            ShowLine(currentIndex); // Displays the next line
        }
        else // If we have run out of lines...
        {
            SceneManager.LoadScene(nextSceneName); // Loads the next scene
        }
    }

    private void ShowLine(int index) // Updates all UI elements using the data at the given array index
    {
        DialogueLine line = lines[index]; // Fetches the DialogueLine data at 'index'
        nameText.text = line.speakerName; // Sets the name text immediately
        dialogueText.text = line.text; // Sets the full dialogue text immediately (no typewriter effect)

        if (line.portrait != null) // Checks if a portrait sprite was provided for this line
        {
            portraitImage.sprite = line.portrait; // Assigns the sprite to the portrait UI Image
            portraitImage.gameObject.SetActive(true); // Ensures the portrait UI Image is visible
        }
        else // If no portrait sprite was provided...
        {
            portraitImage.gameObject.SetActive(false); // Hides the portrait UI Image
        }

        if (line.background != null) // Checks if a new background sprite was provided
        {
            backgroundImage.sprite = line.background; // Replaces the background sprite
        }
    }
}
