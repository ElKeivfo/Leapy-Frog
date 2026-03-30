using UnityEngine;

public class PipeMiddleScript : MonoBehaviour
{
    //refernece to another script
    public LogicScript logic;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {//this will look for the first game object in the hierarchy with the tag Logic
        //as soon as a pipe spawns it will look through the hierarchy with game object with the tag logic then it will look through the objects components for the script of the class Logic Script
        ////if it finds one it will put it in the reference slot
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //check if the collision that just happened was on the frog's layer which is 3 in Unity
        if (collision.gameObject.layer == 3){
            //is triggered when leaps moves past the gap between two pipes
            //here we increase the score by 1
            logic.addScore(1);
        }
        
        
    }
}
