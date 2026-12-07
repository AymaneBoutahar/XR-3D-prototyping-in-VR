using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class MagazineSocketCheck : MonoBehaviour
{
    public XRSocketInteractor magazineSocket;   // socket inside the gun

    // mag inside of socket
    public MagazineDetach GetMagazine()
    {   
        // returns nothing if nothing is in the socket
        if (magazineSocket == null || !magazineSocket.hasSelection) return null;
        // gets the MagazineDetach script from the mag in the socket
        return magazineSocket.firstInteractableSelected.transform.GetComponent<MagazineDetach>();
    }

    public bool HasMagazine() { return GetMagazine() != null; }
}