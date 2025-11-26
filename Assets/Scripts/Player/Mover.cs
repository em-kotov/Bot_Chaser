using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Mover : MonoBehaviour
{
    [SerializeField] private float _speed = 6f;
    [SerializeField] private float _fallSpeedMultiplier = 4f;
    [SerializeField] private CharacterController _controller;

    private float _verticalVelocity;
    private float _groundedVerticalForce = -0.1f;

    private void Start()
    {
        if (_controller == null)
        {
            throw new ArgumentNullException(nameof(_controller));
        }
    }

    public void Move(Vector3 direction)
    {
        if (_controller == null)
        {
            return;
        }

        Vector3 motion = _speed * Time.deltaTime * direction;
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
