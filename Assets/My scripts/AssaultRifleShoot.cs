using UnityEngine;
using UnityEngine.InputSystem;

public class AssaultRifleShoot : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform muzzle; //point where bullet gets shot from
    public float bulletSpeed = 40f; 
    public float fireRate = 10f; //shots per second

    public InputActionProperty leftFireAction; //left trigger
    public InputActionProperty rightFireAction; //right trigger

    private float nextFireTime; 

    private void Update()
    {
        //checks if left trigger is being held down
        bool leftPressed =
            leftFireAction.action != null &&
            leftFireAction.action.IsPressed();

        //checks if right trigger is being held down
        bool rightPressed =
            rightFireAction.action != null &&
            rightFireAction.action.IsPressed();

        //Shoots after certain amount of time has passed.
        if ((leftPressed || rightPressed) &&
            Time.time >= nextFireTime)
        {
            Shoot();
            //set the time you can shoot again based on fire rate
            nextFireTime = Time.time + 1f / fireRate;
        }
    }

    private void Shoot()
    {
        //check if prefabs are present in the inspector
        if (bulletPrefab == null || muzzle == null)
            return;

        //shoots the bullet from the muzzle point at the exact position & rotation
        GameObject bullet = Instantiate(
            bulletPrefab,
            muzzle.position,
            muzzle.rotation
        );

        //gets the rigidbody component of the bullet
        Rigidbody bulletRb = bullet.GetComponentInChildren<Rigidbody>();
        
        //checks if rigidbody is there and makes bullet go forward
        if (bulletRb != null)
        {
            bulletRb.linearVelocity = muzzle.forward * bulletSpeed;
        }
        
        Destroy(bullet, 5f);
    }
}
