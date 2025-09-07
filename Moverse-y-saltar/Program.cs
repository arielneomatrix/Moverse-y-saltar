using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using static System.Runtime.CompilerServices.RuntimeHelpers;

public class Juegodeplataforma : MonoBehaviour
{
    public Rigidbody2D rigidbody;


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        { rigidbody.AddForce(Vector2.up * 10, ForceMode2D.Impulse); }
        // Con esta linea tiene instrucciones para ordernar al jugador saltar

        rigidbody.velocity = new Vector2(Input.GetAxis("Horizontal") * 10, rigidbody.velocity.y);
        //Con esta linea tiene instrucciones para mover al personaje.
    }
}
