using UnityEngine;

public class control : MonoBehaviour
{
    public float maxTilt=10f;
    public float tiltSpeed=10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {float x_rotation =Input.GetAxis("Vertical")*tiltSpeed*Time.deltaTime;
    float z_rotation = Input.GetAxis("Horizontal")*maxTilt * Time.deltaTime;

    transform.Rotate(x_rotation,0,-z_rotation); 
        
    }
}
