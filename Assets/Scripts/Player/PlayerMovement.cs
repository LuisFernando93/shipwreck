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

    private float _gravity = -9.81f;
    private float _gravityVelocity;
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

    private void MovePlayer()
    {
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 horizontalMoveDirection = forward * _moveInput.y + right * _moveInput.x;

        CalculateGravity();
        _moveDirection = horizontalMoveDirection;

        Vector3 finalMoviment = _moveDirection;
        finalMoviment.y = _gravityVelocity;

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

    private void CalculateGravity()
    {
        if(controller.isGrounded && _gravityVelocity < 0f)
        {
            _gravityVelocity = -1f;
        } else
        {
            _gravityVelocity += _gravity * gravityMultiplier * Time.deltaTime;
        } 
    }
}
