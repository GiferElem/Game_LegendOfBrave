using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Sign : MonoBehaviour
{
    private IInteractable targetItem;
    private PlayerInputControl playerInputControl;
    private Animator animator;
    private SpriteRenderer signSpriteRenderer;
    public GameObject signSprite;

    private bool isCanPress;

    private void Awake()
    {
        animator = signSprite.GetComponent<Animator>();
        signSpriteRenderer = signSprite.GetComponent<SpriteRenderer>();
        playerInputControl = new PlayerInputControl();

        playerInputControl.Enable();
    }
    private void OnEnable()
    {
        InputSystem.onActionChange += OnActionChange;
        playerInputControl.GamePlay.Confirm.started += OnConfirm;
    }
    private void OnDisable()
    {
        InputSystem.onActionChange -= OnActionChange;
        playerInputControl.GamePlay.Confirm.started -= OnConfirm;
        isCanPress = false;
    }
    private void Update()
    {
        //标识跟随交互状态
        signSpriteRenderer.enabled = isCanPress;
        //固定朝向
        signSprite.transform.localScale = transform.parent.localScale;
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Interactable"))
        {
            isCanPress = true;
            targetItem = other.GetComponent<IInteractable>();
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        //交互范围内同时只处理一个交互状态
        if (other.CompareTag("Interactable"))
        {
            isCanPress = false;
        }
    }
    private void OnConfirm(InputAction.CallbackContext obj)
    {
        //加载场景时不能交互
        if (FindAnyObjectByType<SceneLoadManager>().isLoading) return;

        if (isCanPress)
        {
            targetItem?.TriggerAction();
            GetComponent<AudioDefinition>()?.PlayAudioClip();
            //交互后立刻断开交互状态
            isCanPress = false;
        }
    }
    /// <summary>
    /// 改变切换设备后的动画
    /// </summary>
    /// <param name="obj"></param>
    /// <param name="actionChange"></param>
    private void OnActionChange(object obj, InputActionChange actionChange)
    {
        if (actionChange == InputActionChange.ActionStarted)
        {
            Debug.Log(((InputAction)obj).activeControl.device);

            var device = ((InputAction)obj).activeControl.device;
            if (device is Keyboard)
            {
                animator.Play("keyboard");
            }
            if (device is Gamepad)
            {
                animator.Play("gamepad");
            }
        }
    }

}
