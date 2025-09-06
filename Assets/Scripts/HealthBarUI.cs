using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{

    //Referencing the playerHealth script - variable called plaeyrHealth
    public PlayerHealth playerHealth;
    public Image fillImage;     //Creates variable to fill the image
    private Slider slider;    //Creates variable for the slider
   


    void Awake()
    {
        slider = GetComponent<Slider>();  //References the slider component
    }

    void Update()
    {
        //The slider goes up to 100 so the current health upon launch is 100
        float fillValue = playerHealth.currentHealth;

        //The fill value becomes the value of the slider
        slider.value = fillValue;

        if(fillValue <= slider.minValue)
        {
            fillImage.enabled = false;  //When the health reaches zero, the green bar will disappear completely (fixes UI issue)
        }

        if (fillValue > slider.minValue && !fillImage.enabled)
        {
            fillImage.enabled = true;
            fillImage.fillAmount = fillValue;
        }

        

        if (fillValue <= slider.maxValue / 5)
        { 
            fillImage.color = Color.red;    //Once the player reaches a critical health, the health bar turns red
        }
        else if(fillValue > slider.maxValue / 5)
        {
            fillImage.color = Color.green;
        }

        

        


    }
}
