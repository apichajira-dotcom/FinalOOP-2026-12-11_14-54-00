
using UnityEngine;

public abstract class RangedUnit : Unit
{
    protected override void PerformAttack(CombatTarget target)
    {
        float finalDamage = Mathf.Max(
            1f,
            attackDamage - targetDefense(target)
        );

        target.TakeDamage(finalDamage);


        Debug.Log($"{name} performs ranged attack!");
    }

    private float targetDefense(CombatTarget target)
    {
        if (target is Unit unit)
            return unit.GetDefense();

        return target.GetDefense();
    }
}
