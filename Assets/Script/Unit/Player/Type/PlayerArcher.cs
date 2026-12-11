
using UnityEngine;

public class PlayerEnemyArcher : PlayerRangedUnit
{
    protected override void Awake()
    {
        base.Awake();

        maxHP = 70f;
        currentHP = maxHP;

        attackDamage = 25f;
        defense = 2f;
        moveSpeed = 1.5f;
        attackRange = 5f;
        detectionRange = 7f;
    }
}
