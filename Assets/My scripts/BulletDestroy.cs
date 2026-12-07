using UnityEngine;

public class BulletDestroy : MonoBehaviour
{
    public float destroyTime = 5f; // seconds before the bullet dissapears

    void Start()
    {   //remove this bullet after a certain time span
        Destroy(gameObject, destroyTime);
    }

    void Update()
    {

    }
}
