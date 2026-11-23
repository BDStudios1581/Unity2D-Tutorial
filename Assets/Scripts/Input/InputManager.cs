using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.EventSystems.StandaloneInputModule;

public class InputManager : MonoBehaviour
{
    private PlayerInput _playerInput;

    // New Enum and State
    public enum InputMode { Keyboard, Mobile }
    public InputMode CurrentInputMode = InputMode.Keyboard;

    public static Vector2 Movement;
    public static bool JumpWasPressed;
    public static bool JumpIsHeld;
    public static bool JumpWasReleased;
    public static bool AttackWasPressed;

    private InputAction _moveAction;
    private InputAction _jumpAction;
    private InputAction _attackAction;

    // New Buffers for UI
    private static bool _uiJumpTriggered;
    private static bool _uiAttackTriggered;

    public static void onUIAttackTrigered(bool started)
    {
        if (started)
        { AttackWasPressed = true; }
        else { AttackWasPressed = false; }
    }

    public static void onUIJumpTrigered(bool started)
    {
        if (started)
        { JumpWasPressed = true; JumpWasReleased = false; }
        else { JumpWasPressed = false; JumpWasReleased = true; }
    }

    private void Awake()
    {
        // 1. Get the component first
        _playerInput = GetComponent<PlayerInput>();

        // 2. Cache actions immediately
        _moveAction = _playerInput.actions["Move"];
        _jumpAction = _playerInput.actions["Jump"];

        _attackAction = _playerInput.actions["Attack"];
    }

    private void OnEnable()
    {
        // Now _jumpAction is NOT null
        _jumpAction.started += OnJumpTriggered;
        _jumpAction.canceled += OnJumpTriggered;

        _attackAction.started += OnAttackTriggered;
        _attackAction.canceled += OnAttackTriggered;
    }

    private void OnDisable()
    {
        _jumpAction.started -= OnJumpTriggered;
        _jumpAction.canceled -= OnJumpTriggered;

        _attackAction.started -= OnAttackTriggered;
        _attackAction.canceled -= OnAttackTriggered;
    }

    private void Update()
    {
        // Fix: If we are in Mobile Mode, we skip the Keyboard polling entirely.
        // This prevents the Keyboard check (which is 'false') from overwriting the UI 'true'.
        if (CurrentInputMode == InputMode.Mobile)
        {
            if (_uiJumpTriggered)
            {
                JumpWasPressed = true;
                _uiJumpTriggered = false;
            }

            if (_uiAttackTriggered)
            {
                AttackWasPressed = true;
                _uiAttackTriggered = false;
            }

            return; // CRITICAL: Stop here so Keyboard logic doesn't run.
        }

        // Keyboard Mode Only
        Movement = _moveAction.ReadValue<Vector2>();
        JumpIsHeld = _jumpAction.IsPressed();

        if (_jumpAction.WasPressedThisFrame())
            JumpWasPressed = true; 
        if (_jumpAction.WasReleasedThisFrame())
            JumpWasReleased = true; 
    }


    private void LateUpdate()
    {
        // IMPORTANT: Reset the "WasPressed" state at the end of the frame
        // otherwise, your player will jump forever!
        JumpWasPressed = false;
        JumpWasReleased = false;
        AttackWasPressed = false;
    }
    private void OnJumpTriggered(InputAction.CallbackContext context)
    {
        // Check the phase of the action
        string phase = context.phase.ToString();
        // Debug.Log($"Jump Action Phase: {phase}");

        if (context.started)
        {
            JumpWasPressed = true;
            JumpWasReleased = false;
        }
        else if (context.canceled)
        {
            JumpWasPressed = false;
            JumpWasReleased = true;
        }
    }

    private void OnAttackTriggered(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            AttackWasPressed = true;
        }
        if (context.canceled)
        {
            AttackWasPressed = false;
        }
    }
}