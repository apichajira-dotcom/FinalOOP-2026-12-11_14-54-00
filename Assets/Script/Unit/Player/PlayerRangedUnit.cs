using UnityEngine;

public abstract class PlayerRangedUnit : RangedUnit
{
    protected override void Awake()
    {
        base.Awake();
        team = Team.Player;
    }
}