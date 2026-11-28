using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class task1 : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float force;

    private void Start()
    {
        rb.AddForce(Vector3.up * force, ForceMode.Impulse);

    }

}

