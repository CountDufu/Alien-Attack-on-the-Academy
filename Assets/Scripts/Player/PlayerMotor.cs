using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class PlayerMotor : MonoBehaviour
{
    //Variable controller assigned under the CharacterController class.
    //This allows the controller variable to have movement and be affected by collisions
    private CharacterController controller;  
    

    private Vector3 playerVelocity;     //playerVelocity has been assigned a Vector value (undefined for now)        
    public float speed = 5f;            //speed set to 5       

    private bool isGrounded;            //Variable which determines whether the player is touching the ground
    public float gravity = -9.8f;       //Gravity is assigned the gravity constant 9.8ms^-2 downwards

    public float jumpHeight = 1f;       //This stores the height of the jump

    bool crouching = false;             //This boolean is false when the player isn't crouching

    float crouchTimer = 1;              //Sets the duration of the crouch (whilst only pressing CTRL) to 1 second

    bool lerpCrouch = false;            //This will be used to determine how smooth the crouching is (linear interpolation)

    bool sprinting = false;             //Simply when the player is not sprinting (holding LSHIFT), this value is set to false

    

    //When program starts, the controller will get the input from the user
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    
    void Update()
    {
        //Every single frame, the grounded bool is set whether the player is grounded 
        isGrounded = controller.isGrounded;

        //This method allows the player to crouch for 1 second when the crouching input occurs
        if (lerpCrouch)
        {
            crouchTimer += Time.deltaTime;  //The crouch timer is set to the original timer and the time interval
            float p = crouchTimer / 1;      //The crouchTimer is then assigned to the variable p
            p *= p;                         //This sets the variable p to p^2
            if (crouching)
            {
                controller.height = Mathf.Lerp(controller.height, 1, p);    //When the player crouches, the height of the controller attribute decrease
                speed = 2f;                        //The player's speed is decreased slightly when the player is crouching and walking
            }
            else
            {
                controller.height = Mathf.Lerp(controller.height, 2, p);    //When the player doesn't crouch, the controler height is normal#
                speed = 5f;                        //The player's speed returns to normal once they stop crouching
            }

            if (p > 1)
            {
                lerpCrouch = false;     //If the value crouch timer is greater than 1, then the player is not crouching anymore
                crouchTimer = 0f;       //The crouch timer is set to 0
            }
        }
        

    }

    //This method receives inputs from InputManager script and apply them to characterController
    public void ProcessMove(Vector2 input)
    {
        //Sets the velocity of moveDirection to zero, until an X or Y(z in 3D plane) input occurs, in which the velocity changes
        Vector3 moveDirection = Vector3.zero;
        moveDirection.x = input.x;

        //This grabs Y component of 2D vector and applies it to a 3D plane (Z is forwards/backwards)
        moveDirection.z = input.y;

        //This will move the player in the direction of the input, along with the speed they desired
        controller.Move(transform.TransformDirection(moveDirection) * speed * Time.deltaTime);

        //This applies a constant downward force to the player (gravity), even when they are grounded (on the floor)
        playerVelocity.y += gravity * Time.deltaTime;

        if (isGrounded && playerVelocity.y < 0) 
        {
            playerVelocity.y = -2f;             //When the player is on the floor, their weight is a set value, meaning they have the potential to jump
        }
        
        //These lines test the gravity, and record the bug in the logs
        controller.Move(playerVelocity * Time.deltaTime);
        
    }

    public void jump()
    {
        if (isGrounded) 
        {
            playerVelocity.y = Mathf.Sqrt(jumpHeight * -3.0f * gravity);       //This is the method which actually changes the y velocity (makes the player jump)
        }

    }
    public void Crouch()
    {
        crouching = !crouching;     //When the player crouches, the crouching value is set to true
        crouchTimer = 0;            //The timer is 0
        lerpCrouch = true;          //The lerpCrouch is set to true to ensure a smooth crouch 
    }
      
    public void Sprint()
    {
        sprinting = !sprinting;     //During the Sprinting method, the sprinting boolean is set to true
        if (sprinting)
        {
            speed = 12;          //This adjusts the speed of the player so they run faster when sprinting
        }
        else
        {
            speed = 5;
        }
    }
}
