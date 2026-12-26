using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public Animator animator;

    public float forwardSpeed = 8f;
    public float sideSpeed = 6f;
    public float laneLimit = 3.5f;
    public float jumpHeight = 2.5f;
    public float gravity = 25f;

    public float acceleration = 0.2f;
    public float maxSpeed = 20f;

    private float verticalSpeed = 0f;
    private float groundY;
    private bool isGrounded = true;

    void Start()
    {
        groundY = transform.position.y;
    }

    void Update()
    {
        forwardSpeed = Mathf.MoveTowards(forwardSpeed, maxSpeed, acceleration * Time.deltaTime);
        float horizontal = 0f;
        bool jumpPressed = false;
        Keyboard kb = Keyboard.current;

        if (kb != null)
        {
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) horizontal -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) horizontal += 1f;
            jumpPressed = kb.spaceKey.wasPressedThisFrame;
        }

        if (jumpPressed && isGrounded)
        {
            if (animator != null) animator.SetTrigger("jumpTrigger");
            verticalSpeed = Mathf.Sqrt(2f * gravity * jumpHeight);
            isGrounded = false;
        }

        Vector3 pos = transform.position;
        pos.z += forwardSpeed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x + horizontal * sideSpeed * Time.deltaTime, -laneLimit, laneLimit);

        if (!isGrounded)
        {
            verticalSpeed -= gravity * Time.deltaTime;
            pos.y += verticalSpeed * Time.deltaTime;

            if (pos.y <= groundY)
            {
                pos.y = groundY;
                verticalSpeed = 0f;
                isGrounded = true;
            }
        }

        transform.position = pos;
    }
}