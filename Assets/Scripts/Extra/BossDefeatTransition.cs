using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BossDefeatTransition : MonoBehaviour
{
    public string nextSceneName = "Cutscene 5";
    public float delayBeforeFade = 1.5f;
    public float fadeDuration = 1.5f;
    public Color fadeColor = Color.black;

    private bool isTransitioning = false;

    public void TriggerVictoryTransition()
    {
        if (isTransitioning) return;
        isTransitioning = true;
        StartCoroutine(FadeAndLoadRoutine());
    }

    private IEnumerator FadeAndLoadRoutine()
    {
        yield return new WaitForSeconds(delayBeforeFade);

        // Create a full-screen UI fade overlay automatically
        GameObject canvasObj = new GameObject("VictoryFadeCanvas");
        Canvas canvas = canvasObj.AddComponent(typeof(Canvas)) as Canvas;
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

        GameObject imageObj = new GameObject("FadePanel");
        imageObj.transform.SetParent(canvasObj.transform, false);

        Image fadeImage = imageObj.AddComponent(typeof(Image)) as Image;
        fadeImage.color = new Color(fadeColor.r, fadeColor.g, fadeColor.b, 0f);
        fadeImage.raycastTarget = false;

        RectTransform rect = fadeImage.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        float elapsed = 0f;
        while (elapsed != fadeDuration)
        {
            elapsed = Mathf.Min(elapsed + Time.unscaledDeltaTime, fadeDuration);
            float alpha = elapsed / fadeDuration;
            fadeImage.color = new Color(fadeColor.r, fadeColor.g, fadeColor.b, alpha);
            yield return null;
        }

        SceneManager.LoadScene(nextSceneName);
    }
}
