using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static Cinemachine.CinemachineTargetGroup;
using static UnityEngine.GraphicsBuffer;

public class PlayerControl : MonoBehaviour
{
    //获取组件
    private Rigidbody2D rb2;
    private CapsuleCollider2D collider2;
    private PhysicCheck physicCheck;
    private Character character;
    private PlayerAnimation playerAnimation;
    private SpriteRenderer spriteRenderer;
    private AudioDefinition audioDefinition;
    public PlayerInputControl playerInputControl;
    public PlaySlide playSlide;

    [Header("基本参数")]
    private float currentSpeed;
    private float runSpeed = 300f;
    private float walkSpeed;
    private float jumpForce = 13.5f;

    public float jumpCount = 0;
    public float hurtForce;
    public float wallForce;

    [Header("状态")]
    public Vector2 inputDirection;
    public bool isAttack;
    public bool isHurt;
    private bool isNeedWake;
    private bool isWallJump;

    [Header("材质")]
    public PhysicsMaterial2D normalMaterial;
    public PhysicsMaterial2D wallMaterial;

    [Header("事件监听")]
    public SceneLoadEvent_SO sceneLoadEvent_SO;
    public VoidEvent_SO afterSceneLoadEvent_SO;
    public VoidEvent_SO loadGameDataEvent_SO;
    public VoidEvent_SO backToMenuEvent_SO;

    //基础
    private const float PLAYER_SCALE = 0.8f;

    private void Awake()
    {
        playerInputControl = new PlayerInputControl();
        rb2 = GetComponent<Rigidbody2D>();
        collider2 = GetComponent<CapsuleCollider2D>();
        physicCheck = GetComponent<PhysicCheck>();
        character = GetComponent<Character>();
        playerAnimation = GetComponent<PlayerAnimation>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioDefinition = GetComponent<AudioDefinition>();
        playSlide = new PlaySlide();
        playSlide.Initialize(rb2, collider2, physicCheck, spriteRenderer, character, transform, this);

        //跳跃
        playerInputControl.GamePlay.Jump.started += Jump;
        //走路
        walkSpeed = runSpeed / 2.5f;
        currentSpeed = runSpeed;
        playerInputControl.GamePlay.Walk.started += ctx =>
        {
            SetSpeed(true);
        };
        //跑步
        playerInputControl.GamePlay.Walk.canceled += ctx =>
        {
            SetSpeed(false);
        };
        //滑铲
        playerInputControl.GamePlay.Slide.started += Slide;
        playerInputControl.GamePlay.Slide.canceled += StopSlide;
        //攻击
        playerInputControl.GamePlay.Attack.started += PlayAttack;

        playerInputControl.Enable();
    }

    private void OnEnable()
    {
        sceneLoadEvent_SO.OnLoadRequestEvent += OnLoadEvent;
        afterSceneLoadEvent_SO.OnEventRaise += OnAfterLoadEvent;
        loadGameDataEvent_SO.OnEventRaise += OnLoadGameDataEvent;
        backToMenuEvent_SO.OnEventRaise += OnLoadGameDataEvent;
    }
    private void OnDisable()
    {
        playerInputControl.Disable();

        sceneLoadEvent_SO.OnLoadRequestEvent -= OnLoadEvent;
        afterSceneLoadEvent_SO.OnEventRaise -= OnAfterLoadEvent;
        loadGameDataEvent_SO.OnEventRaise -= OnLoadGameDataEvent;
        backToMenuEvent_SO.OnEventRaise -= OnLoadGameDataEvent;
    }
    private void Update()
    {
        inputDirection = playerInputControl.GamePlay.Move.ReadValue<Vector2>();
        CheckMaterial();

        //切换滑铲模式
        if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            Debug.Log("切换模式!");
            StartCoroutine(playSlide.ToggleSlide());
        }
    }
    private void FixedUpdate()
    {
        if (playSlide.isSlide)
        {
            playSlide.HandleSlide();
        }
        else if(!isHurt && !isAttack && !character.isDead){
                Move(); 
        }
        //重置jumpCount
        if (physicCheck.isGround && rb2.velocity.y <= 0)
        {
            jumpCount = 0;
        }
    }
    /// <summary>
    /// 玩家位移
    /// </summary>
    //移动
    private void Move()
    {
        //蹬墙跳时阻止水平移动
        if (!isWallJump)
        {
            rb2.velocity = new Vector2(inputDirection.x * currentSpeed * Time.fixedDeltaTime, rb2.velocity.y);
        }
        //转身
        if (inputDirection.x != 0) {
            transform.localScale = new Vector3(inputDirection.x > 0 ? PLAYER_SCALE : -PLAYER_SCALE, PLAYER_SCALE, PLAYER_SCALE);
        }
    }
    private void SetSpeed(bool isWalk)
    {
        if (!physicCheck.isGround) return;
        currentSpeed = isWalk ? walkSpeed : runSpeed;
    }
    //跳跃
    private void Jump(InputAction.CallbackContext context)
    {
        //蹬墙跳
        if (physicCheck.isOnWall)
        {
            jumpCount = 0;
            rb2.AddForce(new Vector2(-inputDirection.x, 2f) * wallForce, ForceMode2D.Impulse);
            isWallJump = true;
        }

        //跳跃
        if (jumpCount >= 2 && !Keyboard.current.cKey.isPressed) return;

        jumpCount++;
        rb2.velocity = new Vector2(rb2.velocity.x, 0);
        rb2.AddForce(transform.up * jumpForce, ForceMode2D.Impulse);
        audioDefinition?.PlayAudioClip();
    }
    //滑铲
    private void Slide(InputAction.CallbackContext context)
    {
        playSlide.Slide();
    }
    private void StopSlide(InputAction.CallbackContext context)
    {
        playSlide.StopSlide();
    }

    //玩家受伤
    public void Hurt(Transform attacker)
    {
        if (isHurt) return;
        isHurt = true;
        rb2.velocity=Vector2.zero;
        //击退
        Vector2 dir = (transform.position - attacker.position).normalized;
        rb2.AddForce(dir*hurtForce, ForceMode2D.Impulse);
    }
    //玩家死亡
    public void Dead()
    {
        Debug.Log("死亡");
        character.isDead = true;
        playerInputControl.GamePlay.Disable();
    }
    private void PlayAttack(InputAction.CallbackContext context)
    {
        playerAnimation.PlayAttack();
        isAttack = true;
    }
    private void CheckMaterial()
    {
        collider2.sharedMaterial = physicCheck.isGround ? normalMaterial : wallMaterial;

        if (physicCheck.isOnWall)
        {
            rb2.velocity = new Vector2(rb2.velocity.x, rb2.velocity.y / 2f);
        }
        else
        {
            rb2.velocity = new Vector2(rb2.velocity.x, rb2.velocity.y);
        }
        if (isWallJump && rb2.velocity.y < 0)
        {
            isWallJump = false;
        }
    }
    private void OnLoadEvent(GameScene_SO arg0, Vector3 arg1, bool arg2)
    {
        playerInputControl.GamePlay.Disable();
    }
    private void OnAfterLoadEvent()
    {
        if (isNeedWake)
        {
            character.isDead = false;
            isNeedWake = false;

        }
        playerInputControl.GamePlay.Enable();
    }
    //玩家复活
    private void OnLoadGameDataEvent()
    {
        if (FindObjectOfType<SceneLoadManager>().isLoading)
        {
            isNeedWake = true;
        }
        else
        {
            character.isDead = false;
        }
        playerInputControl.GamePlay.Enable();
    }
}
