using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using static Unity.VisualScripting.Member;

public class wasd2 : MonoBehaviour
{        
    [SerializeField] private Rigidbody rb;
    private Vector3 moveInput;
    private bool activeMove;
    [SerializeField] private float Force;
    int y = 0;
    // Start is called before the first frame update
    private void Start()
    {

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (activeMove)
        {


            rb.AddForce(moveInput * 5, ForceMode.Force);

        }



    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("ground"))
        {
            activeMove = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("ground"))
        {
            activeMove = true;
        }
        if (other.CompareTag("bad"))
        {
            print("bad");
        }
        if (other.CompareTag("good"))
        {
            print("good");
        }

    }
    private void Update()
    {
        if (Input.GetKeyUp(KeyCode.Space))
        {
          if(activeMove)
            {
                rb.AddForce(Vector3.up * Force, ForceMode.Impulse);
            }


        }
        if (activeMove)
        {
            float x = Input.GetAxis("Horizontal");
            float z = Input.GetAxis("Vertical");
            moveInput = new Vector3(x, 0f, z).normalized;
        }

       

 
    } 
    
}