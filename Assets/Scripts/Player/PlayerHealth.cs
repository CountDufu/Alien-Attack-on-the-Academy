using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    GameObject enemyBullet; //Creates a reference to the enemy bullet

    //Creates variables for the max and current player health 
    public int maxHealth = 100;
    public int currentHealth;


    void Start()
    {
        //The current health is at max once the game starts
        currentHealth = maxHealth;
    }

    void TakeDamage(int amount)
    {
        currentHealth -= amount;

        if(currentHealth <= 0)
        {
               //This will be a function later on when the player dies (showing death screen etc)
        }
    }

}
