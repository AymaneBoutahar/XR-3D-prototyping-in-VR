using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class HideControllerOnGrab : MonoBehaviour
{
    public GameObject leftControllerVisual;
    public GameObject rightControllerVisual;

    public void HideController(SelectEnterEventArgs args)
    {
        Transform current = args.interactorObject.transform;

        while (current != null)
        {
            //checks if one of the controllers is holding something and hides them if they are
            if (current.name.Contains("Left"))
            {
                leftControllerVisual.SetActive(false);
                return;
            }

            if (current.name.Contains("Right"))
            {
                rightControllerVisual.SetActive(false);
                return;
            }

            current = current.parent;
        }
    }

    public void ShowController(SelectExitEventArgs args)
    {
        Transform current = args.interactorObject.transform;

        while (current != null)
        {
            //checks if one of the controllers is not holding something and shows them if they aren't
            if (current.name.Contains("Left"))
            {
                leftControllerVisual.SetActive(true);
                return;
            }

            if (current.name.Contains("Right"))
            {
                rightControllerVisual.SetActive(true);
                return;
            }

            current = current.parent;
        }
    }
}