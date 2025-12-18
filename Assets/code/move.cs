using System;
using UnityEngine;

public class move : MonoBehaviour
{
    private Rigidbody2D body;
    public float movespeed = 5f;
    public float jumpspeed = 10f;

    private void Start()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        float moveInput = Input.GetAxis("Horizontal");
        body.linearVelocity = new Vector2(moveInput * movespeed, body.linearVelocity.y);

        if (Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.W))
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, jumpspeed);
        }
    }
}
