
using UnityEngine;

public abstract class Unit : CombatTarget
{
    [Header("Unit Stats")]
    [SerializeField] protected float attackDamage = 15f;
    [SerializeField] protected float defense = 5f;
    [SerializeField] protected float moveSpeed = 2f;
    [SerializeField] protected float attackRange = 1f;
    [SerializeField] protected float attackCooldown = 1f;

    [Header("Target Settings")]
    [SerializeField] protected float detectionRange = 5f;

    protected CombatTarget currentTarget;
    protected float nextAttackTime;

    protected virtual void Update()
    {
        FindTarget();

        if (currentTarget == null)
        {
            MoveForward();
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            currentTarget.transform.position
        );

        if (distance <= attackRange)
        {
            TryAttack();
        }
        else
        {
            MoveToTarget();
        }
    }

    protected virtual void FindTarget()
    {
        if (currentTarget != null)
        {
            if (!currentTarget.gameObject.activeInHierarchy ||
                currentTarget.team == team)
            {
                currentTarget = null;
            }
            else
            {
                return;
            }
        }

        CombatTarget[] targets =
            FindObjectsOfType<CombatTarget>();

        float closestDistance = detectionRange;

        foreach (CombatTarget target in targets)
        {
            if (target == this || target.team == team)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                target.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                currentTarget = target;
            }
        }
    }

    protected virtual void MoveForward()
    {
        float direction = team == Team.Player ? 1f : -1f;

        transform.Translate(
            Vector2.right * direction * moveSpeed * Time.deltaTime
        );
    }

    protected virtual void MoveToTarget()
    {
        Vector2 direction =
            (currentTarget.transform.position -
             transform.position).normalized;

        transform.position = Vector2.MoveTowards(
            transform.position,
            currentTarget.transform.position,
            moveSpeed * Time.deltaTime
        );
    }

    protected virtual void TryAttack()
    {
        if (Time.time < nextAttackTime)
            return;

        nextAttackTime = Time.time + attackCooldown;

        PerformAttack(currentTarget);
    }

    // ให้ Class ลูกกำหนดวิธีโจมตีเอง
    protected abstract void PerformAttack(CombatTarget target);

    public override float GetDefense()
    {
        return defense;
    }
}
