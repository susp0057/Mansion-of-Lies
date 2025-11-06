using UnityEngine;
using UnityEngine.InputSystem;
public class Rotate3DObject : MonoBehaviour
{
    [Tooltip("How fast the object rotates.")]
    public float rotationSpeed = 10f;

    private bool isBeingDragged = false;
    private InputAction lookAction;
    private InputAction clickAction;

    public void Initialize(InputAction look, InputAction click)
    {
        lookAction = look;
        clickAction = click;

        // We still need to listen for when the click starts and stops.
        clickAction.started += _ => { isBeingDragged = true; };
        clickAction.canceled += _ => { isBeingDragged = false; };
        clickAction.Enable(); // We only need to enable the specific click action.
    }

    // OnDisable is now used to clean up our click listeners.
    void OnDisable()
    {
        if (clickAction != null)
        {
            // We disable the click action and clear the listeners to be safe.
            clickAction.Disable();
            isBeingDragged = false;
        }
    }

    void Update()
    {
        if (isBeingDragged && lookAction != null)
        {
            // The "Look" action is already enabled by PlayerInput, so we just read it.
            Vector2 delta = lookAction.ReadValue<Vector2>();

            transform.Rotate(Vector3.up, -delta.x * rotationSpeed * Time.deltaTime, Space.World);
            transform.Rotate(Vector3.right, delta.y * rotationSpeed * Time.deltaTime, Space.World);
        }
    }
}