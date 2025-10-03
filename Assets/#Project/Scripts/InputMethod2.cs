using UnityEngine;
using UnityEngine.InputSystem;

public class InputMethod2 : MonoBehaviour
{

    [SerializeField] private InputAction jump;
    [SerializeField] private InputAction move;

    private void OnEnable()
    {
        jump.Enable();
        move.Enable();
    }

    private void OnDisable()
    {
        jump.Disable();
        move.Disable();
    }

    private void Start()
    {
        jump.performed += OnJump;
        // jump.performed += context => OnJump(context);
        // jump.performed += x => OnJump(x); retrieves context in a variable.
    }

    private void Update()
    {
        Vector2 movement = move.ReadValue<Vector2>();
        movement *= Time.deltaTime * 5f;
        transform.position += new Vector3(movement.x, 0, movement.y);
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        Debug.Log("JUMP");
    }
}
