using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMover : MonoBehaviour
{
    private const float _groundedVerticalForce = -0.1f;
    private const float _zeroVelocity = 0f;

    [SerializeField] private float _speed = 6f;
    [SerializeField] private float _fallSpeedMultiplier = 4f;
    [SerializeField] private CharacterController _controller;
    [SerializeField] private Transform _player;

    private Vector3 _moveInput;
    private float _verticalVelocity;

    private void Start()
    {
        if (_player == null)
        {
            _player = transform;
        }

        if (_controller == null)
        {
            throw new ArgumentNullException(nameof(_controller));
        }
    }

    private void Update()
    {
        if (_controller != null)
        {
            HandleInput();
            Move();
        }
    }

    private void HandleInput()
    {
        _moveInput = new Vector3(Input.GetAxis("Horizontal"), _zeroVelocity, Input.GetAxis("Vertical"));
    }

    private void Move()
    {
        Vector3 motion = _speed * Time.deltaTime * _moveInput;
        motion.y = GetVerticalVelocity();
        _controller.Move(motion);
    }

    private float GetVerticalVelocity()
    {
        if (_controller.isGrounded)
        {
            _verticalVelocity = _groundedVerticalForce;
        }
        else
        {
            _verticalVelocity += Physics.gravity.y * _fallSpeedMultiplier * Time.deltaTime;
        }

        return _verticalVelocity * Time.deltaTime;
    }
}
