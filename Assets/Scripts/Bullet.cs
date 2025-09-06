using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{

    public int damage = 50;

    void Start()
    {
        
    }

    private void OnCollisionEnter(Collision collision)  
    {
       EnemyHealth currentAlienHealth = collision.gameObject.GetComponent<EnemyHealth>();

        if (currentAlienHealth != null)
        {
            currentAlienHealth.DamageEnemy(damage);
        }
    }
}
