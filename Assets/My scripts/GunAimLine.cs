using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class GunAimLine : MonoBehaviour
{
    public LineRenderer aimLine; // the gun line
    public Transform muzzle; // part where the bullet spawns
    public XRGrabInteractable grab; // checks if the gun is being held with the use of the XRGrab component

    void Start()
    {
        aimLine.enabled = false; // makes the line hidden until the gun is picked up.
    }

    void Update()
    {
        // allows the line to be visible when gun is picked up
        if (grab.isSelected)
        {
            aimLine.enabled = true;


            // makes the line have a range of 50 meters and positioned where the muzzle is on the gun
            aimLine.SetPosition(0, muzzle.position);
            aimLine.SetPosition(1, muzzle.position + muzzle.forward * 50f);
        }
        else
        {
            aimLine.enabled = false; // makes the line hidden if gun is not picked up
        }
    }
}
