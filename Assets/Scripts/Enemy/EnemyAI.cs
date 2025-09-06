using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.Android;

public class EnemyAI : MonoBehaviour
{
    
    //Reference to the agent
    public NavMeshAgent agent;

    //Variable for the location of the player
    public Transform player;

    //Creates two layer masks, deducing what is ground/player
    public LayerMask whatIsGround, whatIsPlayer;


    //These variables are for patrollling
    public Vector3 walkPoint;   //Creates a walk point

    bool walkPointSet;  // Deduces whether the walk point has been set

    public float walkPointRange;    //The range of the walk point


    //These variables are for attacking
    public float timeBetweenAttacks;     //This stores the tim ebetween attacks

    bool alreadyAttacked;   //Checks to see whther the player has been attacked

    public GameObject EnemyBullet;  //References the enemy's bullet

   


    //These are the states of the enemy
    public float sightRange, attackRange;
    public bool playerInSightRange, playerInAttackRange;

    private void Awake()
    {
        //The player variable is set to the position of the player game object, once it's been found
        player = GameObject.Find("Player").transform;

        agent = GetComponent<NavMeshAgent>();   //Assigns NavMeshAgent
    }

    private void Update()
    {
        //This checks whether the player is in sight or attack range
        playerInSightRange = Physics.CheckSphere(transform.position, sightRange, whatIsPlayer);
        playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, whatIsPlayer);

        //If player isn't in attack or sight range, the enemy will patrol
        if (!playerInSightRange && !playerInAttackRange)
            Patrolling();

        //If player is in sight range, but not attack range, the enemy will chase the player
        if (playerInSightRange && !playerInAttackRange)
            ChasePLayer();

        //If player is in the attack and sight range, the enemy will attack the player
        if (playerInSightRange && playerInAttackRange)
            AttackPlayer(); 


    }

    private void Patrolling()
    {
        if (!walkPointSet)
            SearchWalkPoint();  //If the walk point isn't set, then it is searched for

        if (walkPointSet)
            agent.SetDestination(walkPoint);    //Once the walk point's set, the enemy will walk to it

        Vector3 distanceToWalkPoint = transform.position - walkPoint;   //Calculates distance to the walk point

        //Once the walk point has been set, it is set to false (disabled) to query a new walk point
        if (distanceToWalkPoint.magnitude < 1f)
            walkPointSet = false;
    }   

    private void SearchWalkPoint()
    {
        //This calculates a random value in the range (this walk point will be returned if one hasn't been found already)
        float randomZ = Random.Range(-walkPointRange, walkPointRange);
        float randomX = Random.Range(-walkPointRange, walkPointRange);

        //This sets the walk point to the value that was just searched for
        walkPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);


        //This checks to ensure that the walk point is on the ground
        if (Physics.Raycast(walkPoint, -transform.up, 2f, whatIsGround)) 
        {
            walkPointSet = true;
        }
    }

    private void ChasePLayer()
    {
        agent.SetDestination(player.position); //Sets the destination to the player's position (and walks to it)
    }
    private void AttackPlayer()
    {
        //This ensures the enemy doesn't move
        agent.SetDestination(transform.position);

        //Looks at the player whilst they're attacking them
        transform.LookAt(player);

        if (!alreadyAttacked)   
        {
            //new rigid body is created of enemy bullet (including info about where it spawns)
            Rigidbody rb = Instantiate(EnemyBullet, transform.position, Quaternion.identity).GetComponent<Rigidbody>(); 
            rb.AddForce(transform.forward * 32f, ForceMode.Impulse);

            //If the player hasn't been attacked, then they are attacked, and resetAttack is invoked w/ delay
            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }

    private void ResetAttack()
    {
        alreadyAttacked = false;    //The attack is reset
    }


    public void EnemyTakeDamage(int damage)
    {
       // enemyHealth -= damage;  //This takes the damage dealt away from the enemy --> variable not yet made but will be

       // if (enemyHealth <= 0) Invoke(nameof(DestroyEnemy), .5f);    //When the enemy's health < 0 they are destroyed
    }
    private void DestroyEnemy()
    {
        Destroy(gameObject);    //Destroys a game object
    }

}
