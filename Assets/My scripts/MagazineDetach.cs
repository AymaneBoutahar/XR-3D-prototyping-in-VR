using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// stores the bullets and stops the magazine from bumping the pistol while it sits in the socket.
public class MagazineDetach : MonoBehaviour
{
    public int bullets = 7;   // bullets left in the magazine

    Collider body; // mags collider
    XRGrabInteractable grab; // makes the mag grabbable

    void Awake()
    {
        body = GetComponent<Collider>();
        grab = GetComponent<XRGrabInteractable>();
    }

    // makes the mag get detached from the gun when grabbed while holding gun with other hand
    void OnEnable()  { grab.selectExited.AddListener(OnLetGo); }
    void OnDisable() { grab.selectExited.RemoveListener(OnLetGo); }

    // The Inspector event calls this when something grabs the magazine.
    public void DetachMagazine(SelectEnterEventArgs args)
    {
        transform.SetParent(null, true); // makes it not be a child from the pistol anymore

        // 
        body.isTrigger = args.interactorObject is XRSocketInteractor;
    }

    // makes the mag collider a seperate collider when its not being held
    void OnLetGo(SelectExitEventArgs args)
    {
        body.isTrigger = false;
    }
}