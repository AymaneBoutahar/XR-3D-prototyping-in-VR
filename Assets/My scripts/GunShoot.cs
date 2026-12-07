using UnityEngine;

public class GunShoot : MonoBehaviour
{
    public GameObject bulletPrefab; // the bullet prefab
    public Transform muzzle; // part where the bullet spawns
    public float bulletSpeed = 20f; // speed of the bullet
    public AudioSource gunSound; // the sound of the pistol

    public MagazineSocketCheck magazineCheck; // checks if theres a mag in the gun

    // The trigger calls this.
    public void Shoot()
    {
        // makes the gun not shoot if there is no mag inside it.
        MagazineDetach mag = magazineCheck.GetMagazine();
        if (mag == null || mag.bullets <= 0) return;
        mag.bullets--; // allows the mag to reduce its ammo once one shot has been fired from it
        
        // makes the mag get destroyed once its out of ammo
        if (mag.bullets == 0) Destroy(mag.gameObject, 0.5f);   // empty: remove the magazine

        // makes the bullet appear from the muzzle point
        GameObject bullet = Instantiate(bulletPrefab, muzzle.position, muzzle.rotation);

        // allows the bullet to travel forward
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null) rb.linearVelocity = muzzle.forward * bulletSpeed;

        if (gunSound != null && gunSound.clip != null) gunSound.PlayOneShot(gunSound.clip);
    }
}