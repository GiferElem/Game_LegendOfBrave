using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator animator;
    private Rigidbody2D rb2;
    private PhysicCheck physicCheck;
    private PlayerControl playerControl;
    private PlaySlide playSlide;
    private Character character;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb2 = GetComponent<Rigidbody2D>();
        physicCheck=GetComponent<PhysicCheck>();
        playerControl = GetComponent<PlayerControl>();
        character = GetComponent<Character>();

        playSlide = playerControl.playSlide;
    }
    private void Update()
    {
        SetAnimation();
    }

    private void SetAnimation()
    {
        animator.SetFloat("velocityX", Math.Abs(rb2.velocity.x));
        animator.SetFloat("velocityY", rb2.velocity.y);
        animator.SetBool("isGround", physicCheck.isGround);
        animator.SetBool("isSlide", playSlide.isSlide);
        animator.SetBool("isDead", character.isDead);
        animator.SetBool("isAttack", playerControl.isAttack);
        animator.SetBool("isOnWall", physicCheck.isOnWall);
    }
    public void PlayHurt()
    {
        animator.SetTrigger("hurt");
    }
    public void PlayAttack()
    {
        animator.SetTrigger("attack");
    }

}
