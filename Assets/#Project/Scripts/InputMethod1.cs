using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class InputMethod1 : MonoBehaviour
{
    private Rigidbody rigidbody;
    private void Start()
    {
        GetComponent<Renderer>().material.color = Color.blue;
        rigidbody = GetComponent<Rigidbody>();
    }
    private void Update()
    {
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return; //no keyboard connected
            if (keyboard.downArrowKey.wasPressedThisFrame)
            {
                rigidbody.useGravity = true;
            }

            if (transform.position.y < -25)
            {
                transform.position = Vector3.up * 25;
            }
        }
    }
}
