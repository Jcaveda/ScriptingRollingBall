using UnityEngine;

public class GoldenCube : MonoBehaviour
{
    [SerializeField] private float rotationSpeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(new Vector3(0, 1, 0) * 5 * Time.deltaTime, Space.World);
    }
}
