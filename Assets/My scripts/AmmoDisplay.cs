using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// Put this on the pistol. Shows the bullets above it while you hold it.
public class AmmoDisplay : MonoBehaviour
{
    public TMP_Text label;                    // the text above the pistol
    public MagazineSocketCheck magazineCheck;

    XRGrabInteractable grab;

    void Start() { grab = GetComponent<XRGrabInteractable>(); }

    void Update()
    {
        // Only show while the pistol is held
        label.gameObject.SetActive(grab.isSelected);
        if (!grab.isSelected) return;

        MagazineDetach mag = magazineCheck.GetMagazine();
        label.text = (mag == null) ? "NO MAG" : mag.bullets.ToString();
    }
}