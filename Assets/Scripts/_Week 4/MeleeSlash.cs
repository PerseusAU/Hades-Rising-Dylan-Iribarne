using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class MeleeSlash : MonoBehaviour
{
    // Complete each section marked TODO.

    [Header("Slash Settings")]
    public float lifetime = 0.25f;
    public int damage = 5;

    [Header("Debug")]
    public bool showDebugLogs = true;

    private void Awake()
    {
        // TODO: Get the Collider2D component from this GameObject.
        Collider2D col = GetComponent<Collider2D>();

        // TODO: Check that col is not null.
        // If it exists, set it to be a trigger.
        if (col != null)
        {
            col.isTrigger = true;
        }

    }

    private void Start()
    {
        Animator anim = GetComponentInChildren<Animator>();
        if (anim != null && anim.runtimeAnimatorController != null && anim.runtimeAnimatorController.animationClips.Length > 0)
        {
            anim.Update(0f); // Force Animator to evaluate on the first frame
            AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);
            float totalSpeed = stateInfo.speed * stateInfo.speedMultiplier;
            if (totalSpeed <= 0f) totalSpeed = 1f;

            lifetime = anim.runtimeAnimatorController.animationClips[0].length / totalSpeed;
        }

        Destroy(gameObject, lifetime);
    }



    public void Initialize(int damageAmount)
    {
        // TODO: Set damage to the damageAmount passed into this function.
        damage = damageAmount;

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // TODO: Try to get the EnemyHealth component from the object that entered the trigger.
        EnemyHealth enemy = other.GetComponent<EnemyHealth>();

        // TODO: Check that enemy is not null.
        if (enemy != null)
        {
            // TODO: Call the enemy's TakeDamage function and give it this slash's damage amount.
            enemy.TakeDamage(damage);

            // TODO: If debug logs are enabled, print the enemy hit and damage dealt.
            if (showDebugLogs == true)
            {
                Debug.Log("MeleeSlash hit!" + other.name + "took" + damage + "damage");
            }

        }
    }
}