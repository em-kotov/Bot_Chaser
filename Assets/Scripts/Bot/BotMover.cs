using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BotMover : MonoBehaviour
{
    [SerializeField] private float _speed = 3f;
    [SerializeField] private float _minDistance = 2f;
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private Transform _player;

    private float _verticalVelocity;
    private float _zeroVelocity = 0f;

    private void Start()
    {
        if (_rigidbody == null)
        {
            throw new ArgumentNullException(nameof(_rigidbody));
        }

        if (_player == null)
        {
            throw new ArgumentNullException(nameof(_player));
        }
    }

    private void Update()
    {
        if (_rigidbody == null || _player == null)
        {
            return;
        }

        Move();
    }

    private void Move()
    {
        transform.LookAt(_player);
        _verticalVelocity = _rigidbody.linearVelocity.y;

        if (transform.position.IsEnoughClose(_player.position, _minDistance))
        {
            _rigidbody.linearVelocity = new Vector3(_zeroVelocity, _verticalVelocity, _zeroVelocity);
            return;
        }

        Vector3 directionToPlayer = _player.position - transform.position;
        directionToPlayer = directionToPlayer.normalized * _speed;
        _rigidbody.linearVelocity = new Vector3(directionToPlayer.x, _verticalVelocity, directionToPlayer.z);
    }
}
