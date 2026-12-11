
using UnityEngine;

public abstract class PlayerUnit : Unit
{
    protected override void Awake()
    {
        base.Awake();
        team = Team.Player;
    }

    // Player-specific behavior
    public virtual void OnPlayerSelected()
    {
        Debug.Log($"{name} selected by Player!");
    }
}
