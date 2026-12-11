
using UnityEngine;

public class PlayerSwordsman : PlayerMeleeUnit
{
    protected override void Awake()
    {
        base.Awake();

        maxHP = 100f;
        currentHP = maxHP;

        attackDamage = 20f;
        defense = 5f;
        moveSpeed = 2.5f;
        attackRange = 1.2f;
    }
}
