using UnityEngine;

[System.Serializable]
public abstract class BasePlayerState
{
    protected Player Controller;
    
    public virtual void Initialize(Player controller)
    {
        this.Controller = controller;
    }
    
    public abstract PlayerStates StateType { get; }
    public abstract void EnterState();
    public abstract void Update();
    public abstract void FixedUpdate();
    public abstract void ExitState();
}