using System.Collections;

using System.Collections.Generic;

using UnityEngine;

public class FrogScript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float jumpStrength;
    public AudioSource jumpSound; // Drag your SoundManager object here in the Inspector
    //refernece to another script
    public LogicScript logic;
    public bool frogIsAlive = true;
    public AudioSource loseSound; // Drag your SoundManager object here in the Inspector



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        //this will look for the first game object in the hierarchy with the tag Logic
        //as soon as a pipe spawns it will look through the hierarchy with game object with the tag logic then it will look through the objects components for the script of the class Logic Script
        ////if it finds one it will put it in the reference slot
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();


    }

    // Update is called once per frame
    void Update()
    {
        //every frame the game checks if the space bar has been pressed. If yes, the frog will leap up 
        if (Input.GetKeyDown(KeyCode.Space) == true && frogIsAlive == true)
        {
            myRigidbody.linearVelocity = Vector2.up * 10;// jumpStrength;
            jumpSound.Play();
        }
        
        
        
    }

    
    private void OnCollisionEnter2D(Collision2D collision)
    {//because pipes are solid objects and not meant to be triggers
        //when that collision occurs trigger the game over script with 
        // Play the sound!
        loseSound.Play();
        logic.gameOver();
        frogIsAlive = false;

    }
}
