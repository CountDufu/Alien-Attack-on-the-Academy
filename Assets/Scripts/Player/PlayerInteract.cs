using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerInteract : MonoBehaviour
{
    private Camera cam;     //Creates the variable cam
    [SerializeField]    //This means the distance is now visible in the inspector
    private float distance = 3f;    //Sets the distance to be 3f
    [SerializeField]
    private LayerMask mask;     //Creates a layermask
    private PlayerUI playerUI;  //Creates a variables named PLayerUI of the PlayerUI class
    private InputManager inputManager;  //This variable references the Input Manager

    void Start()
    {
        cam = GetComponent<PlayerLook>().cam;   //Asasigns the cam the value
                                                //(the direction in which the player is looking)

        playerUI = GetComponent<PlayerUI>();    //Returns the playerUI object found on the player

        inputManager = GetComponent<InputManager>();    //The variable input manager is assigned at start
    }

    //This creates a new ray starting at the position of the cam, and shooting forwards
    void Update()
    {

        playerUI.UpdateText(string.Empty);  //Sets the playerUI text to nothing (when looking away from interactable)
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        Debug.DrawRay(ray.origin, ray.direction * distance);    //This shows in the logs the starting pos.
                                                                //and distance ray travels

        RaycastHit hitInfo; //variable which stores the info about raycast collision
        if(Physics.Raycast(ray, out hitInfo, distance, mask))
        {
            if (hitInfo.collider.GetComponent<Interactable>() != null)      //If the raycast touches something interactable:
            {

                Interactable interactable = hitInfo.collider.GetComponent<Interactable>();  //Temperary variable as this statement will be used a lot
                //This updates the Prompt message so that it shows whenever a raycast hits an interactable 
                playerUI.UpdateText(interactable.promptMessage);


                if (inputManager.onFoot.Interact.triggered) //When the player triggers the interaction action, this statement will become true
                {
                    interactable.BaseInteract();    //This calls the base interact bethod from before
                }
                                                                                          
            }
        }    
    }
}
