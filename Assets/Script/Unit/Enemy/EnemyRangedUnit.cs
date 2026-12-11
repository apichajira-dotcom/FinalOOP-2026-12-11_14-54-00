using UnityEngine;

public abstract class EnemyRangedUnit : RangedUnit
{
    protected override void Awake()
    {
        base.Awake();
        team = Team.Enemy;
    }
}