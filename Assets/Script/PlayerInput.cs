using UnityEngine;
using UnityEngine.InputSystem;  

public class PlayerInput : MonoBehaviour
{
    private PlayerMovement movement;
    public Vector2 axis;

    void Awake()
    {
        movement = GetComponent<PlayerMovement>();
    }

    public void OnMove(InputValue value)
    {
        Vector2 rawAxis = value.Get<Vector2>();

        axis = new Vector2(rawAxis.x, 0);
    }

    public bool HasAxis()
    {
        return axis.x != 0 || axis.y != 0;
    }

    public void OnJump(InputValue value)
    {
        movement.Jump();
    }
}
