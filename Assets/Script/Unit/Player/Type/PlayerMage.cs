
using UnityEngine;

public class PlayerEnemyMage : PlayerRangedUnit
{
    protected override void Awake()
    {
        base.Awake();

        maxHP = 60f;
        currentHP = maxHP;

        attackDamage = 40f;
        defense = 1f;
        moveSpeed = 1.2f;
        attackRange = 4f;
        detectionRange = 6f;
    }
}
