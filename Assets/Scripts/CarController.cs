using UnityEngine;
using UnityEngine.InputSystem;

public class CarController : MonoBehaviour
{
    public WheelCollider frontLeft, frontRight;
    public WheelCollider backLeft, backRight;

    public float motorForce = 1200f;
    public float angle = 30f;

    [SerializeField] private float acceleration;
    [SerializeField] private float direction;

    void Update()
    {
        // Acceleration
        if (Keyboard.current.upArrowKey.isPressed)
            acceleration = 1f;
        else if (Keyboard.current.downArrowKey.isPressed)
            acceleration = -1f;
        else
            acceleration = 0f;

        // Direction
        if (Keyboard.current.rightArrowKey.isPressed)
            direction = 1f;
        else if (Keyboard.current.leftArrowKey.isPressed)
            direction = -1f;
        else
            direction = 0f;
    }
}