using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //Move
    public float speed = 5f;
    public float gravity = -9.8f;

    //speed
    public float runningSpeed = 10f; 
    private bool isSprinting = false;

    private CharacterController controller;
    private Vector3 moveInput;
    private Vector3 playerVelocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    public void Move(InputAction.CallbackContext context)
    {
        Vector2 input = context.ReadValue<Vector2>();
        moveInput = new Vector3(input.x, 0, input.y);
        Debug.Log($"Move Input: {moveInput}");
    }
    public void Sprint(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            isSprinting = true;
        }
        else if (context.canceled)
        {
            isSprinting = false;
        }
    }

    void Update()
    {

        
        bool isGrounded = controller.isGrounded;

        if (isGrounded)
        {  
            if (playerVelocity.y < 0)
            {
                playerVelocity.y = -2f;
            }
        }
        else
        {
            playerVelocity.y += gravity * Time.deltaTime;
        }

        float currentSpeed = isSprinting ? runningSpeed : speed;
        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.z;
        controller.Move(move * currentSpeed * Time.deltaTime);

        controller.Move(playerVelocity * Time.deltaTime);
    }
}

