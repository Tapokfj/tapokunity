using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class trigger : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float force;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }


    //private void OnTriggerEnter(Collider other)
    //{ 
    //  if (other.gameObject.name == "thea")
    //  {
    //      print("oi");
    //  }
    //}
    //private void OnTriggerStay(Collider other)
    //{
    //   if (other.gameObject.name == "thea")
    //   {
    //       print("hi");
    //   }
    //}

    //private void OnTriggerExit(Collider other)
    //{
    //    print("bye");
    //}

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "red")
        {

        }

        if (other.gameObject.name == "green")
        {
            print("good");
        }
    
    }
}