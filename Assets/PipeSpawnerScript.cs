using UnityEngine;
//spawn new versions of the pipe pre fab every few seconds
public class PipeSpawnerScript : MonoBehaviour
{//refernce to prefab in Unity
    public GameObject pipe;

    //make a timer, makes code sleep until timer reached
    public float spawnRate = 2;
    private float timer = 0;
    public float heightOffset = -1;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnPipe();
    }

    // Update is called once per frame
    void Update()
    {//spawn new game objects
        if (timer < spawnRate)
        {
            timer = timer + Time.deltaTime;
        }
        else
        {

            SpawnPipe();
            timer = 0;
        }


    }

    void SpawnPipe()
    {
        //we want the pipes to come out at random heights - this is max min height of pipes
        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset; 
        // transform.position is the position of the object holding the script
        Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint),0), transform.rotation);

    }

}
