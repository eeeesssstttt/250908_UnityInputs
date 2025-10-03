using UnityEngine;
using UnityEngine.InputSystem;

public class InputMethod1DirectDeviceInput : MonoBehaviour
{
    [SerializeField] private int speed = 2;

    // // private Vector3 speed = Vector3.zero;

    private void Start()
    {
        GetComponent<Renderer>().material.color = Color.red;
    }

    private void Update()
    {
        // // transform.position = transform.position + speed * Time.deltaTime;

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        float movement = 0; // reset to zero every frame.

        if (keyboard.rightArrowKey.isPressed) movement += 1;

        if (keyboard.leftArrowKey.isPressed) movement -= 1;

        transform.position += Vector3.right * movement * speed * Time.deltaTime;

        // if (keyboard.leftArrowKey.isPressed)
        // {
        //     Debug.Log("LEFT");
        //     // // speed += Vector3.left;
        //     transform.position = transform.position + Vector3.left * speed * Time.deltaTime;
        // }

        // if (keyboard.rightArrowKey.isPressed)
        // {
        //     Debug.Log("RIGHT");
        //     // // speed += Vector3.right;
        //     transform.position = transform.position + Vector3.right * speed * Time.deltaTime;
        // }

        // // if (keyboard.leftArrowKey.wasReleasedThisFrame || keyboard.rightArrowKey.wasReleasedThisFrame)
        // // {
        // //     speed = Vector3.zero;
        // // }


    }
}
