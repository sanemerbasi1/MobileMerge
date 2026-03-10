using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    [Header("Current Item Counts")]
    public int coffeeCount;
    public int limeCount;
    public int muffinCount;
    public int sandwichCount;

    [Header("Settings")]
    public TrayVisuals trayVisuals; 

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void Start()
    {
        coffeeCount = PlayerPrefs.GetInt("CoffeeCount", 0);
        limeCount = PlayerPrefs.GetInt("LimeCount", 0);
        muffinCount = PlayerPrefs.GetInt("MuffinCount", 0);
        sandwichCount = PlayerPrefs.GetInt("SandwichCount", 0);

        UpdateTrayUI();
    }


    public int GetItemCount(string itemName)
    {
        if (itemName == "Coffee") return coffeeCount;
        if (itemName == "CoolLime") return limeCount;
        if (itemName == "Cake") return muffinCount;
        if (itemName == "Sandwich") return sandwichCount;
        return 0;
    }

    public void RemoveItem(string itemName, int amount)
    {
        if (itemName == "Coffee") coffeeCount -= amount;
        else if (itemName == "CoolLime") limeCount -= amount;
        else if (itemName == "Cake") muffinCount -= amount;
        else if (itemName == "Sandwich") sandwichCount -= amount;

        coffeeCount = Mathf.Max(0, coffeeCount);
        limeCount = Mathf.Max(0, limeCount);
        muffinCount = Mathf.Max(0, muffinCount);
        sandwichCount = Mathf.Max(0, sandwichCount);

        SaveData();
        UpdateTrayUI();
    }

    public void AddItem(string itemName, int amount)
    {
        if (itemName == "Coffee") coffeeCount += amount;
        else if (itemName == "CoolLime") limeCount += amount;
        else if (itemName == "Cake") muffinCount += amount;
        else if (itemName == "Sandwich") sandwichCount += amount;

        SaveData();
        UpdateTrayUI();
    }

    public void SaveData()
    {
        PlayerPrefs.SetInt("CoffeeCount", coffeeCount);
        PlayerPrefs.SetInt("LimeCount", limeCount);
        PlayerPrefs.SetInt("MuffinCount", muffinCount);
        PlayerPrefs.SetInt("SandwichCount", sandwichCount);
        PlayerPrefs.Save();
    }

    public void UpdateTrayUI()
    {
        if (trayVisuals != null)
        {
            trayVisuals.RefreshTray(coffeeCount, limeCount, muffinCount, sandwichCount);
        }
    }
}