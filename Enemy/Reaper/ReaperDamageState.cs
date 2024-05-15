using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReaperDamageState : EnemyState
{
    Enemy_Reaper reaper;
    public ReaperDamageState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Reaper _reaper) : base(stateMachine, enemyBase, animBoolName)
    {
        reaper = _reaper;
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
}
