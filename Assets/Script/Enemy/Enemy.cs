using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    protected BaseState currentState;
    protected BaseState patrolState;
    protected BaseState chaseState;
    protected BaseState skillState;
    public Rigidbody2D rb2;

    [HideInInspector] public PhysicCheck physicCheck;
    [HideInInspector]public Animator animator;

    [Header("基本属性")]
    [HideInInspector]public float currentSpeed;
    public float patrolSpeed;
    public float chaseSpeed;
    public float hurtForce;
    public Vector3 faceDir;
    public Vector3 initialPos;
    public Transform attackTrans;

    [Header("计时器")]
    public float waitDuration;
    public float waitTimer;
    public float lostObjectDuration;
    public float lostObjectTimer;


    [Header("状态")]
    public bool isWait;
    public bool isHurt;
    public bool isDead;

    [Header("追击检测")]
    public Vector2 centerOffset;
    public Vector2 checkScale;
    public float checkDistance;
    public LayerMask attackLayer;

    protected virtual void Awake()
    {
        rb2 = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        physicCheck = GetComponent<PhysicCheck>();

        currentSpeed = patrolSpeed;
        initialPos = transform.position;
    }
    private void OnEnable()
    {
        currentState = patrolState;
        currentState.OnEnter(this);
    }
    private void Update()
    {
        faceDir = new Vector3(-transform.localScale.x, 0, 0);
        
        //状态机切换
        currentState.LogicUpdate();
        TimeCounter();
    }
    private void FixedUpdate()
    {
        //状态机切换
        currentState.PhysicUpdate();

        if(!isHurt && !isDead && !isWait){
            EnemyMove(); 
        }
    }
    private void OnDisable()
    {
        currentState.OnExit();
    }
    /// <summary>
    /// 敌人位移
    /// </summary>
    public virtual void EnemyMove()
    {
        rb2.velocity = new Vector2(faceDir.x * currentSpeed * Time.fixedDeltaTime, rb2.velocity.y);
    }
    private void EnemyTurn()
    {
        transform.localScale = new Vector3(faceDir.x, 1, 1);
    }
    public void EnemyStop()
    {
        rb2.velocity = new Vector2(0, rb2.velocity.y);
    }
    public void TimeCounter()
    {
        if (isWait)
        {
            //EnemyStop();
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0)
            {
                isWait = false;
                waitTimer = waitDuration;
                EnemyTurn();
            }
        }

        if (FoundPlayer())
        {
            lostObjectTimer = lostObjectDuration;
        }
        if (!FoundPlayer() && lostObjectTimer > 0)
        {
            lostObjectTimer -= Time.deltaTime;
            //if (lostObjectTimer <= 0)            暂时写BoarChaseState里,改这里就吧声明范围也改成private
            //{
            //    SwitchState(EnemyState.Patrol);
            //    lostObjectTimer = lostObjectDuration;
            //}
        }
    }
    public virtual bool FoundPlayer()
    {
        return Physics2D.BoxCast(transform.position+(Vector3)centerOffset, 
            checkScale,0,faceDir,checkDistance, attackLayer);
    }
    public void SwitchState(EnemyState state)
    {
        var newState = state switch{
            EnemyState.Patrol => patrolState,
            EnemyState.Chase => chaseState,
            EnemyState.Skill => skillState,
            _ => null
        };
        currentState.OnExit();
        currentState = newState;
        currentState.OnEnter(this);
    }
    public virtual Vector3 GetNewPosition() {
        return transform.position;
    }
    /// <summary>
    /// 敌人受伤
    /// </summary>
    /// <param name="attacker">攻击发起者</param>
    public void EnemyTakeDamage(Transform attacker)
    {
        attackTrans = attacker;
        //受击朝向Attacker
        if (attackTrans.position.x - transform.position.x > 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        if (attackTrans.position.x - transform.position.x < 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }

        //被击退
        isHurt = true;
        animator.SetTrigger("hurt");
        Vector2 dir = new Vector2(transform.position.x - attackTrans.position.x, 0).normalized;

        StartCoroutine(EnemyHurt(dir));
    }
    //执行受击后的动作再改变isHurt
    private IEnumerator EnemyHurt(Vector2 dir)
    {
        rb2.AddForce(dir * hurtForce, ForceMode2D.Impulse);
        yield return new WaitForSeconds(0.45f);
        isHurt = false;
    }
    public void EnemyDead()
    {
        animator.SetBool("isDead", true);
        isDead = true;
    }
    public void EnemyDestory()
    {
        Destroy(gameObject);
    }

    //绘制检测范围
    public virtual void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position + (Vector3)centerOffset
            + new Vector3(checkDistance * -transform.localScale.x, 0), 0.1f);
    }
}
