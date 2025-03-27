using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public IPlayerInput input;
    public Transform cameraTransform;
    public float speed = 5f;
    public float deceleration = 5f;
    public Animator playerAnim;

    private Vector3 movementDirection;
    private CustomPhysics motor;
    private bool canMove = true;

    void Awake()
    {
        motor = GetComponent<CustomPhysics>();
        input ??= new PlayerInput();

        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    void Update()
    {
        if (canMove)
        {
            HandleInput();

            // Detect input stop and notify physics
            bool noInput = Mathf.Abs(input.GetAxis("Horizontal")) < 0.01f &&
                           Mathf.Abs(input.GetAxis("Vertical")) < 0.01f;

            if (noInput)
            {
                motor.OnInputStopped();
                Debug.Log("input stopped");
            }
        }
    }

    void FixedUpdate()
    {
        if (!canMove) return;

        if (movementDirection.magnitude > 0)
        {
            motor.Move(movementDirection, speed);
        }
        else
        {
            motor.Decelerate(deceleration);
        }
    }

    public void HandleInput()
    {
        float moveX = input.GetAxis("Horizontal");
        float moveZ = input.GetAxis("Vertical");

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0;
        right.y = 0;

        forward.Normalize();
        right.Normalize();

        movementDirection = (forward * moveZ + right * moveX).normalized;
        playerAnim.SetBool("Walk", movementDirection.magnitude > 0.1f);
    }

    public void DisableMovement()
    {
        canMove = false;
        motor.Stop();
        playerAnim.SetBool("Walk", false);
    }

    public void EnableMovement()
    {
        canMove = true;
    }
}
