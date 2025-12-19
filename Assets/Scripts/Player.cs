using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class Player : MonoBehaviour
{
    private Rigidbody rb;
    [SerializeField] private float fuerza; 
    [SerializeField] private float InteractionRadius;
    [SerializeField] private float jumpforce;  
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Jump();
        }
    }

    private void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        rb.AddForce(new Vector3(h, 0, v).normalized * fuerza, ForceMode.Force);
        
    }
    //salto
    private void Jump()
    {
        if (Physics.Raycast(transform.position, Vector3.down, transform.localScale.y + 0.1f))
        {
            rb.AddForce(new Vector3(0, jumpforce, 0), ForceMode.Impulse);
        }
        
        
    }

   
}
