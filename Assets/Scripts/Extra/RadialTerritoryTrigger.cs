using UnityEngine;

public class RadialTerritoryTrigger : MonoBehaviour
{
    [Header("Trigger Settings")]
    public bool triggerOnce = true;
    private bool hasTriggered = false;

    private EnemyChase[] groupEnemies;

    private void Awake()
    {
        // Automatically finds every EnemyChase script on children inside this territory
        groupEnemies = GetComponentsInChildren<EnemyChase>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (triggerOnce && hasTriggered) return;

            ActivateGroup();
            hasTriggered = true;
        }
    }

    private void ActivateGroup()
    {
        foreach (EnemyChase enemy in groupEnemies)
        {
            if (enemy != null)
            {
                enemy.enabled = true;
            }
        }
    }
}

