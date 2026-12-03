using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class JoystickMachineRotation : MonoBehaviour
{
    public float rotationSpeed = 90f;
    public float deadzone = 0.15f;

    public bool keyboardTestMode = false;

    // Assign the right joystick action in Unity
    public InputActionReference joystickAction;

    private XRGrabInteractable grabInteractable;

    void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
    }

    void Update()
    {
        float horizontalInput = 0f;

        if (keyboardTestMode)
        {
            if (Keyboard.current != null)
            {
                if (Keyboard.current.aKey.isPressed)
                    horizontalInput = -1f;

                if (Keyboard.current.dKey.isPressed)
                    horizontalInput = 1f;
            }
        }
        else
        {
            // Only rotate while grabbed
            if (grabInteractable == null || !grabInteractable.isSelected)
                return;

            if (joystickAction == null)
                return;

            Vector2 joystick =
                joystickAction.action.ReadValue<Vector2>();

            horizontalInput = joystick.x;
        }

        if (Mathf.Abs(horizontalInput) < deadzone)
            return;

        transform.Rotate(
            Vector3.up,
            horizontalInput * rotationSpeed * Time.deltaTime,
            Space.World
        );
    }
}
