using UnityEngine;

public class MagazinePhysics : MonoBehaviour
{
    public Collider magazineCollider; // mag collider

    private Rigidbody rb; 

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // gets called once the mag goes inside the socket
    public void InsertMagazine()
    {
        magazineCollider.enabled = false; // makes mag not collide with gun


        // allows mag to not be affected by physics when inside the gun
        if (rb != null)
            rb.isKinematic = true;
    }
    
    // gets called once the mag is removed from the socket
    public void RemoveMagazine()
    {
        magazineCollider.enabled = true; // makes mag collide with gun again

        // makes mag be affected by physics again
        if (rb != null)
            rb.isKinematic = false;
    }
}
