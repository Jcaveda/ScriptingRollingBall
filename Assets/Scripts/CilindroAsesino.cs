using UnityEngine;

public class CilindroAsesino : MonoBehaviour
{
    [SerializeField] private float rotationspeed;
    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
    }

    // Update is called once per frame
    void Update()
    {
        rb.AddTorque(new Vector3(0, rotationspeed, 0) * rotationspeed, ForceMode.VelocityChange);
    }
}
