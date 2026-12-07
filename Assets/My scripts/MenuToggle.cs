using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CanvasGroup))] // requires the object to have CanvasGroup component
public class MenuToggle : MonoBehaviour
{
    public Transform head;
    public float distance = 0.7f; // distance between player and menu
    public float heightOffset = -0.1f; // height from off the ground
    public float fadeTime = 0.25f; // fade out time
    public float followSpeed = 3f; // speed of the menu following head

    CanvasGroup group; // controls fade of the menu when it opens/closes
    InputAction toggle; // button that opens/closes menu
    Vector3 offset; // where the menu sits relative to your head
    bool open; // checks if menu is open

    void Awake()
    {
        group = GetComponent<CanvasGroup>();
        group.alpha = 0f; // menu starts hidden
        group.blocksRaycasts = false; // makes nothing clickable when clicked

        // Y button on the left controller
        toggle = new InputAction(type: InputActionType.Button, binding: "<XRController>{LeftHand}/secondaryButton");
        toggle.AddBinding("<Keyboard>/m");
        toggle.performed += _ => Toggle();
    }

    void OnEnable()  { toggle.Enable(); } // checks if button is being pressed
    void OnDisable() { toggle.Disable(); } // stops checking if button is being pressed

    void Toggle()
    {
        open = !open; // toggles the menu open/closed
        if (open) PlaceInFront(); // makes the menu go in front of you
    }
    public void Close() { open = false; } // closes the menu with Y

    // puts the menu in front of where youre looking
    void PlaceInFront()
    {
        Vector3 flat = head.forward; // direction youre looking in
        flat.y = 0f; // makes the menu not rotate with head movements
        flat.Normalize(); // makes the menu face you

        // allows the menu to be in front of you at a distance and height from the ground
        offset = flat * distance + Vector3.up * heightOffset;
        transform.position = head.position + offset;
        transform.rotation = Quaternion.LookRotation(flat); // faces you, then stays put
    }

    void Update()
    {
        // makes the menu fade in and out when opened or closed
        float target = open ? 1f : 0f;
        group.alpha = Mathf.MoveTowards(group.alpha, target, Time.deltaTime / fadeTime);
        group.blocksRaycasts = group.alpha > 0.5f; // nothing in the menu can be interacted with when the menu is hidden

        // makes the menu follow your position but not your head rotation.
        if (open)
            transform.position = Vector3.Lerp(transform.position, head.position + offset, Time.deltaTime * followSpeed);
    }
}