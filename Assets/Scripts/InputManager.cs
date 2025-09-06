using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;  //This allows the script to interact with the Unity Input System

public class InputManager : MonoBehaviour
{
    private PlayerInput playerInput;    //This is referencing the C# Class Player Input
    public PlayerInput.OnFootActions onFoot;   //This is referencing the On Foot action map

    //motor is given under the Properties of the PLayerMotor script (the class which I've already created)
    private PlayerMotor motor;

    //The variable look is assigned to the PlayerLook class
    private PlayerLook look;


    void Awake()        //This is called when the script instance is being loaded
    {
        playerInput = new PlayerInput();    //Defining the variable Player Input (what the player inputs)

        onFoot = playerInput.OnFoot;        //On foot is declared with the input from the 'on foot' action map

        motor = GetComponent<PlayerMotor>();    //The motor variable is assigned to the class

        look = GetComponent<PlayerLook>();      //The look variable is assigned to the class

        onFoot.Jump.performed += ctx => motor.jump();   //Any time the jump method is performed, our motor.jump function is called 

        onFoot.Crouch.performed += ctx => motor.Crouch();   //When 'Crouch' is performed, the crouch function is called

        onFoot.Sprint.performed += ctx => motor.Sprint();   //When 'Sprint' is performed, the sprint function is called

    }

    //This method's name was changed to FixedUpdate to occur every frame
    void FixedUpdate()
    {
        //This tells the playerMotor to move based on the value from the movement action
        motor.ProcessMove(onFoot.Movement.ReadValue<Vector2>());
    }

    private void LateUpdate()
    {
        //Pasing in look action to the playerLook script
        look.ProcessLook(onFoot.Look.ReadValue<Vector2>());
    }

    private void OnEnable()
    {
        onFoot.Enable();        //This enables onFoot for when the player is touching ground
    }

    private void OnDisable()
    {
        onFoot.Disable();       //This disables onFoot for when the player is touching ground
    }

}
