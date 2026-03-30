using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMov : MonoBehaviour
{
    [SerializeField] private float _speed = 5f;
    private Rigidbody2D _rb;
    private float vertical;
    private float horizontal;
    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }
    private void Update()
    {
        MovePlayer();
        vertical = Input.GetAxisRaw("Vertical");
        horizontal = Input.GetAxisRaw("Horizontal");
    }
    private void MovePlayer()
    {
        Vector2 input = new Vector2(horizontal, vertical);

        if (input.magnitude > 1)
        {
            input.Normalize();
            _rb.velocity = input * _speed;
        }
        else
        {
            _rb.velocity = input * _speed;
        }

    }
}
