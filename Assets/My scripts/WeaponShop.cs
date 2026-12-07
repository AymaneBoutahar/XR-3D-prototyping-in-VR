using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WeaponShop : MonoBehaviour
{
    public int[] prices; // prices of each guns
    public GameObject[] inventoryCards; // inventory cards
    public Button[] buyButtons; // buy gun buttons
    public GameObject[] ammoPrefabs; // mag prefab
    public Transform spawnPoint; // where the purchased ammo appears
    public TMP_Text moneyLabel; // text that shows your money
    public int money = 500; // starting money

    bool[] owned; // which guns you have bought

    void Start()
    {
        // makes the guns show up in your inventory if you have purchased them in the shop
        owned = new bool[inventoryCards.Length];

        // hides all the gun cards in your inventory at the start until one is purchased
        for (int i = 0; i < owned.Length; i++) Refresh(i);
        moneyLabel.text = "$" + money;
    }

    // when buy button is pressed, it checks if you have enough money to buy the gun or ammo
    public void Buy(int i)
    {

        // checks if item is gun or ammo
        bool isGun = i < owned.Length;

        //checks if you have already bought a gun
        if (isGun && owned[i]) return;

        // checks if you have enough money
        if (money < prices[i]) { moneyLabel.text = "Not enough money!"; return; }

        // pay for the item and updates money counter
        money -= prices[i];
        moneyLabel.text = "$" + money;

        if (isGun)
        {
            owned[i] = true; // allows the gun to be shown as purchased
            Refresh(i); // shows the gun in the inventory tab
        }
        else
        {
            // spawns ammo mag at the spawnpoint. Can be bought unlimited times with sufficient money lol
            Instantiate(ammoPrefabs[i - owned.Length], spawnPoint.position, spawnPoint.rotation);
        }
    }

    // gets called when an enemy is killed
    public void AddMoney(int amount)
    {
        money += amount;
        moneyLabel.text = "$" + money;
    }

    // updates the buy button for already bought guns to "owned"
    void Refresh(int i)
    {
        inventoryCards[i].SetActive(owned[i]); // shows gun in the inventory if purchased
        buyButtons[i].interactable = !owned[i]; // makes button uninteractable
        if (owned[i]) buyButtons[i].GetComponentInChildren<TMP_Text>().text = "OWNED";
    }
}