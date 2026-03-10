using UnityEngine;
using TMPro;

public class CameraMover : MonoBehaviour
{
    private Camera cam;

    [Header("Positions")]
    public Vector3 startPosition = new Vector3(-10, 0, -10);
    public Vector3 gamePosition = new Vector3(0, 0, -10);

    [Header("UI Groups")]
    public GameObject uiMerge;
    public GameObject uiStart;

    [Header("Pop-up Windows")]
    public GameObject startMergePopup; 
    public GameObject goBackPopup;     
    public GameObject timesUpPopup; 

    [Header("Energy Requirement")]

    public TextMeshProUGUI[] energyWarningTexts; 
    public int energyCost = 10;
    private bool isAtStart = true;

    void Awake()
    {
        cam = GetComponent<Camera>();
        SnapToStart();
        ClosePopups();
        SetWarningsActive(false);
    }

    public void RequestStartMerge() => startMergePopup.SetActive(true);
    public void RequestGoBack() => goBackPopup.SetActive(true);

    public void ClosePopups()
    {
        if(startMergePopup) startMergePopup.SetActive(false);
        if(goBackPopup) goBackPopup.SetActive(false);
        if(timesUpPopup) timesUpPopup.SetActive(false);
    }

    public void ConfirmMoveToGame()
    {
        if (EnergySystem.Instance != null)
        {
            if (EnergySystem.Instance.currentEnergy < energyCost)
            {
                ShowWarnings(); 
                return; 
            }
            
            EnergySystem.Instance.UseEnergy(energyCost);
        }

        isAtStart = false;
        Time.timeScale = 1; 
        
        SnapToGame();
        ClosePopups();

        CollectionManager collector = Object.FindFirstObjectByType<CollectionManager>();
        if (collector != null) collector.ResetCollection();

        GameTimer timer = Object.FindFirstObjectByType<GameTimer>();
        if (timer != null) timer.ResetTimer();
    }

    private void ShowWarnings()
    {
        string message = "You don't have enough energy!";

        foreach (TextMeshProUGUI txt in energyWarningTexts)
        {
            if (txt != null)
            {
                txt.text = message;
                txt.gameObject.SetActive(true);
            }
        }

        CancelInvoke("HideWarnings");
        Invoke("HideWarnings", 2f);
    }

    private void HideWarnings() => SetWarningsActive(false);

    private void SetWarningsActive(bool isActive)
    {
        foreach (TextMeshProUGUI txt in energyWarningTexts)
        {
            if (txt != null) txt.gameObject.SetActive(isActive);
        }
    }

    public void ConfirmMoveToStart()
    {
        isAtStart = true;
        Time.timeScale = 1; 
        SnapToStart();
        ClosePopups();

        InventoryManager inv = Object.FindFirstObjectByType<InventoryManager>();
        if (inv != null) 
        {
            inv.coffeeCount = PlayerPrefs.GetInt("CoffeeCount", 0);
            inv.limeCount = PlayerPrefs.GetInt("LimeCount", 0);
            inv.muffinCount = PlayerPrefs.GetInt("MuffinCount", 0);
            inv.sandwichCount = PlayerPrefs.GetInt("SandwichCount", 0);
            inv.UpdateTrayUI();
        }
    }

    private void SnapToStart()
    {
        transform.position = startPosition;
        uiStart.SetActive(true);
        uiMerge.SetActive(false);
    }

    private void SnapToGame()
    {
        transform.position = gamePosition;
        uiStart.SetActive(false);
        uiMerge.SetActive(true);
    }
}