using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLook : MonoBehaviour
{    

    //Defines cam variables within camera class, and sets the rotation of the camera to 0
    public Camera cam;
    private float xRotation = 0f;
      
    //This sets the x and y sensitivity to 30
    public float xSensitivity = 30f;
    public float ySensitivity = 30f;

    //This takes the X and Y co-ordinate for the input

    private void Start()
    {
        //This locks the cursor to the middle of the screen, and makes it invisible
        Cursor.lockState = CursorLockMode.Locked;
    }


    public void ProcessLook(Vector2 input)
    {
        float mouseX = input.x;
        float mouseY = input.y;

        //This calculates the camera rotation for looking up and down
        xRotation -= (mouseY * Time.deltaTime) * ySensitivity;

        //This clamps the rotation so the camera doesn't turn too far
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);  

        //The lines of code above are applied to the camera transform
        cam.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        
        //Rotates the player to look left and right
        transform.Rotate(Vector3.up * (mouseX * Time.deltaTime) * xSensitivity);


    }
}
