using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{

    //Defines max and current health for alien
    public int maximumAlienHealth = 100;
    public int currentAlienHealth;

    void Start()
    {
        currentAlienHealth = maximumAlienHealth;    //At the start the max alien health is the current health
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void DamageEnemy(int damage)
    {

        currentAlienHealth -= damage;       //The damage is subtracted from the current alien health 

        if(currentAlienHealth <= 0)
        {
            Destroy(gameObject);        //Once the alien health is less than 0, the game object is destroyed
        }
    }
}
