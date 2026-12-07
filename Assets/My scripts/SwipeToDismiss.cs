//this script was partially made with the help of Claude https://claude.ai/share/67ffdd80-e747-4133-844b-35c3737a0167

using UnityEngine;

// Put this on the Canvas. Sweep a fingertip sideways across the menu
// and it slides away and closes. Press Y to open it again.
[RequireComponent(typeof(MenuToggle))]
public class SwipeToDismiss : MonoBehaviour
{
    public Transform[] fingertips;     // both PokePoints
    public float minSpeed = 1f;        // how fast the swipe must be
    public float maxDistance = 0.3f;   // how close the finger must be
    public float flyDistance = 0.8f;   // how far the menu flies
    public float flyTime = 0.35f;      // seconds to fly away

    MenuToggle menu;
    CanvasGroup group;
    Vector3[] last;                    // finger positions last frame
    Vector3 from;                      // where the flight began
    float timer = -1f;                 // -1 = not flying
    float direction;                   // +1 right, -1 left

    void Start()
    {
        menu = GetComponent<MenuToggle>();
        group = GetComponent<CanvasGroup>();
        last = new Vector3[fingertips.Length];
        for (int i = 0; i < last.Length; i++) last[i] = fingertips[i].position;
    }

    void Update()
    {
        for (int i = 0; i < fingertips.Length; i++)
        {
            Vector3 pos = fingertips[i].position;
            float side = Vector3.Dot((pos - last[i]) / Time.deltaTime, transform.right);
            last[i] = pos;

            // Is the finger over the menu and close to it?
            Vector3 local = transform.InverseTransformPoint(pos);
            bool onMenu = ((RectTransform)transform).rect.Contains(local)
                && Mathf.Abs(local.z * transform.lossyScale.z) < maxDistance;

            // Fast sideways swipe on an open menu? Fly away and close.
            if (timer < 0f && group.alpha > 0.9f && onMenu && Mathf.Abs(side) > minSpeed)
            {
                timer = 0f;
                direction = Mathf.Sign(side);
                from = transform.position;
                menu.Close();   // starts the fade-out
            }
        }

        // Slide a little each frame
        if (timer >= 0f)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / flyTime);
            transform.position = from + transform.right * direction * flyDistance * t;
            if (t >= 1f) timer = -1f;
        }
    }
}