using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class wasd : MonoBehaviour
{

    [SerializeField] private Rigidbody rb;
    [SerializeField] private float force;
    int r = 0;
    void Start()
    { 

    }

    private void Update()
    {

        if (Input.GetKeyUp(KeyCode.W))
        {
            rb.AddForce(Vector3.forward * force, ForceMode.Impulse);
        }
        if (Input.GetKeyUp(KeyCode.D))
        {
            rb.AddForce(Vector3.right * force, ForceMode.Impulse);
        }
        if (Input.GetKeyUp(KeyCode.S))
        {
            rb.AddForce(Vector3.back * force, ForceMode.Impulse);
        }
        if (Input.GetKeyUp(KeyCode.A))
        {
            rb.AddForce(Vector3.left * force, ForceMode.Impulse);
        }
        if (Input.GetKeyUp(KeyCode.Q))
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        if (Input.GetKeyUp(KeyCode.Space))
        {
            if (r >= 1)
            {
                rb.AddForce(Vector3.up * force, ForceMode.Impulse);
                r++;
            }

        }
    }
   private void OnTriggerEnter(Collider other)
   {
        if (other.gameObject.name == "thea")
        {
            r = 0;
        }
   }
    

}