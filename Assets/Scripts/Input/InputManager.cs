using System;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.EventSystems.StandaloneInputModule;

public class InputManager : MonoBehaviour
{
    public static InputManager instance;
    public static PlayerInput PlayerInput;
    public enum InputMode { Keyboard, Mobile }
    public InputMode CurrentInputMode = InputMode.Keyboard;


    [HideInInspector] public Vector2 MoveInput;

    [HideInInspector] public bool JumpWasPressed;

    [HideInInspector] public bool JumpIsPressed;

    [HideInInspector] public bool JumpWasReleased;

    [HideInInspector] public bool AttackInput;

    [HideInInspector] public bool MenuOpenInput;

    [HideInInspector]public bool MenuCloseInput;


    public InputAction MoveInputAction;
    public InputAction JumpInputAction;
    public InputAction AttackInputAction;
    public InputAction MenuOpenAction;
    public InputAction MenuCloseAction;


    public bool UiJumpInput;
    public bool UiAttackInput;
    public bool UiMenuOpen;
    public bool UiMenuClose;


    #region UI
    //public static void onUIJumpTrigered(bool started)
    //{
    //    if (started)
    //    { JumpWasPressed = true; JumpWasReleased = false; }
    //    else { JumpWasPressed = false; JumpWasReleased = true; }
    //}
    //public static void onUITestTrigered(bool started)
    //{
    //    if (started)
    //    { TestWasPressed = true; }
    //    else { TestWasPressed = false; }
    //}

    //public static void onUIAttackTrigered(bool started)
    //{
    //    if (started)
    //    { AttackWasPressed = true; }
    //    else { AttackWasPressed = false; }
    //}

    //public static void onUIMenuOpenCloseTrigered(bool started)
    //{
    //    if (started)
    //    { MenuOpenInput = true; }
    //    else { MenuOpenInput = false; }
    //}

    #endregion


    private void Awake()
    {
        // 1. Get the component first
        PlayerInput = GetComponent<PlayerInput>();

        if (instance == null)
        {
            instance = this;
        }


        // 2. Cache actions immediately
        MoveInputAction = PlayerInput.actions["Movement"];
        JumpInputAction = PlayerInput.actions["Jump"];
        AttackInputAction = PlayerInput.actions["Attack"];

        MenuOpenAction = PlayerInput.actions["MenuOpen"];
        MenuCloseAction = PlayerInput.actions["MenuClose"];
    }

    //private void OnEnable()
    //{
    //    // Now _jumpAction is NOT null
    //    _jumpAction.started += OnJumpTriggered;
    //    _jumpAction.canceled += OnJumpTriggered;
    //    _testAction.started += OnTestTriggered;
    //    _testAction.canceled += OnTestTriggered;
    //    _attackAction.started += OnAttackTriggered;
    //    _attackAction.canceled += OnAttackTriggered;
    //    _menuOpenAction.started += OnMenuOpenTriggered;
    //    _menuOpenAction.canceled += OnMenuOpenTriggered;
    //    _menuOpenAction.started += OnMenuCloseTriggered;
    //    _menuOpenAction.canceled += OnMenuCloseTriggered;
    //}

    private void OnEnable()
    {
        MoveInputAction.Enable();
        JumpInputAction.Enable();
        AttackInputAction.Enable();
        MenuOpenAction.Enable();
        MenuCloseAction.Enable();
    }

    private void OnDisable()
    {
        MoveInputAction.Disable();
        JumpInputAction.Disable();
        AttackInputAction.Disable();
        MenuOpenAction.Disable();
        MenuCloseAction.Disable();
    }


    private void Update()
    {
        if (CurrentInputMode == InputMode.Mobile)
        {
            //TOUCHSCREEN Logic

            if (UiJumpInput)
            {
                JumpWasPressed = true;
                UiJumpInput = false;
            }

            if (UiAttackInput)
            {
                AttackInput = true;
                UiAttackInput = false;
            }

            if (UiMenuOpen)
            {
                MenuOpenInput = true;
                UiMenuOpen = false;
            }

            if (UiMenuClose)
            {
                MenuCloseInput = true;
                UiMenuClose = false;
            }

            return;
        }

        // KEYBOARD LOGIC

        MoveInput = MoveInputAction.ReadValue<Vector2>();
        JumpIsPressed = JumpInputAction.IsPressed();

        JumpWasPressed = JumpInputAction.WasPressedThisFrame();
        JumpWasReleased = JumpInputAction.WasReleasedThisFrame();
        AttackInput = AttackInputAction.WasPressedThisFrame();

        MenuOpenInput = MenuOpenAction.WasPressedThisFrame();
        MenuCloseInput = MenuCloseAction.WasPressedThisFrame();
    }

    private void LateUpdate()
    {
        JumpWasPressed = false;
        JumpWasReleased = false;
        AttackInput = false;
        MenuOpenInput = false;
        MenuCloseInput = false;
    }

    //private void OnDisable()
    //{
    //    _jumpAction.started -= OnJumpTriggered;
    //    _jumpAction.canceled -= OnJumpTriggered;
    //    _testAction.started -= OnTestTriggered;
    //    _testAction.canceled -= OnTestTriggered;
    //    _attackAction.started -= OnAttackTriggered;
    //    _attackAction.canceled -= OnAttackTriggered;
    //    _menuOpenAction.started -= OnMenuOpenTriggered;
    //    _menuOpenAction.canceled -= OnMenuOpenTriggered;
    //    _menuCloseAction.started -= OnMenuCloseTriggered;
    //    _menuCloseAction.canceled -= OnMenuCloseTriggered;
    //}




    //private void OnAttackTriggered(InputAction.CallbackContext context)
    //{
    //    if (context.started)
    //    {
    //        AttackWasPressed = true;
    //    }
    //    if (context.canceled)
    //    {
    //        AttackWasPressed = false;
    //    }
    //}
    //private void OnJumpTriggered(InputAction.CallbackContext context)
    //{
    //    // Check the phase of the action
    //    string phase = context.phase.ToString();
    //    // Debug.Log($"Jump Action Phase: {phase}");

    //    if (context.started)
    //    {
    //        JumpWasPressed = true;
    //        JumpWasReleased = false;
    //    }
    //    else if (context.canceled)
    //    {
    //        JumpWasPressed = false;
    //        JumpWasReleased = true;
    //    }
    //}

    //private void OnTestTriggered(InputAction.CallbackContext context)
    //{
    //    if (context.started)
    //    {
    //        TestWasPressed = true;
    //    }
    //    if (context.canceled)
    //    {
    //        TestWasPressed = false;
    //    }
    //}
    //private void OnMenuOpenTriggered(InputAction.CallbackContext context)
    //{
    //    if (context.started)
    //    {
    //        MenuOpenInput = true;
    //    }
    //    if (context.canceled)
    //    {
    //        MenuOpenInput = false;
    //    }
    //}

    //private void OnMenuCloseTriggered(InputAction.CallbackContext context)
    //{
    //    if (context.started)
    //    {
    //        MenuCloseInput = true;
    //    }
    //    if (context.canceled)
    //    {
    //        MenuCloseInput = false;
    //    }
    //}


}