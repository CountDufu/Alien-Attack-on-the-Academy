using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;    //Allows me to edit text

public class PlayerUI : MonoBehaviour   
{

    [SerializeField]
    private TextMeshProUGUI doorPromptText; //New variable to hold the doorPromptText
    
   
    void Start()
    {
        
    }

    //Method is called taking message as a parameter, which is assigned to the prompt text
    public void UpdateText(string doorPromptMessage)   
    {
        doorPromptText.text = doorPromptMessage;
    }
}
