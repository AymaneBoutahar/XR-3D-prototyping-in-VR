using UnityEngine;

public class UIPanelSwitcher : MonoBehaviour
{
    [SerializeField] GameObject[] panels; // all the panels in order

    // shows the first panel when opening the menu
    void Start()
    {
        Show(0);
    }

    // checks which panel to show
    public void Show(int index)
    {
        // goes through every panel until it finds the one matching the index.
        for (int i = 0; i < panels.Length; i++)
            panels[i].SetActive(i == index);
    }
}   