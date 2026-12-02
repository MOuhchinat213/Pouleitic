using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TextCore.Text;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float mouseSensitivity = 1f;
    private Vector2 moveInput;
    private Vector2 lookInput;
    private CharacterController controller;
    // public Transform cameraPivot;

    private float yVelocity;
    private float xRotation = 0f;
    private float yRotation = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        HandleLook();
        HandleMovement();
    }

    private void HandleMovement()
    {
        if (controller.isGrounded && yVelocity < 0)
            yVelocity = -2f;

        yVelocity += -9.81f * Time.deltaTime;

        Vector3 velocity = (transform.right * moveInput.x + transform.forward * moveInput.y) * speed;
        velocity.y = yVelocity;

        controller.Move(velocity * Time.deltaTime);
    }

    private void HandleLook()
    {
        xRotation -= lookInput.y * mouseSensitivity;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);

        yRotation += lookInput.x * mouseSensitivity;

        // cameraPivot.localRotation = Quaternion.Euler(0f, yRotation, xRotation);
        transform.Rotate(Vector3.up * lookInput.x * mouseSensitivity);
    }

    public void OnMoveInput(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnLookInput(InputAction.CallbackContext context)
    {
        lookInput = context.ReadValue<Vector2>();
    }

}