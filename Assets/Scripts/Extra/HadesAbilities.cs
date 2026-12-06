using System.Collections;
using UnityEngine;

public class HadesAbilities : MonoBehaviour
{
    [Header("Enemy Spawning (Phase 1+)")]
    public float initialSpawnDelay = 10f;
    public float spawnCooldown = 10f;
    public float spawnRadius = 1.5f;
    public int minionsPerSpawn = 4;
    public int maxActiveMinions = 12;
    public GameObject[] minionPrefabs;

    [Header("Area of Effect Attack (Phase 2)")]
    public int aoeHealthThreshold = 35;
    public float aoeCooldown = 6f;
    public float aoeWindupTime = 1f;
    public float aoeRadius = 3.5f;
    public int aoeDamage = 2;
    public GameObject aoeVisualPrefab;

    [Header("Audio Feedback")]
    public AudioSource audioSource;
    public AudioClip aoeSound;
    public AudioClip summonSound;

    private Animator animator;
    private EnemyHealth hadesHealth;
    private int currentMinionCount = 0;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren(typeof(SpriteRenderer)) as SpriteRenderer;
        animator = GetComponent(typeof(Animator)) as Animator;
        hadesHealth = GetComponent(typeof(EnemyHealth)) as EnemyHealth;

        if (audioSource == null)
        {
            audioSource = GetComponent(typeof(AudioSource)) as AudioSource;
        }
    }

    private void Start()
    {
        StartCoroutine(SpawnMinionsRoutine());
        StartCoroutine(AoeAttackRoutine());
    }

    private IEnumerator SpawnMinionsRoutine()
    {
        yield return new WaitForSeconds(initialSpawnDelay);

        while (true)
        {
            if (hadesHealth != null)
            {
                if (hadesHealth.currentHP == 0) yield break;
            }

            if (minionPrefabs != null)
            {
                if (minionPrefabs.Length != 0)
                {
                    if (currentMinionCount != maxActiveMinions)
                    {
                        SummonMinionWave();
                    }
                }
            }

            yield return new WaitForSeconds(spawnCooldown);
        }
    }

    private void SummonMinionWave()
    {
        int availableSlots = maxActiveMinions - currentMinionCount;
        int amountToSpawn = Mathf.Min(minionsPerSpawn, availableSlots);

        if (amountToSpawn == 0) return;

        if (animator != null) animator.SetTrigger("Summon");

        if (audioSource != null)
        {
            if (summonSound != null) audioSource.PlayOneShot(summonSound);
        }

        // Determine facing direction (assuming Hades faces right by default)
        float facingAngle = 0f;
        if (spriteRenderer != null)
        {
            if (spriteRenderer.flipX) facingAngle = 180f;
        }
        if (transform.localScale.x == -1f) facingAngle = 180f;

        // Spread minions across a 120-degree arc in front of Hades (-60 to +60 degrees)
        float arcSpread = 120f;
        float startAngle = facingAngle - (arcSpread * 0.5f);
        float angleStep = (amountToSpawn == 1) ? 0f : arcSpread / (amountToSpawn - 1);

        for (int i = 0; i != amountToSpawn; i++)
        {
            GameObject prefabToSpawn = minionPrefabs[Random.Range(0, minionPrefabs.Length)];

            float currentAngle = (amountToSpawn == 1) ? facingAngle : startAngle + (angleStep * i);
            float angleRad = currentAngle * Mathf.Deg2Rad;
            Vector3 offset = new Vector3(Mathf.Cos(angleRad), Mathf.Sin(angleRad), 0f) * spawnRadius;
            Vector3 spawnPos = transform.position + offset;

            GameObject minion = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
            currentMinionCount++;

            EnemyHealth minionHealth = minion.GetComponent(typeof(EnemyHealth)) as EnemyHealth;
            if (minionHealth != null)
            {
                minionHealth.onDie.AddListener(() => currentMinionCount = Mathf.Max(0, currentMinionCount - 1));
            }
        }
    }


    private IEnumerator AoeAttackRoutine()
    {
        while (hadesHealth != null)
        {
            if (hadesHealth.currentHP == 0) yield break;
            if (Mathf.Max(hadesHealth.currentHP, aoeHealthThreshold) == aoeHealthThreshold) break;
            yield return null;
        }

        while (true)
        {
            yield return new WaitForSeconds(aoeCooldown);

            if (hadesHealth != null)
            {
                if (hadesHealth.currentHP == 0) yield break;
            }

            if (animator != null) animator.SetTrigger("CastAoE");

            GameObject warning = null;
            if (aoeVisualPrefab != null)
            {
                warning = Instantiate(aoeVisualPrefab, transform.position, Quaternion.identity);
            }

            yield return new WaitForSeconds(aoeWindupTime);

            if (warning != null) Destroy(warning);

            if (hadesHealth != null)
            {
                if (hadesHealth.currentHP == 0) yield break;
            }

            if (audioSource != null)
            {
                if (aoeSound != null) audioSource.PlayOneShot(aoeSound);
            }

            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, aoeRadius);
            foreach (Collider2D hit in hits)
            {
                if (hit.CompareTag("Player"))
                {
                    PlayerHealth playerHealth = hit.GetComponent(typeof(PlayerHealth)) as PlayerHealth;
                    if (playerHealth != null)
                    {
                        if (!playerHealth.isDead)
                        {
                            playerHealth.TakeDamage(aoeDamage);
                        }
                    }
                }
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, aoeRadius);
    }
}
