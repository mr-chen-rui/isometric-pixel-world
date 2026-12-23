using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class Player : MonoBehaviour
{
    [Header("References")]
    public GameObject mesh;
    [Header("Inputs")]
    public InputAction playerMovement;
    public InputAction playerDash;
    public InputAction playerInteract;
    [Header("Stats")]
    public int STR;
    public int CON;
    public int DEX;
    public int INT;
    public int WIS;
    public float speed = 5f;
    [Header("Constants")]
    public float gravity;
    public float jumpGravity;
    public float terminalVelocity;

    CharacterController characterController;
    Vector3 moveDirection = Vector3.zero;
    Vector3 velocity = Vector3.zero;

    private void OnEnable()
    {
        playerMovement.Enable();
        playerDash.Enable();
        playerInteract.Enable();
    }
    private void OnDisable()
    {
        playerMovement.Disable();
        playerDash.Disable();
        playerInteract.Disable();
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
        bool isDashing = playerDash.IsPressed();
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

        mesh.transform.eulerAngles = new Vector3(0,Mathf.Atan2(moveDirection.x, moveDirection.z) * 360f / Mathf.PI,0);

        if (!characterController.isGrounded)
        {
            velocity.y += gravity;
        }
        
        characterController.Move(moveDirection * speed * Time.deltaTime);
        characterController.Move(velocity * Time.deltaTime);
        

    }
}
