using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Interactable : MonoBehaviour      //Abstract will allow me to create different subclassses
                                                        //which will gain the functions of this script (inheritance)
{
    public string promptMessage;    //This is the message displayed when looking at interactable object

    public void BaseInteract()
    {
        Interact(); //This interaction will be called by baseInteract, which will be called from player script
    }
    protected virtual void Interact()
    {
        //This code has nothing in it, but it will be overriten by subclasses
    }
}
