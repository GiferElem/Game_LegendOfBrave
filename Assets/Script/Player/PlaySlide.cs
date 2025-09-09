using System.Collections;
using UnityEngine;

[System.Serializable]
public class PlaySlide
{
    [Header("参数")]
    public float slideSpeed = 600f;
    public int slidePower = 20;
    public float teleportSlideDistance = 5f;
    public float teleportSlideDuration = 0.15f;
    //组件引用
    private Rigidbody2D rb2;
    private CapsuleCollider2D collider2;
    private PhysicCheck physicCheck;
    private SpriteRenderer spriteRenderer;
    private Character character;
    private Transform transform;
    private MonoBehaviour monoBehaviour;
    //状态
    public bool isSlide { get; private set; }
    public bool isTeleportSlide { get; private set; }

    public void Initialize(Rigidbody2D rb, CapsuleCollider2D col, PhysicCheck physics,
                          SpriteRenderer renderer, Character chara, Transform trans, MonoBehaviour mono)
    {
        rb2 = rb;
        collider2 = col;
        physicCheck = physics;
        spriteRenderer = renderer;
        character = chara;
        transform = trans;
        monoBehaviour = mono;
    }

    //切换滑铲模式
    public IEnumerator ToggleSlide()
    {
        isTeleportSlide = !isTeleportSlide;
        Debug.Log("SlideMode " + (isTeleportSlide ? "Teleport" : "Normal"));
        yield return new WaitForSeconds(0.5f);
    }
    //滑铲执行
    public void Slide()
    {
        if (isSlide) return;
        if (!physicCheck.isGround) return;
        if (character.currentPower < slidePower) return;
        
        character.OnSlide(slidePower);
        isSlide = true;
        //执行对应模式
        if (isTeleportSlide)
        {
            TeleportSlide();
        }
        else
        {
            NormalSlide();
        }
    }
    //处理普通滑铲
    public void HandleSlide()
    {
        if (!isSlide) return;

        //离地/撞墙，停止滑铲
        if (!physicCheck.isGround ||
            (transform.localScale.x < 0f && physicCheck.isTouchLeftWall) ||
            (transform.localScale.x > 0f && physicCheck.isTouchRightWall))
        {
            StopSlide();
            return;
        }
        //普通滑铲需要持续更新速度
        if (!isTeleportSlide)
        {
            NormalSlide();
        }
    }
    //普通滑铲
    private void NormalSlide()
    {
        float dir = Mathf.Sign(transform.localScale.x);//transform.location.x>0?0.8f:-0.8f;
        rb2.velocity = new Vector2(dir * slideSpeed * Time.fixedDeltaTime, rb2.velocity.y);
    }
    //瞬移滑铲
    private void TeleportSlide()
    {
        float dir = Mathf.Sign(transform.localScale.x);

        //目标位置
        Vector3 targetPos = transform.position + new Vector3(dir * teleportSlideDistance, 0, 0);

        //碰撞检测
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position, new Vector2(dir, 0),
            teleportSlideDistance, physicCheck.groundLayer
        );
        if (hit.collider != null)
        {
            //调整位置到碰撞点前
            targetPos = hit.point - new Vector2(dir * 0.5f, 0);
        }
        
        monoBehaviour.StartCoroutine(TriggerTeleportSlide(targetPos));
    }
    //触发瞬移滑铲
    private IEnumerator TriggerTeleportSlide(Vector3 targetPos)
    {
        Vector3 startPos = transform.position;
        float elapsedTime = 0f;

        //保存原始刚体状态并禁用物理
        bool wasRbEnabled = rb2.simulated;
        rb2.simulated = false;
        //禁用碰撞器防止卡住
        bool wasColliderEnabled = collider2.enabled;
        collider2.enabled = false;
        //初始透明度
        Color originalColor = spriteRenderer.color;
        spriteRenderer.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0f);
        //瞬移过程
        while (elapsedTime < teleportSlideDuration)
        {
            elapsedTime += Time.deltaTime;
            float time = elapsedTime / teleportSlideDuration;

            //平 滑
            time = Mathf.SmoothStep(0f, 1f, time);
            //移动位置
            transform.position = Vector3.Lerp(startPos, targetPos, time);
            //渐变透明度
            float alpha = Mathf.Lerp(0f, 1f, time);
            spriteRenderer.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);

            yield return null;
        }
        //确保终点
        transform.position = targetPos;
        //恢复物理
        collider2.enabled = wasColliderEnabled;
        rb2.simulated = wasRbEnabled;
        //恢复透明度
        spriteRenderer.color = originalColor;
        //滑铲完成
        isSlide = false;
    }
    //停止滑铲
    public void StopSlide()
    {
        if (!isSlide) return;

        if (!isTeleportSlide)
        {
            isSlide = false;
            rb2.velocity = new Vector2(0f, rb2.velocity.y);
        }
    }
}