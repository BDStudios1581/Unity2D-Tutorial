using UnityEngine;
using UnityEngine.Scripting.APIUpdating;
using DG.Tweening;
using System.Security.Cryptography;
using System;
using System.Collections;
using TMPro;

public class Player : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 7.5f;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float jumpTime = 0.5f;

    [Header("Falling")]
    [SerializeField] private float _maxFallSpeed = 5f;

    [Header("FastFalling")]
    [SerializeField] private float fastFallTime = 0.2f;
    [SerializeField] private AnimationCurve fallVelocityCurve;

    [Header("TurnCheck")]
    [SerializeField] private GameObject lLeg;
    [SerializeField] private GameObject rLeg;

    [Header("Ground Check")]
    [SerializeField] private float extraHeight = 0.25f;
    [SerializeField] private LayerMask whatIsGround;

    [Header("Camera  Stuff")]
    [SerializeField] private CameraFollowObject _cameraFollowObject;

    [HideInInspector] public bool isFacingRight;

    private Rigidbody2D rb;
    private Collider2D coll;
    private Animator anim;

    //NEW 
    //Input
    private float _moveInput;
    private bool _jumpPressed;
    private bool _JumpReleased;

    private bool isJumping;
    private bool isFalling;
    private bool isFastFalling;
    private float jumpTimeCounter;

    private RaycastHit2D groundHit;

    private Coroutine resetTriggerCoroutine;

    private Coroutine fastfallTriggerCoroutine;

    private float _fallSpeedYDampingChangeThreshold;

    

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        coll = GetComponent<Collider2D>();

        StartDirectionCheck();

        // Time.timeScale = 0.3f;

        _fallSpeedYDampingChangeThreshold = CameraManager.instance._fallSpeedYDampingChangeThreshold;
    }

    private void Update()
    {
        Move();
        Jump();


        //if we are falling past a cetain speed threshold
        if (rb.linearVelocity.y < _fallSpeedYDampingChangeThreshold && !CameraManager.instance.IsLerpingYDamping && !CameraManager.instance.LerpedFromPlayerFalling)
        {
            CameraManager.instance.LerpYDamping(true);
        }

        //if we are standing still or moving  up 
        if (rb.linearVelocity.y >= 0f && !CameraManager.instance.IsLerpingYDamping && CameraManager.instance.LerpedFromPlayerFalling)
        {
            //reset so it can be called again
            CameraManager.instance.LerpedFromPlayerFalling = false;

            CameraManager.instance.LerpYDamping(false);
        }


        if (InputManager.instance.JumpWasPressed) _jumpPressed = true;
        if (InputManager.instance.JumpWasReleased) _JumpReleased = true;
    }

    private void FixedUpdate()
    {
        //clamp the player's fall speed in the Y (I set a super high upper limit to ensure we can have a fast jump speed if we want)
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, Mathf.Clamp(rb.linearVelocity.y, -_maxFallSpeed, _maxFallSpeed ));

        #region FastFalling 

        if (isFastFalling && !IsGrounded() && rb.linearVelocityY < 0f)
        {
            // once call the coroutine
            fastfallTriggerCoroutine = StartCoroutine(FastFallCoroutine());
        }
        #endregion

        //reset Input bools
        _jumpPressed = false;
        _JumpReleased = false;
    }


    #region FastFalling
    //calling the coroutine 
    private IEnumerator FastFallCoroutine()
    {
        //trigger deactive 
        isFastFalling = false;

        //during timer accelrate the downward velocity
        float elapsedTime = 0f;

        while (elapsedTime < fastFallTime)
        {
            elapsedTime += Time.deltaTime;


            rb.linearVelocityY *= fallVelocityCurve.Evaluate((elapsedTime/fastFallTime));

            yield return null;
        }
    }
    

    #endregion


    #region Movement Function
    private void Move()
    {
        //NEW
        _moveInput = InputManager.instance.MoveInput.x;

        if (_moveInput >0 || _moveInput <0)
        {
            anim.SetBool("IsWalking", true);
            TurnCheck();
        }
        else
        {
            anim.SetBool("IsWalking", false);
        }

        rb.linearVelocity = new Vector2(_moveInput * moveSpeed, rb.linearVelocity.y);
    }

    public void Jump()
    {
        if (InputManager.instance.JumpWasPressed && IsGrounded())
        {
            //trigger active
            isFastFalling = true;

            //button was pushed this frame
            isJumping = true;
            jumpTimeCounter = jumpTime;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

            anim.SetTrigger("jump");
        }
        if (InputManager.instance.JumpIsPressed)
        {
            //button is being held
            if (jumpTimeCounter > 0 && isJumping)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                jumpTimeCounter -= Time.deltaTime;
            }
            
            else if(jumpTimeCounter == 0)
            {
                isFalling = true;
                isJumping = false;
            }
            else
            {
                isJumping = false;
            }
        }
        if (InputManager.instance.JumpWasReleased)
        {
            //buton was released this frame
            isJumping = false;
            isFalling = true;

        }

        if (!isJumping && CheckForLand())
        {
            anim.SetTrigger("land");
            resetTriggerCoroutine = StartCoroutine(Resetland());
        }

        DrawGroundCheck();
    }
    #endregion

    #region Ground Check

    private bool IsGrounded()
    {
        groundHit = Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down,extraHeight, whatIsGround);

        if (groundHit.collider != null)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private bool CheckForLand()
    {
        if (isFalling)
        {
            if (IsGrounded())
            {
                //player has Landed
                isFalling = false;

                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            return false;
        }

    }

    private IEnumerator Resetland()
    {
        //do stuff

        yield return null;

        anim.ResetTrigger("land");
    }

    #endregion

    #region TurnChecks

    private void StartDirectionCheck()
    {
        if (rLeg.transform.position.x > lLeg.transform.position.x)
        {
            isFacingRight = true;
        }
        else
        {
            isFacingRight = false;
        }
    }

    private void TurnCheck()
    {
        if(InputManager.instance.MoveInput.x > 0 && !isFacingRight)
        {
            Turn();
        }
        else if (InputManager.instance.MoveInput.x < 0 && isFacingRight)
        {
            Turn();
        }
    }

    private void Turn()
    {
        if (isFacingRight)
        {
            Vector3 rotator = new Vector3(transform.rotation.x, 180f, transform.rotation.z);
            transform.rotation = Quaternion.Euler(rotator);
            isFacingRight = !isFacingRight;

            //turn the camera follow object
            _cameraFollowObject.CallTurn();
        } 
        else 
        { 
            Vector3 rotator = new Vector3(transform.rotation.x, 0f, transform.rotation.z);
            transform.rotation = Quaternion.Euler(rotator);
            isFacingRight = !isFacingRight;

            //turn the camera follow object
            _cameraFollowObject.CallTurn();
        }
    }
    #endregion


    #region Debug Functions

    private void DrawGroundCheck()
    {
        Color rayColor;

        if (IsGrounded())
        {
            rayColor = Color.green;
        }
        else
        {
            rayColor = Color.red;
        }

        Debug.DrawRay(coll.bounds.center + new Vector3(coll.bounds.extents.x, 0), Vector2.down * (coll.bounds.extents.y + extraHeight), rayColor);
        Debug.DrawRay(coll.bounds.center - new Vector3(coll.bounds.extents.x, 0), Vector2.down * (coll.bounds.extents.y + extraHeight), rayColor);
        Debug.DrawRay(coll.bounds.center - new Vector3(coll.bounds.extents.x, coll.bounds.extents.y + extraHeight), Vector2.right * (coll.bounds.extents.x * 2), rayColor);
    }


    #endregion
}