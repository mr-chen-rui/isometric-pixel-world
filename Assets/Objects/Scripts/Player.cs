using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[RequireComponent(typeof(CharacterController))]
public class Player : MonoBehaviour
{
    [Header("References")]
    public GameObject mesh;
    [Header("Inputs")]
    public InputAction playerMovement;
    public InputAction playerDash;
    public InputAction playerInteract;
    [Header("Ability Scores")]
    public int STR;
    public int CON;
    public int DEX;
    public int INT;
    public int WIS;
    [Header("Stats")]
    public float maxHealth;
    public float maxShield;
    public float maxSoul;
    public float healthRegen;
    public float shieldRegen;
    public float soulRegen;
    public float speed = 5f;
    public float dashSpeed = 10f;
    public float dashDuration = 5f;
    public float dashCooldown = 1f;
    [Header("Constants")]
    public float gravity;
    public float terminalVelocity;

    float health;
    float soul;
    float shield;
    CharacterController characterController;
    Vector3 moveDirection = Vector3.zero;
    Vector3 velocity = Vector3.zero;
    Vector2 facingDirection = Vector2.zero;

    bool isDashing;
    Vector2 dashDirection;
    float dashCounter;
    float dashCooldownCounter;
    bool canMove;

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
        if (health > 0)
        {
            health += healthRegen * Time.deltaTime;
            if (health > maxHealth)
            {
                health = maxHealth;
                shield += shieldRegen * Time.deltaTime;
                if (shield > maxShield)
                {
                    shield = maxShield;
                }
            }
        }

        Vector3 input = playerMovement.ReadValue<Vector2>();

        moveDirection.x = input.x;
        moveDirection.z = input.y;
        moveDirection = moveDirection.normalized;

        if (input.magnitude > 0)
        {
            mesh.transform.eulerAngles = new Vector3(0,Mathf.Atan2(input.x, input.y) * (180f / Mathf.PI),0);
            facingDirection = new Vector2(input.x, input.y);
        }

        if (!characterController.isGrounded)
        {
            velocity.y += gravity;
        }

        if (!isDashing && dashCooldownCounter == 0 && playerDash.IsPressed())
        {
            isDashing = true;
            dashDirection = facingDirection;
        }
        else if (dashCooldownCounter > 0)
        {
            dashCooldownCounter += Time.deltaTime;
            if (dashCooldownCounter > dashCooldown)
            {
                dashCooldownCounter = 0;
            }
        }
        if (isDashing)
        {
            dashCounter += Time.deltaTime;
            if (dashCounter > dashDuration)
            {
                dashCounter = 0;
                isDashing = false;
                dashCooldownCounter += Time.deltaTime;
            }
            characterController.Move(new Vector3(dashDirection.x, 0, dashDirection.y) * dashSpeed * Time.deltaTime);

        }
        else
        {
            characterController.Move(moveDirection * speed * Time.deltaTime);
            characterController.Move(velocity * Time.deltaTime);
        }
    }
}
