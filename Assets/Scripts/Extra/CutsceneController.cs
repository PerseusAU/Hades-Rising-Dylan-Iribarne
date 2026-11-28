using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;

public class CutsceneController : MonoBehaviour
{
    [Header("Cutscene Content")]
    public CutsceneData currentCutscene;
    public string nextSceneName;

    [Header("Input")]
    public InputActionReference advanceAction;

    [Header("UI References")]
    public Image backgroundDisplay;
    public TMP_Text dialogueText;
    public float typingSpeed = 0.03f;

    private int currentLineIndex = 0;
    private bool isTyping = false;
    private Coroutine typingCoroutine;

    void OnEnable()
    {
        if (advanceAction != null)
        {
            advanceAction.action.Enable();
            advanceAction.action.performed += OnAdvancePerformed;
        }
    }

    void OnDisable()
    {
        if (advanceAction != null)
        {
            advanceAction.action.performed -= OnAdvancePerformed;
            advanceAction.action.Disable();
        }
    }

    void Start()
    {
        if (currentCutscene != null)
        {
            StartCutscene(currentCutscene);
        }
    }

    private void OnAdvancePerformed(InputAction.CallbackContext context)
    {
        HandleInput();
    }

    public void StartCutscene(CutsceneData data)
    {
        currentCutscene = data;
        currentLineIndex = 0;
        DisplayLine();
    }

    private void HandleInput()
    {
        if (isTyping)
        {
            StopCoroutine(typingCoroutine);
            dialogueText.text = currentCutscene.steps[currentLineIndex].dialogueLine;
            isTyping = false;
            return;
        }

        currentLineIndex++;

        if (currentLineIndex < currentCutscene.steps.Length)
        {
            DisplayLine();
        }
        else
        {
            EndCutscene();
        }
    }

    private void DisplayLine()
    {
        CutsceneStep currentStep = currentCutscene.steps[currentLineIndex];

        // Only update the background if a new sprite was provided for this line
        if (currentStep.backgroundImage != null)
        {
            backgroundDisplay.sprite = currentStep.backgroundImage;
        }

        typingCoroutine = StartCoroutine(TypeText(currentStep.dialogueLine));
    }

    private IEnumerator TypeText(string line)
    {
        isTyping = true;
        dialogueText.text = "";

        foreach (char letter in line.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }

    private void EndCutscene()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
