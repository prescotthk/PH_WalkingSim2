using UnityEngine;

public class Moving : MonoBehaviour
{
    // Variables
    public float speed = 0.1f;
    public string name = "Mimi";
    public Vector3 targetPosition;
    // do you want this object to move between two points
    public bool backFourth = false;
    // is this going straight (towards the end)
    private bool straight = true;
    private float strt = 0f;
    private float end = 0f;

    Vector2 twoDeePosition;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //starting x value (starting point) 
        strt = transform.position.x;
        //ending x value (ending point)
        end = targetPosition.x;
        //if this object is supposed to move between two points
        if(backFourth)
        {
            //starting speed is set at a random value between 0.45f and 0.5f
            speed = Random.Range(0.45f,0.5f);
        }

    }

    // Update is called once per frame
    void Update()
    {
        //move object towards target position
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed*Time.deltaTime);

        //checking if an object is supposed to be going back and fourth
        if (backFourth)
        {
            //if it's going straight (towards the end position)
            if(straight)
            {
                //if the current x position is equal to the target position x value (end position x)
                if(transform.position.x == targetPosition.x)
                {
                    //change the target x position to the start x position value
                    targetPosition.x = strt;
                    //rotate the object 180 degrees to face the new target x position
                    transform.rotation = Quaternion.Euler(90,0,180);
                    //change from going to end position to going to start position
                    straight = false;
                    //change the speed
                    speed = Random.Range(1.0f,1.5f);
                }   
            }
            //if it is not going straight (straight = false)
            else
            {
                //if the current x position is equal to the target position x value (start position x)
                if(transform.position.x == strt)
                    {
                        //change the target x position to the end x position value
                        targetPosition.x = end;
                        //rotate the object 180 degrees to face the new target x position
                        transform.rotation = Quaternion.Euler(90,0,00);
                        //change from going to start position to going to end position
                        straight = true;
                        //change the speed
                        speed = Random.Range(1.0f,1.5f);
                    }   
            }   

        }
    }
}
