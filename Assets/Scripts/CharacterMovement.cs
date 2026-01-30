using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    CharacterController characterController;

    public float movespeed = 5f;
    private Vector3 moveDirection;

    public bool canJump = false;


    // Start is called before the first frame update
    void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    void HandleGrounded()
    {
        if (characterController != null)
        {
            if (characterController.isGrounded)
            {
                canJump = true;
            }
            else
            {
                canJump = false;
            }
        }
    }

    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (canJump)
            {
                characterController.Move(Vector3.up * .5f);
                canJump = false;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        moveDirection.Normalize();
        moveDirection.y = -1f;
        HandleGrounded();
        HandleInput();
        characterController.Move(moveDirection * movespeed * Time.deltaTime);
    }
    public void AddMoveInput(float forwardInput, float rightInput)
    {
        Vector3 forward = Camera.main.transform.forward;
        Vector3 right = Camera.main.transform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        moveDirection = (forwardInput * forward) + (rightInput * right);
    }
}
