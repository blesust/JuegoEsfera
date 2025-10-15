using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class JugadorController : MonoBehaviour
{
    private Rigidbody rb;
    public float velocidad = 5;
    public Vector2 moveInput;
    private float movementX;
    private float movementY;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnMove(InputValue movementValue)
    {
        moveInput = movementValue.Get<Vector2>();
        movementX = moveInput.x;
        movementY = moveInput.y; 
    }

    private void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.linearVelocity = movement * velocidad;
    }
}

