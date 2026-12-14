using UnityEngine;

public class Rotating : MonoBehaviour
{
    [Header("Assignables")]
    //the target
    public Transform target;

    [Header("Stats")]
    //rotation speed
    public float rotSpeed;    

    private void Update()
    {
        Visuals();
    }
    
    private void Visuals()
    {
        //get direction
        Vector3 dir = target.position - transform.position;

        //smooth rotation
        Quaternion rot = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir),rotSpeed * Time.deltaTime);
        //rot.x = 0;
        //rot.y = 0;
        
        //apply Rotation
        transform.rotation = rot;

    }

}


    
