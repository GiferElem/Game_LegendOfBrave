using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PhysicCheck : MonoBehaviour
{
    private CapsuleCollider2D capsuleCollider2;
    private PlayerControl playerControl;
    private Rigidbody2D rb2;

    [Header("¼ì²â²ÎÊý")]
    public float checkScale = 0.05f;
    public LayerMask groundLayer;

    [Header("×´Ì¬")]
    public bool isGround;
    public bool isTouchLeftWall;
    public bool isTouchRightWall;
    public bool isOnWall;
    public bool isPlayer;

    private void Awake()
    {
        capsuleCollider2 = GetComponent<CapsuleCollider2D>();
        rb2 = GetComponent<Rigidbody2D>();
        if (isPlayer)
        {
            playerControl = GetComponent<PlayerControl>();
        }
    }
    private void FixedUpdate()
    {
        Check();
    }
    public void Check()
    {
        Bounds bounds = capsuleCollider2.bounds;
        //µØÃæ¼ì²â
        Vector2 groundPoint = new Vector2(bounds.center.x, bounds.min.y);
        isGround = Physics2D.OverlapCircle(groundPoint, checkScale, groundLayer);
        //×ó²àÇ½±Ú¼ì²â
        Vector2 leftWallPoint = new Vector2(bounds.min.x, bounds.center.y);
        isTouchLeftWall = Physics2D.OverlapCircle(leftWallPoint, checkScale, groundLayer);
        //ÓÒ²àÇ½±Ú¼ì²â
        Vector2 rightWallPoint = new Vector2(bounds.max.x, bounds.center.y);
        isTouchRightWall = Physics2D.OverlapCircle(rightWallPoint, checkScale, groundLayer);

        if (isPlayer)
        {
            isOnWall = (isTouchLeftWall && playerControl.inputDirection.x < 0 ||
                       isTouchRightWall && playerControl.inputDirection.x > 0) &&
                       rb2.velocity.y < 0;
        }
    }
    private void OnDrawGizmosSelected()
    {
        if(capsuleCollider2 == null) return;
        Bounds bounds = capsuleCollider2.bounds;
        //»æÖÆµØÃæ\Ç½±Ú¼ì²âµã
        Gizmos.DrawWireSphere((new Vector2(bounds.center.x, bounds.min.y)), checkScale);
        Gizmos.DrawWireSphere((new Vector2(bounds.min.x, bounds.center.y)), checkScale);
        Gizmos.DrawWireSphere((new Vector2(bounds.max.x, bounds.center.y)), checkScale);
    }
}
