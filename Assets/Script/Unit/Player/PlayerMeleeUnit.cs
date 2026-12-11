using UnityEngine;

public abstract class PlayerMeleeUnit : MeleeUnit
{
    protected override void Awake()
    {
        base.Awake();
        team = Team.Player;
    }
}