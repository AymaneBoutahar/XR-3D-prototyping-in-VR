using TMPro;
using UnityEngine;

public class InventorySlot : MonoBehaviour
{
    public GameObject weapon;      // the weapon that will be in the inventoryslot
    public Transform spawnPoint;   // allows the gun to spawn at that point
    public TMP_Text buttonLabel;   // text on this button

    bool isOut; // happens if the weapon is out of the inventory

    void Start() {
        Store();
    }

    // gets called by slot button
    public void Toggle()
    {
        if (isOut) Store(); else TakeOut(); // puts the gun away or takes it out
    }

    void TakeOut()
    {
        // makes the gun spawn at the spawnpoint
        weapon.transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
        weapon.SetActive(true);

        // makes the gun stop from flying off with old speed
        Rigidbody rb = weapon.GetComponent<Rigidbody>();
        if (rb != null) rb.linearVelocity = Vector3.zero;

        isOut = true;
        buttonLabel.text = "Store";
    }

    void Store()
    {
        weapon.SetActive(false); // hides gun
        isOut = false;
        buttonLabel.text = "Take out";
    }
}