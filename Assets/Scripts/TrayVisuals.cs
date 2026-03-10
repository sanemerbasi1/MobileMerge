using UnityEngine;
using UnityEngine.UI;

public class TrayVisuals : MonoBehaviour
{
    [Header("Coffee Assets")]
    public Sprite coffeeBottleFull;
    public Sprite coffeeJugFull;

    [Header("Cool Lime Assets")]
    public Sprite limeBottleFull;
    public Sprite limeJugFull;

    [Header("Shared Empty Assets")]
    public Sprite emptyBottle;
    public Sprite emptyJug;

    [Header("UI Image Slots (Bottles/Jugs)")]
    public Image[] coffeeBottleSlots; 
    public Image coffeeJugSlot;
    public Image[] limeBottleSlots;  
    public Image limeJugSlot;

    [Header("Visibility Items (Muffin/Sandwich)")]
    public GameObject[] muffinObjects;   
    public GameObject[] sandwichObjects; 

    public void RefreshTray(int coffee, int lime, int muffin, int sandwich)
    {
        for (int i = 0; i < coffeeBottleSlots.Length; i++) {
            coffeeBottleSlots[i].sprite = (coffee > i) ? coffeeBottleFull : emptyBottle;
        }
        if(coffeeJugSlot != null) coffeeJugSlot.sprite = (coffee >= 5) ? coffeeJugFull : emptyJug;

        for (int i = 0; i < limeBottleSlots.Length; i++) {
            limeBottleSlots[i].sprite = (lime > i) ? limeBottleFull : emptyBottle;
        }
        if(limeJugSlot != null) limeJugSlot.sprite = (lime >= 5) ? limeJugFull : emptyJug;

        if(muffinObjects.Length >= 3) {
            muffinObjects[0].SetActive(muffin >= 1);
            muffinObjects[1].SetActive(muffin >= 3);
            muffinObjects[2].SetActive(muffin >= 5);
        }

        if(sandwichObjects.Length >= 1) {
            sandwichObjects[0].SetActive(sandwich >= 1);
            //sandwichObjects[1].SetActive(sandwich >= 5);
        }
    }
}