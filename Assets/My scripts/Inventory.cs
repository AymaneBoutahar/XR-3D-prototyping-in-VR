using UnityEngine;

public class Inventory : MonoBehaviour
{
    public GameObject pistol;
    public GameObject assaultRifle;

    public GameObject slot1;
    public GameObject slot2;

    void Start()
    {
        pistol.SetActive(false);
        assaultRifle.SetActive(false);
    }

    public void SelectPistol()
    {
    pistol.SetActive(true);
    assaultRifle.SetActive(false);
    }
}