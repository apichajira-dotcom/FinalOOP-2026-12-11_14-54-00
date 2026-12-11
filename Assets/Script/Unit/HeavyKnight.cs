
using UnityEngine;

public class HeavyKnight : MeleeUnit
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
