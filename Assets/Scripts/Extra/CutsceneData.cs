using UnityEngine;

[System.Serializable]
public class CutsceneStep
{
    [TextArea(3, 6)]
    public string dialogueLine;
    public Sprite backgroundImage; // Leave empty to keep the previous image
}

[CreateAssetMenu(fileName = "NewCutscene", menuName = "Dialogue/Cutscene Data")]
public class CutsceneData : ScriptableObject
{
    public CutsceneStep[] steps;
}
