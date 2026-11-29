using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Screens")]
    public GameObject inGameScreen;
    public GameObject gameOverScreen;

    [Header("Game Over Text")]
    public TextMeshProUGUI killText;
    public TextMeshProUGUI coinsText;

    [Header("Settings")]
    public bool pauseOnDeath = true;

    [Header("Portal Settings")]
    public GameObject portalPrefab;
    public Vector3 portalSpawnPosition = Vector3.zero;
    public PortalIndicator portalIndicator; // Reference to UI arrow script

    [Header("Spawner Tracking")]
    public int spawnerCount = 0;

    [Header("Debug")]
    public bool enableDebugKeys = true;
    public bool showDebugLogs = true;

    public Key addSpawnerKey = Key.Equals;
    public Key removeSpawnerKey = Key.Minus;
    public Key gameOverKey = Key.G;

    private bool gameIsOver = false;
    private bool isLevelCompleting = false;

    private void Start()
    {
        Time.timeScale = 1f;

        ShowGameOverScreen(false);
        ShowInGameScreen(true);

        if (showDebugLogs == true)
        {
            Debug.Log("GameManager: Starting Spawners:" + spawnerCount);
        }
    }

    private void Update()
    {
        HandleDebugInput();
    }

    private void HandleDebugInput()
    {
        if (enableDebugKeys == false)
        {
            return;
        }

        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current[addSpawnerKey].wasPressedThisFrame)
        {
            AddSpawner();
        }

        if (Keyboard.current[removeSpawnerKey].wasPressedThisFrame)
        {
            RemoveSpawner();
        }

        if (Keyboard.current[gameOverKey].wasPressedThisFrame)
        {
            GameOver();
        }
    }

    public void GameOver()
    {
        if (gameIsOver)
        {
            return;
        }

        gameIsOver = true;

        ShowInGameScreen(false);
        ShowGameOverScreen(true);

        if (pauseOnDeath == true)
        {
            Time.timeScale = 0f;
        }

        if (showDebugLogs == true)
        {
            Debug.Log("GameManager: Game Over");
        }
    }

    public void ShowGameOverScreen(bool enabled)
    {
        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(enabled);
        }
    }

    public void ShowInGameScreen(bool enabled)
    {
        if (inGameScreen != null)
        {
            inGameScreen.SetActive(enabled);
        }
    }

    public void AddSpawner()
    {
        if (gameIsOver == true)
        {
            return;
        }

        spawnerCount += 1;

        if (showDebugLogs == true)
        {
            Debug.Log("GameManager: Current Spawners:" + spawnerCount);
        }
    }

    public void RemoveSpawner()
    {
        if (gameIsOver == true || isLevelCompleting == true)
        {
            return;
        }

        spawnerCount -= 1;

        if (spawnerCount < 0)
        {
            spawnerCount = 0;
        }

        if (showDebugLogs)
        {
            Debug.Log("GameManager: Spawners Remaining:" + spawnerCount);
        }

        // This adds a check each time a spawner dies,
        // If spawner count is 0 the portal to level 2 will spawn
        if (spawnerCount <= 0)
        {
            isLevelCompleting = true;
            SpawnPortal();
        }
    }

    // Function to spawn level 2 portal
    private void SpawnPortal()
    {
        if (portalPrefab != null)
        {
            // Store the newly created portal in a variable called 'spawnedPortal'
            GameObject spawnedPortal = Instantiate(portalPrefab, portalSpawnPosition, Quaternion.identity);

            // Tell the UI arrow to turn on and point at the spawned portal
            if (portalIndicator != null)
            {
                portalIndicator.ShowArrow(spawnedPortal.transform);
            }

            if (showDebugLogs)
            {
                Debug.Log("GameManager: All spawners destroyed! Portal spawned at " + portalSpawnPosition);
            }
        }
        else
        {
            Debug.LogWarning("GameManager: portalPrefab is not assigned!");
        }
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ReturnToStartMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}
