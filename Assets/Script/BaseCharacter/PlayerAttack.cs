using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BaseCharacter))]
[RequireComponent(typeof(Animator))]
public class PlayerAttack : MonoBehaviour
{
    private BaseCharacter character;
    private Animator animator;
    
    [Header("Timing Persentase")]
    [Range(0f, 1f)]
    public float damageNormalizedTime = 0.3f; 

    private bool canAttack = true;

    void Awake()
    {
        character = GetComponent<BaseCharacter>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && canAttack && character.currentState != PlayerState.Attack)
        {
            StartCoroutine(AttackRoutine());
        }
    }

    IEnumerator AttackRoutine()
    {
        canAttack = false;
        character.currentState = PlayerState.Attack;
        character.activeSpeed = 0f; 

        animator.Play("Attack", 0, 0f);
        yield return new WaitForEndOfFrame();

        float animationLength = animator.GetCurrentAnimatorStateInfo(0).length;
        float delayBeforeDamage = animationLength * damageNormalizedTime;

        yield return new WaitForSeconds(delayBeforeDamage);

        // Akses data dimodifikasi menggunakan 'character.' ➔
        Vector3 attackPosition = transform.position + (Vector3)(character.facingDirection * character.attackRange);
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPosition, character.attackRadius, character.enemyLayer);

        foreach (Collider2D enemy in hitEnemies)
        {
            Debug.Log($"<color=red>[HIT]</color> Hantaman mengenai: <b>{enemy.name}</b> dengan damage <b>{character.attackDamage}</b>!");
        }

        float remainingTime = animationLength - delayBeforeDamage;
        if (remainingTime > 0f)
        {
            yield return new WaitForSeconds(remainingTime);
        }

        character.currentState = PlayerState.Idle;
        canAttack = true;
    }

    void OnDrawGizmosSelected()
    {
        if (character == null) character = GetComponent<BaseCharacter>();
        if (character == null) return;

        Gizmos.color = Color.red;
        // Akses data di Gizmos juga disesuaikan ➔
        Vector3 attackPosition = transform.position + (Vector3)(character.facingDirection * character.attackRange);
        Gizmos.DrawWireSphere(attackPosition, character.attackRadius);
    }
}