using System;
using UnityEngine;


[RequireComponent(typeof(Animator))]

public class PlayerAnimations : MonoBehaviour
{
    public bool IsMoving;

    public SpriteRenderer Sprite;
    public Animator controller;
    private void Awake()
    {
        controller = GetComponent<Animator>();
        Sprite = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        PlayerController.Instance.InputManager.OnMoveChange += SetMoveAnimation;

        PlayerController.Instance.InputManager.OnJummPerformed += SetJumpAnimation;

    }

    private void SetJumpAnimation()
    {
        controller.SetTrigger("OnJump");
        print("Jump");
    }

    private void SetMoveAnimation(Vector2 vector)
    {
        print(vector);

        if (vector.x != 0 || vector.y != 0)
        {
            controller.SetBool("IsMoving", true);

        }
        else
        {
            controller.SetBool("IsMoving", false);

        }

        if (vector.x < 0)
            Sprite.flipX = true;
        if (vector.x > 0)
            Sprite.flipX = false;
    }

    void Update()
    {
        SetGroundedState();
    }

    public void SetGroundedState()
    {
        bool isGrounded = PlayerController.Instance.playerMovement.IsGrounded;
        controller.SetBool("IsGrounded",isGrounded);

    }
}
