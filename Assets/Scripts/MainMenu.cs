using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;  //Allows me to use the build index

public class MainMenu : MonoBehaviour
{
    public bool easyDifficulty = false;     //These four boolean variables will determine the difficulty, and scale 
    public bool mediumDifficulty = false;   //Different aspects of the game accordingly
    public bool hardDifficulty = false;
    public bool nightmareDifficulty = false;
    public void Play()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);   //This loads the next scene once the play button is pressed
    }
    public void ExitGame()
    {
        Application.Quit(); //Literally quits the game
        Debug.Log("Player has quit");   //Logs the fact the player has quit
    }
    public void EasyMode()
    {
        easyDifficulty = true;      //When easy mode is selected, the easy difficulty is true
    }
    public void MediumMode()
    {
        mediumDifficulty = true;    //When medium mode is selected, the medium difficulty is true
    }
    public void HardMode()
    {
        hardDifficulty = true;      //When hard mode is selected, the hard difficulty is true
    }
    public void NightmareMode()
    {
        nightmareDifficulty = true; //When nightmare mode is selected, the nightmare difficulty is true
    }
}
