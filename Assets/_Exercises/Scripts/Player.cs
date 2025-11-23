using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private float _jumpForce;
    private float _movement;
    private bool isJumping;
    Vector2 _vet; //Dichiaro un vettore per MovePosition
    void Start()
    {
        if( _rb == null)
        {
            _rb = GetComponent<Rigidbody2D>();
        }
    }

    private void FixedUpdate()
    {
        Vector2 _jump = new Vector2(0, 1);
        //_rb.MovePosition(_rb.position + (_vet * Time.deltaTime)); //Chiedere ai prof
        if (isJumping)
        {
            _rb.velocity = new Vector2(_movement, _jumpForce);
            isJumping = false; //Reset
        }
        else
        {
            _rb.velocity = new Vector2(_movement * _speed, _rb.velocity.y);
            //_rb.velocity.y cosi facendo dico alla macchina utilizza le coordinate y ma non toccarle
        }
    }

    void Update()
    {
        JumpingCheck();
        _movement = Input.GetAxis("Horizontal"); //Cosi dato che va in un solo asse
        //_vet.x = _movement * _speed;
        //_vet.y = _rb.position.y;
        //Una volta stabilito il movement, diro' che il mio vettore IN ASSE X sara' uguale ad esso.
        // Mantieni velocita' costante su y basandoti sulla gravita'.
    }

    void JumpingCheck()
    {
        if (Input.GetButtonDown("Jump"))
        {
            isJumping = true;
        }
    }
}
