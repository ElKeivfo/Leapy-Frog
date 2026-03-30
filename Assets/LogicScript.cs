using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class LogicScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //this script keeps track of high level information like the player's score it will have various meta level functions that we can run
    public int playerScore;
    public Text scoreText;
    public GameObject gameOverScreen;


    //to reun this function from Unity itself
    [ContextMenu("Increase score")]
    public void addScore(int scoreToAdd)
    {//add 1 to the score
        playerScore = playerScore + scoreToAdd;
        //changes the scoretext in UI
        //text box is looking for a string but it is integer so we convert it to a string
        scoreText.text = playerScore.ToString();
    }

    public  void restartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void gameOver()
    {//we want this to trigger when the bird crashes into a pipe
        gameOverScreen.SetActive(true);
    }
}
