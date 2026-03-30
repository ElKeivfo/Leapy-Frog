using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class PipeMoveScript : MonoBehaviour
{


    public float moveSpeed = 5;

    public float deadZone = -10;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame 
    void Update()
    {//vector 3 because (x,y,z) coordinates 
        //time.deltatime ensures multiplication happens the same no matter the frame rate
        transform.position = transform.position + (Vector3.left * moveSpeed) * Time.deltaTime;


        //we are using this to delete any pipes that are in this dead zone in order to not create redundant pipes
        if (transform.position.x < deadZone)
        {
            Debug.Log("Pipe Deleted");
            Destroy(gameObject);
        }
    }
}
