using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float sensitivityX;
    public float sensitivityY;

    public Transform orientation;

    private float rotationX;
    private float rotationY;

    void Start()
    {
        //Centering Mouse and making mouse invisible
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        //Getting mouse input
        float mouseX = Input.GetAxis("Mouse X") * sensitivityX * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivityY * Time.deltaTime;
        
        //Adding rotation
        rotationY += mouseX;
        rotationX -= mouseY;
        //Locking rotation so you can't look in unnatural ways
        rotationX = Mathf.Clamp(rotationX, -90, 90);
        
        //Rotate camera
        transform.rotation = Quaternion.Euler(rotationX, rotationY, 0);
        
        //Rotate camera orientation
        orientation.localRotation = Quaternion.Euler(0, rotationY, 0);
        
    }
}
