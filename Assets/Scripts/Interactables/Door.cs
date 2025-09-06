using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : Interactable        //Inherits from Interactable class
{

    [SerializeField]
    private GameObject door;    //Creates vaariable door
    private bool doorOpen;      //Creates boolean statement 'doorOpen'


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
   
    //This is where the interaction will be designed using code
    protected override void Interact()
    {
        doorOpen = !doorOpen;   //Toggles between true and false

        door.GetComponent<Animator>().SetBool("isOpen", doorOpen);  //Sets the boolean 'IsOpen' to the value dictated by Interact()
    }
}
