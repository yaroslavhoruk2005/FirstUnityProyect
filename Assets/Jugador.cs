using UnityEngine;
using UnityEngine.InputSystem;

public class Jugador : MonoBehaviour
{

    private Rigidbody rb;
    public float velocidad = 5;
    public Vector2 moveInput;
    private float movementX;
    private float movementY;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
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
        //rb.AddForce(movement * velocidad);
    }
}
/*
// Update is called once per frame
    void Update()
    {
        
    }
    */