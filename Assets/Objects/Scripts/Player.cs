using Unity.VisualScripting;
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
    public float jumpGravity;
    public float jumpStrength;
    public float terminalVelocity;

    CharacterController characterController;
    Vector3 moveDirection = Vector3.zero;
    Vector3 velocity = Vector3.zero;

    private void OnEnable()
    {
        playerMovement.Enable();
        playerJump.Enable();
        playerInteract.Enable();
    }
    private void OnDisable()
    {
        playerMovement.Disable();
        playerJump.Disable();
        playerInteract.Disable();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    float getJumpGravity()
    {
        if (velocity.y > 0)
        {
            return jumpGravity;
        }
        else
        {
            return gravity;
        }
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 input = playerMovement.ReadValue<Vector2>();
        bool isJumping = playerJump.IsPressed();
        // Godot pseudocode
        //if not is_on_floor():
		// if velocity.y > 0: # To make things snappier, we make gravity different if you're rising or falling.
		// 	velocity += getJumpGravity() * delta
		// else:
		// 	velocity += getJumpGravity() * delta * RISING_GRAVITY_MODIFIER
		// velocity.y = max(-1500, velocity.y)

        moveDirection.x = input.x;
        moveDirection.z = input.y;
        moveDirection = moveDirection.normalized;

        if (isJumping && characterController.isGrounded)
        {
            velocity.y = jumpStrength;
            print("Jumped");
        }

        if (characterController.isGrounded && !isJumping)
        {
            velocity.y = -2f;
        }
        else
        {
            if (velocity.y > 0)
            {
                velocity.y += getJumpGravity();
            }
            else
            {
                velocity.y += getJumpGravity() * 0.8f;
            }
        }
        characterController.Move(moveDirection * speed * Time.deltaTime);
        characterController.Move(velocity * Time.deltaTime);
        

    }
}
