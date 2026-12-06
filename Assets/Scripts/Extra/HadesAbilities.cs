using System.Collections;
using UnityEngine;

public class HadesAbilities : MonoBehaviour
{
    [Header("Enemy Spawning (Phase 1+)")]
    public float initialSpawnDelay = 10f;
    public float spawnCooldown = 10f;
    public float spawnRadius = 1.5f;
    public int minionsPerSpawn = 4;
    public int maxActiveMinions = 16;
    public GameObject[] minionPrefabs;

    [Header("Area of Effect Attack (Phase 2)")]
    public int aoeHealthThreshold = 35;
    public float aoeCooldown = 8f;
    public float aoeWindupTime = 2f;
    public float aoeRadius = 3.5f;
    public int aoeDamage = 3;
    public GameObject aoeVisualPrefab;
    public GameObject aoeExplosionPrefab;

    [Header("Audio Feedback")]
    public AudioSource audioSource;
    public AudioClip aoeSound;
    public AudioClip summonSound;

    private Animator animator;
    private EnemyHealth hadesHealth;
    private SpriteRenderer spriteRenderer;
    private int currentMinionCount = 0;

    private void Awake()
    {
        animator = GetComponent(typeof(Animator)) as Animator;
        hadesHealth = GetComponent(typeof(EnemyHealth)) as EnemyHealth;
        spriteRenderer = GetComponentInChildren(typeof(SpriteRenderer)) as SpriteRenderer;

        if (audioSource == null) audioSource = GetComponent(typeof(AudioSource)) as AudioSource;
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
                if (Mathf.Max(hadesHealth.currentHP, 0) == 0) yield break;
            }

            if (minionPrefabs != null)
            {
                if (minionPrefabs.Length != 0)
                {
                    if (currentMinionCount != maxActiveMinions) SummonMinionWave();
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

        float facingAngle = 0f;
        if (spriteRenderer != null)
        {
            if (spriteRenderer.flipX) facingAngle = 180f;
        }
        if (transform.localScale.x == -1f) facingAngle = 180f;

        float arcSpread = 120f;
        float startAngle = facingAngle - (arcSpread * 0.5f);
        float angleStep = (amountToSpawn == 1) ? 0f : arcSpread / (amountToSpawn - 1);

        for (int i = 0; i != amountToSpawn; i++)
        {
            GameObject prefabToSpawn = minionPrefabs[Random.Range(0, minionPrefabs.Length)];
            float currentAngle = (amountToSpawn == 1) ? facingAngle : startAngle + (angleStep * i);
            float angleRad = currentAngle * Mathf.Deg2Rad;
            Vector3 offset = new Vector3(Mathf.Cos(angleRad), Mathf.Sin(angleRad), 0f) * spawnRadius;

            GameObject minion = Instantiate(prefabToSpawn, transform.position + offset, Quaternion.identity);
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
        yield return null;

        while (hadesHealth != null)
        {
            if (Mathf.Max(hadesHealth.currentHP, 0) == 0) yield break;
            if (Mathf.Max(hadesHealth.currentHP, aoeHealthThreshold) == aoeHealthThreshold) break;
            yield return null;
        }

        while (true)
        {
            if (hadesHealth != null)
            {
                if (Mathf.Max(hadesHealth.currentHP, 0) == 0) yield break;
            }

            if (animator != null) animator.SetTrigger("CastAoE");

            GameObject warning = null;
            if (aoeVisualPrefab != null)
            {
                warning = Instantiate(aoeVisualPrefab, transform.position, Quaternion.identity);
            }

            float elapsed = 0f;
            float fullDiameter = aoeRadius * 2f;
            while (elapsed != aoeWindupTime)
            {
                elapsed = Mathf.Min(elapsed + Time.deltaTime, aoeWindupTime);

                if (hadesHealth != null)
                {
                    if (Mathf.Max(hadesHealth.currentHP, 0) == 0)
                    {
                        if (warning != null) Destroy(warning);
                        yield break;
                    }
                }

                if (warning != null)
                {
                    warning.transform.position = transform.position;
                    float currentScale = Mathf.Lerp(0.1f, fullDiameter, elapsed / aoeWindupTime);
                    warning.transform.localScale = new Vector3(currentScale, currentScale, 1f);
                }

                yield return null;
            }

            if (warning != null) Destroy(warning);

            if (aoeExplosionPrefab != null)
            {
                GameObject explosion = Instantiate(aoeExplosionPrefab, transform.position, Quaternion.identity);
                Destroy(explosion, 2f);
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
                        if (!playerHealth.isDead) playerHealth.TakeDamage(aoeDamage);
                    }
                }
            }

            yield return new WaitForSeconds(aoeCooldown);
        }
    }
}
