using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class UIInputBridge : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public static UIInputBridge Instance;

    public enum InputType {  Left, Right, Jump,Attack , Test , MenuOpen , MenuClose}
    public InputType actionType;


    public void OnPointerDown(PointerEventData eventData)
    {
        // Force the mode to Mobile the moment a UI button is touched
        // InputManager.CurrentInputMode = InputManager.InputMode.Mobile;
        UpdateState(true);
        this.transform.localScale += new Vector3(0.1f, 0.1f, 0f);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        this.transform.localScale -= new Vector3(0.1f, 0.1f, 0f);
        UpdateState(false);
    }

    public void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    private void UpdateState(bool isPressed)
    {
        switch (actionType)
        {
            case InputType.Left:
                InputManager.instance.MoveInput.x = isPressed ? -1f : 0f;
                break;
            case InputType.Right:
                InputManager.instance.MoveInput.x = isPressed ? 1f : 0f;
                break;
            // ... other cases ...
            case InputType.Jump:
                InputManager.instance.UiJumpInput = isPressed ;
                InputManager.instance.JumpIsPressed = isPressed;
                break;
            case InputType.Attack:
                InputManager.instance.UiAttackInput = isPressed;  
                break;
            case InputType.MenuOpen:
                if (isPressed) InputManager.instance.UiMenuOpen = true; 
                break;
            case InputType.MenuClose:
                if (isPressed) InputManager.instance.UiMenuClose = true;
                break;
        }
    }
}