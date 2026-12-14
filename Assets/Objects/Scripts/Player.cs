using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class Player : MonoBehaviour
{
    [Header("Inputs")]
    public InputAction playerMovement;
    public InputAction playerJump;
    public InputAction playerInteract;
    [Header("Stats")]
    public float speed = 5f;
    public float gravity;
    public float terminalVelocity;

    CharacterController characterController;
    Vector3 moveDirection = Vector3.zero;
    Vector3 moveVector = Vector3.zero;
    Vector3 velocity = Vector3.zero;

    private void OnEnable()
    {
        playerMovement.Enable();
    }
    private void OnDisable()
    {
        playerMovement.Disable();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 input = playerMovement.ReadValue<Vector2>();
        moveDirection.x = input.x;
        moveDirection.z = input.y;

        velocity.y += gravity;
        if (velocity.y < terminalVelocity)
        {
            velocity.y = terminalVelocity;
        }
        if (characterController.isGrounded)
        {
            velocity.y = -2f;
        }
        characterController.Move(moveDirection * speed * Time.deltaTime);
        characterController.Move(velocity * Time.deltaTime);
        

    }
}
