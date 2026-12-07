using UnityEngine;
using UnityEngine.InputSystem;

public class Toggle : MonoBehaviour
{
    public GameObject inventory;
    public InputActionProperty toggleButton;

    void Update()
    {

        // checks if the button was pressed
        if (toggleButton.action.WasPressedThisFrame())
        {   
            inventory.SetActive(!inventory.activeSelf); // toggles the inventory on or off
        }
    }
}
