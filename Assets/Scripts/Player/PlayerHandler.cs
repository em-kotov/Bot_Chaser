using System;
using UnityEngine;

public class PlayerHandler : MonoBehaviour
{
    [SerializeField] private Mover _mover;
    [SerializeField] private InputReader _inputReader;

    private void Start()
    {
        if (_mover == null)
        {
            throw new ArgumentNullException(nameof(_mover));
        }

        if (_inputReader == null)
        {
            throw new ArgumentNullException(nameof(_inputReader));
        }
    }

    private void Update()
    {
        if (_mover == null || _inputReader == null)
        {
            return;
        }

        _mover.Move(_inputReader.GetDirection());
    }
}
