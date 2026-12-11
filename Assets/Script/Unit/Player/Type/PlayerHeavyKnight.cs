
using UnityEngine;

public class PlayerHeavyKnight : PlayerMeleeUnit
{
    protected override void Awake()
    {
        base.Awake();

        maxHP = 200f;
        currentHP = maxHP;

        attackDamage = 15f;
        defense = 15f;
        moveSpeed = 1f;
        attackRange = 1.2f;
    }
}
