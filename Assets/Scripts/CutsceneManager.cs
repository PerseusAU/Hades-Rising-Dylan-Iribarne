using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;

[System.Serializable]
public class DialogueLine
{
    public string speakerName;
    [TextArea(2, 5)]
    public string text;
    public Sprite portrait;
    public Sprite background; // Leave blank to keep the current background
}

public class CutsceneManager : MonoBehaviour
{
    [Header("UI References")]
    public Image backgroundImage;
    public Image portraitImage;
    public TMP_Text nameText;
    public TMP_Text dialogueText;

    [Header("Story Content")]
    public DialogueLine[] lines;
    public string nextSceneName = "Level2";

    private int currentIndex = 0;

    private void Start()
    {
        ShowLine(0);
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        // Advance dialogue on Space, Enter, or Left Mouse Click
        if (Keyboard.current.spaceKey.wasPressedThisFrame ||
            Keyboard.current.enterKey.wasPressedThisFrame ||
            (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame))
        {
            NextLine();
        }
    }

    public void NextLine()
    {
        currentIndex++;

        if (currentIndex < lines.Length)
        {
            ShowLine(currentIndex);
        }
        else
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }

    private void ShowLine(int index)
    {
        DialogueLine line = lines[index];
        nameText.text = line.speakerName;
        dialogueText.text = line.text;

        if (line.portrait != null)
        {
            portraitImage.sprite = line.portrait;
            portraitImage.gameObject.SetActive(true);
        }
        else
        {
            portraitImage.gameObject.SetActive(false);
        }

        if (line.background != null)
        {
            backgroundImage.sprite = line.background;
        }
    }
}
