using UnityEngine;
using UnityEngine.InputSystem;

public class InputMethod3 : MonoBehaviour
{
    [SerializeField] private InputActionAsset actions;

    // private InputAction move;
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference jump;

    private void OnEnable()
    {
        actions.FindActionMap("Player").Enable();
    }

    private void OnDisable()
    {
        actions.FindActionMap("Player").Disable();
    }

    // private void Start()
    // {
    //     move = actions.FindActionMap("Player").FindAction("Move");

    // }

    private void Update()
    {
        move.action.ReadValue<Vector2>();
    }
}
