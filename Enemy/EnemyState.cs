using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class EnemyState
{
    protected EnemyStateMachine stateMachine;

    protected Enemy enemyBase;
    Enemy_Skeleton skeleton;

    protected Rigidbody rb;

    protected bool triggerCalled;

    private string animBoolName;

    protected float stateTimer;

    protected float distanceToPlayer;

    public EnemyState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Skeleton _enemy)
    {
        this.stateMachine = stateMachine;
        this.enemyBase = enemyBase;
        //this.triggerCalled = triggerCalled;
        this.animBoolName = animBoolName;
        this.skeleton = _enemy;
    }

    public virtual void Enter()
    {
        triggerCalled = false;
        rb = enemyBase.Rigid;
        enemyBase.Anim.SetBool(animBoolName, true);
    }

    public virtual void Exit()
    {
        //Debug.Log("Setting " + animBoolName + " to false");
        enemyBase.Anim.SetBool(animBoolName, false);
        enemyBase.AssignLastAnimName(animBoolName);
    }

    public virtual void Update()
    {
        stateTimer -= Time.deltaTime;
    }

    public virtual void AnimationFinishTrigger()
    {
        triggerCalled = true;
    }
}
