using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Timeline.TimelinePlaybackControls;
using UnityEngine.UI;

public class PlayerCollisions : MonoBehaviour
{
    public Canvas WINSCREEN;             //Creates a variable which stores the win screen
    Collider col;                    //Creates a variable which stores collider
    Rigidbody rb;                    //Creates a variable which stores rigidbody
    

    private void Start()
    {
        WINSCREEN.gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider collision)     //This method is called once a collision is detected
    {
        if (collision.gameObject.CompareTag("Win"))
        {
            WINSCREEN.gameObject.SetActive(true);       //If the collision is between the player and an object with the win tag, the win screen is set to active 
        }
       

    }



}
