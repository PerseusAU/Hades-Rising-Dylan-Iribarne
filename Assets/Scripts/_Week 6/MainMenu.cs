using UnityEngine; // Imports core Unity engine features
using UnityEngine.SceneManagement; // Needed to switch between scenes

public class MainMenu : MonoBehaviour // Attached to an object in your Main Menu scene
{
    [Header("Scene")] // Adds a bold header in the Unity Inspector
    public string firstSceneName = "Cutscene 1"; // Stores the scene name so you can edit it in the Inspector

    // Hook this function up to the Play UI Button.
    public void LoadScene() // Public method that your Start/Play button will call
    {
        SceneManager.LoadScene(firstSceneName); // Uses the variable above instead of hardcoded text
    }

    // Hook this function up to the Quit UI Button.
    public void QuitGame() // Public method that your Quit button will call
    {
        Application.Quit(); // Closes the built game (note: this does not stop Play Mode inside the Unity Editor)
    }
}
