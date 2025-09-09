using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoarPatrolState : BaseState
{
    public override void OnEnter(Enemy enemy)
    {
        currentEnemy = enemy;
        currentEnemy.currentSpeed = currentEnemy.patrolSpeed;
    }
    public override void LogicUpdate()
    {
        //ÇÐ»»×·»÷
        if (currentEnemy.FoundPlayer())
        {
            currentEnemy.SwitchState(EnemyState.Chase);
        }
        //×ªÉí
        Vector2 frontPos = new Vector2(currentEnemy.transform.position.x + currentEnemy.faceDir.x * 1.5f,
                           currentEnemy.transform.position.y - 0.5f);
        bool isFrontGround = Physics2D.OverlapCircle(frontPos, currentEnemy.physicCheck.checkScale, 
                             currentEnemy.physicCheck.groundLayer) && currentEnemy.physicCheck.isGround;
        bool isWall = (currentEnemy.physicCheck.isTouchLeftWall && currentEnemy.faceDir.x < 0) ||
                      (currentEnemy.physicCheck.isTouchRightWall && currentEnemy.faceDir.x > 0);
        if (!isFrontGround || isWall)
        {
            currentEnemy.isWait = true;
            currentEnemy.animator.SetBool("isWalk", false);
        }
        else
        {
            currentEnemy.animator.SetBool("isWalk", true);
        }
    }
    public override void PhysicUpdate()
    {
        
    }
    public override void OnExit()
    {
        currentEnemy.animator.SetBool("isWalk", false);
        Debug.Log("EXIT PATROL");
    }
}