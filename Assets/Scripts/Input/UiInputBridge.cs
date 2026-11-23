using UnityEngine;
using UnityEngine.EventSystems;

public class UIInputBridge : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public enum InputType {  Left, Right, Jump,Attack}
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

    private void UpdateState(bool isPressed)
    {
        switch (actionType)
        {
            case InputType.Left:
                InputManager.Movement.x = isPressed ? -1f : 0f;
                break;
            case InputType.Right:
                InputManager.Movement.x = isPressed ? 1f : 0f;
                break;
            // ... other cases ...
            case InputType.Jump:
                InputManager.onUIJumpTrigered(isPressed);
                InputManager.JumpIsHeld = isPressed; // Direct state control
                break;
            case InputType.Attack:
                if (isPressed) InputManager.onUIAttackTrigered(isPressed); // Use the Buffer
                break;
        }
    }
}