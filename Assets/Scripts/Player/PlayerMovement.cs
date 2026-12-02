using Unity.Mathematics.Geometry;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float gravityMultiplier = 1f;
    [SerializeField] private float jumpHeight = 1f;

    private float _gravity = -9.81f;
    private float _verticalVelocity;
    private bool _jumpRequested = false;
    private Vector2 _moveInput;
    private Vector3 _moveDirection;

    CharacterController controller;
    Player player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        controller = GetComponent<CharacterController>();
        player = GetComponent<Player>();
    }

    // Update is called once per frame
    void Update()
    {
        if (player.playerClimb.isClimbing)
        {
            if (!player.playerClimb.isRotated) player.playerClimb.RotateToClimb(rotationSpeed);
            player.playerClimb.ClimbMovement(_moveInput);
        } else
        {
            MovePlayer();
            RotatePlayer();
        }

    }

    public void OnMove(InputAction.CallbackContext context)
    {
        _moveInput = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            _jumpRequested = true;
        }
    }

    private void MovePlayer()
    {
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 horizontalMoveDirection = forward * _moveInput.y + right * _moveInput.x;

        CalculateVerticalVelocity();
        _moveDirection = horizontalMoveDirection;

        Vector3 finalMoviment = _moveDirection;
        finalMoviment.y = _verticalVelocity;

        controller.Move(finalMoviment * moveSpeed * Time.deltaTime);
    }

    private void RotatePlayer()
    {
        if (_moveDirection.sqrMagnitude > 0.001f)
        {
            Quaternion toRotation = Quaternion.LookRotation(_moveDirection, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, toRotation, rotationSpeed * Time.deltaTime);
        }
    }

    private void CalculateVerticalVelocity()
    {
        if (controller.isGrounded && _jumpRequested)
        {
            _verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * _gravity);       
        }
        _jumpRequested = false;

        if (controller.isGrounded && _verticalVelocity < 0f)
        {
            _verticalVelocity = -1f;
        } else
        {
            _verticalVelocity += _gravity * gravityMultiplier * Time.deltaTime;
        } 
    }
}
