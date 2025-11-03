using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Playermovement : MonoBehaviour
{
    public CharacterController playerController;

    public float moveSpeed = 10f;
    public float runspeed = 10f;
    public float walkSpeed = 5f;
    public float gravity = 9.81f; // Positive value
    public float jumpHeight = 2f; // Adjust as needed

    public Vector3 velocity;
    public LayerMask ground;
    public bool onGround;
    public Transform checkSpherepos;
    public float checkRadius;
    public bool isWalking;

    private audioManager audioManager;

    private void Start()
    {
        audioManager = FindObjectOfType<audioManager>();
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.LeftShift))
        {
            moveSpeed = runspeed;
            isWalking = false;
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D))
            {
                audioManager.StopWalkSound();
                audioManager.PlayRunSound();
            }
        }
        else
        {
            moveSpeed = walkSpeed;
            isWalking = true;
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D))
            {
                audioManager.StopRunSound();
                audioManager.PlayWalkSound();
            }
        }

        // Stop all sounds if no movement keys are pressed
        if (!Input.GetKey(KeyCode.W) && !Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.S) && !Input.GetKey(KeyCode.D))
        {
            audioManager.StopWalkSound();
            audioManager.StopRunSound();
        }

        // Check if the player is on the ground
        onGround = Physics.CheckSphere(checkSpherepos.position, checkRadius, ground);

        if (onGround && velocity.y < 0)
        {
            velocity.y = -2f; // Keeps the player grounded
        }

        // Jump logic
        if (Input.GetButtonDown("Jump") && onGround)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * 2f * gravity); // Correct jump formula
        }

        // Apply gravity
        velocity.y -= gravity * Time.deltaTime; // Apply gravity as a downward force

        // Apply movement
        float x = Input.GetAxis("Horizontal") * moveSpeed;
        float y = Input.GetAxis("Vertical") * moveSpeed;

        Vector3 move = transform.right * x + transform.forward * y;

        playerController.Move(move * Time.deltaTime);
        playerController.Move(velocity * Time.deltaTime);
    }
}
