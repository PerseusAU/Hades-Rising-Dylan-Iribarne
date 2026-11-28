using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelPortal : MonoBehaviour
{
    [Header("Portal Settings")]
    public string nextLevelSceneName = "Level 2";
    public string playerTag = "Player";

    private bool isLoading = false;

    // Use OnTriggerEnter2D if your game is 2D
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isLoading) return;

        if (other.CompareTag(playerTag))
        {
            isLoading = true;
            SceneManager.LoadScene(nextLevelSceneName);
        }
    }

    // Use OnTriggerEnter instead if your game is 3D
    private void OnTriggerEnter(Collider other)
    {
        if (isLoading) return;

        if (other.CompareTag(playerTag))
        {
            isLoading = true;
            SceneManager.LoadScene(nextLevelSceneName);
        }
    }
}
