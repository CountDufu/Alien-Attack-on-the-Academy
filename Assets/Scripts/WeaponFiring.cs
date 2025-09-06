using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class WeaponFiring : MonoBehaviour
{
    //Creates a variable 'bullet' (note this will just be water)
    public GameObject bullet;

    //Variable which stores the force of the bullet
    public float shootForce, upwardForce;

    //These are a bunch of variables of the details of the gun
    public float timeBetweenShooting, spread, reloadTime, timeBetweenShots;
    public int magazineSize, bulletsPerTap;
    public bool allowButtonHold;
    int bulletsLeft, bulletsShot;

    //Boolean variables for the gun
    bool shooting, readyToShoot, reloading;

    //Reference to the camera and detect point
    public Camera fpsCam;
    public Transform attackPoint;

    //Varaibles which define graphics
    public GameObject muzzleFlash;
    public TextMeshProUGUI ammunitionDisplay;


    //This is for bug fixing
    public bool allowInvoke = true;


    private void Awake()
    {
        
        bulletsLeft = magazineSize;     //This ensures the magazine is full

        readyToShoot = true;        //The player is ready to shoot

    }

    private void Shoot()            //Shoot method is called
    {
        readyToShoot = false;       //If you are shooting, you are not ABOUT to shoot

        Ray ray = fpsCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));        //Casts the raycast to the middle of the screen
        RaycastHit hit;     //Creates a variable which will be used to detect a hit

        Vector3 targetPoint;    //Creates a variable for the target point
        if (Physics.Raycast(ray, out hit))
            targetPoint = hit.point;    //If the raycast hits the attack point, a hit is detected
        else 
            targetPoint = ray.GetPoint(200);    //If shooting air, the ray gets a point far away from the player


        //This calculates the direction from attackPoint to targetPoint
        Vector3 directionWithoutSpread = targetPoint - attackPoint.position;    //Vector AB = b - a 
                                                                                //This logic is used to create a vector detailing
                                                                                //The distance of target point from attack point


        //This calculates the spread
        float x = Random.Range(-0.1f, 0.1f);
        float y = Random.Range(-0.1f, 0.1f);    //The spread is small, because it will be a water gun

        //This calculates the new direction for the spread
        Vector3 directionWithSpread = directionWithoutSpread + new Vector3(x, y, 0);


        //Creates a new game object for the bullet and instantiates it. The spawned bullet is stored inside here
        GameObject currentBullet = Instantiate(bullet, attackPoint.position, Quaternion.identity);
        //This accounts for the rotation of the bullet
        currentBullet.transform.forward = directionWithSpread.normalized;


        //This will add horizontal forces to the bullet
        currentBullet.GetComponent<Rigidbody>().AddForce(directionWithSpread.normalized * shootForce, ForceMode.Impulse);

        //This instantiates the muzzle flash
        if(muzzleFlash != null)
            Instantiate(muzzleFlash, attackPoint.position, Quaternion.identity);

        bulletsLeft--;              //Bullets remaining are redacted
        bulletsShot++;              //Bullets shot are incremented

        //This invokes the resetShot function, alomng with the time  between shooting
        if (allowInvoke)
        {
            Invoke("ResetShot", timeBetweenShooting);
            allowInvoke = false;
        }

        //This ensures shoot function is repeated if bulletsPerTap occurs more than once
        if (bulletsShot < bulletsPerTap && bulletsLeft > 0)
            Invoke("Shoot", timeBetweenShots);
        
    }

    private void Update()
    {
        MyInput();  //This calls the input method every time the game is updated

        //Sets the ammo display
        if(ammunitionDisplay != null)
            ammunitionDisplay.SetText(bulletsLeft + " / " + magazineSize);  
        
    }

    private void MyInput()
    {
        if (allowButtonHold)
            shooting = Input.GetKey(KeyCode.Mouse0);    //Switched to key inputs instead of the action map for convenience
        else 
            shooting = Input.GetKeyDown(KeyCode.Mouse0);    //When left click is being held, the gun will spray.
                                                            //This allows the gun to do that

        //If R is pressed, and the bullets are less thean magazine size, and the player isn't reloading, Reload method called
        if(Input.GetKeyDown(KeyCode.R) && bulletsLeft < magazineSize && !reloading) Reload();

        //This automatically reloads the weapon once the bullet count has reached zero
        if (readyToShoot && shooting && !reloading && bulletsLeft <= 0) Reload();
             


        
        if(readyToShoot && shooting && !reloading && bulletsLeft > 0)   //If in the situation where shooting is possible,
                                                                        //and the player is shooting
        {
            bulletsShot = 0;                                //They have shot no bullets

            Shoot();                        //Then the shoot function is called
           
        }                                                   

    }
   
    private void ResetShot()
    {
        readyToShoot = true;    //When a shot is reset, the player is now ready to shoot

        allowInvoke = true;     //This sets Invoke boolean to be true
    }

    private void Reload()
    {
        reloading = true;             //When the player is reloading, the reload finished method is invoked after a certain amount
        Invoke("ReloadFinished", reloadTime);                                   //of time
    }

    private void ReloadFinished()
    {
        bulletsLeft = magazineSize;     //After weapon reaload, ammo is full again
        reloading = false;              //The reloading action is now false, as it's just occurred
    }

}
