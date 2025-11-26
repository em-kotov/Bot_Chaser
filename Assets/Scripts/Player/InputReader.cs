using UnityEngine;

public class InputReader : MonoBehaviour
{
    private float _zeroVelocity = 0f;

    public Vector3 GetDirection()
    {
        return new Vector3(Input.GetAxis("Horizontal"), _zeroVelocity, Input.GetAxis("Vertical"));
    }
}
