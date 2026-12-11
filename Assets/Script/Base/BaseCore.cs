
using UnityEngine;

public class BaseCore : CombatTarget
{
    protected override void Awake()
    {
        base.Awake();
        maxHP = 500f;
        currentHP = maxHP;
    }

    protected override void Die()
    {
        Debug.Log(team + " Base has been destroyed!");

        base.Die();
    }
}
