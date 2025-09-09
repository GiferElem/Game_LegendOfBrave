using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoarChaseState : BaseState
{
    public override void OnEnter(Enemy enemy)
    {
        currentEnemy = enemy;
        Debug.Log("Chase");

        currentEnemy.currentSpeed = currentEnemy.chaseSpeed;
        currentEnemy.animator.SetBool("isRun",true);
    }
    public override void LogicUpdate()
    {
        if (currentEnemy.lostObjectTimer <= 0)
        {
            currentEnemy.SwitchState(EnemyState.Patrol);
        }
        //×ªÉí
        Vector2 frontPos = new Vector2(currentEnemy.transform.position.x + currentEnemy.faceDir.x * 1.5f,
                           currentEnemy.transform.position.y - 0.5f);
        bool isFrontGround = Physics2D.OverlapCircle(frontPos, currentEnemy.physicCheck.checkScale,
                             currentEnemy.physicCheck.groundLayer);
        bool isWall = (currentEnemy.physicCheck.isTouchLeftWall && currentEnemy.faceDir.x < 0) ||
                      (currentEnemy.physicCheck.isTouchRightWall && currentEnemy.faceDir.x > 0);
        if (!isFrontGround || isWall)
        {
            currentEnemy.transform.localScale = new Vector2(currentEnemy.faceDir.x, 1);
        }
    }

    public override void PhysicUpdate()
    {

    }
    public override void OnExit()
    {
        currentEnemy.animator.SetBool("isRun", false);
    }
}
