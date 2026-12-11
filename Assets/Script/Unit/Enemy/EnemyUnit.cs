
using UnityEngine;

public abstract class EnemyUnit : Unit
{
    protected override void Awake()
    {
        base.Awake();
        team = Team.Enemy;
    }

    protected virtual void MakeDecision()
    {
        Debug.Log($"{name} is controlled by AI");
    }
}
