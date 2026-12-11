using UnityEngine;

public abstract class EnemyMeleeUnit : MeleeUnit
{
    protected override void Awake()
    {
        base.Awake();
        team = Team.Enemy;
    }
}