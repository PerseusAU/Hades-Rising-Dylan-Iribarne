using UnityEngine; 
// Imports core Unity features like Sprite and ScriptableObject


[System.Serializable]
// Makes this class show up in the Unity Inspector
// so you can fill out its fields
public class CutsceneStep
    // Defines a single "slide" or moment in a cutscene
{
    public string speakerName; 
    // Stores the name of whoever is talking during this step
    public Sprite portraitImage; 
    // Stores the character's portrait image for this step

    
    [TextArea(3, 6)]
    // Turns the string box in the Unity Inspector into a larger multi-line
    // text box (3 to 6 lines tall)
    public string dialogueLine;
    // Stores the actual dialogue text to be typed out
    public Sprite backgroundImage; 
    // Stores the background image
    // (leave empty in Inspector to keep the previous one)
}


[CreateAssetMenu(fileName = "NewCutscene", menuName = "Dialogue/Cutscene Data")]
// Adds a custom option to Unity's right-click "Create" menu
// so you can make cutscene asset files
public class CutsceneData : ScriptableObject 
    // ScriptableObject lets this hold data in your
    // project folders rather than on a GameObject
{
    public CutsceneStep[] steps; 
    // An array holding all the individual steps
    // of this cutscene in order
}
