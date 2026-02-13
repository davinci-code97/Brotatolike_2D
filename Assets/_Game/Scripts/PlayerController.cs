using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private FloatingJoystick joystick;

    [SerializeField] private Rigidbody2D rb;

    [SerializeField] private float moveSpeed;

    private Vector2 moveDirection;

    void Start()
    {
        
    }

    void Update()
    {
        moveDirection = joystick.Direction;
    }

    private void FixedUpdate() {
        rb.velocity = moveDirection * moveSpeed;
    }
}
