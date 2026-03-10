using UnityEngine;
using TMPro;
using System;

public class EnergySystem : MonoBehaviour
{
    public static EnergySystem Instance;

    [Header("Energy Settings")]
    public int maxEnergy = 100;
    public int energyRegenTimeInSeconds = 60; 

    [Header("Live Data")]
    public int currentEnergy; 

    [Header("UI Text References")]
    public TextMeshProUGUI energyAmountText; 
    public TextMeshProUGUI timerText;       

    private DateTime nextEnergyTime;

   
    void OnValidate()
    {
        UpdateUI();
        if (Application.isPlaying) SaveEnergy();
    }

    void Awake()
    {
  
        if (Instance == null) Instance = this;
        LoadEnergy();
    }

    void Update()
    {
     
        if (currentEnergy < maxEnergy)
        {
            UpdateTimer();
        }
        else
        {
            timerText.text = "MAX";
        }
    }

    void UpdateTimer()
    {
        TimeSpan timeDiff = nextEnergyTime - DateTime.Now;

        if (timeDiff.TotalSeconds <= 0)
        {
       
            AddEnergy(1);
        }
        else
        {
      
            timerText.text = string.Format("{0:D2}:{1:D2}", timeDiff.Minutes, timeDiff.Seconds);
        }
    }

    public void AddEnergy(int amount)
    {
        currentEnergy = Mathf.Clamp(currentEnergy + amount, 0, maxEnergy);
        
       
        if (currentEnergy < maxEnergy)
            nextEnergyTime = DateTime.Now.AddSeconds(energyRegenTimeInSeconds);
        
        UpdateUI();
        SaveEnergy();
    }

    public void UseEnergy(int amount)
    {
        if (currentEnergy >= amount)
        {
          
            if (currentEnergy == maxEnergy)
                nextEnergyTime = DateTime.Now.AddSeconds(energyRegenTimeInSeconds);
            
            currentEnergy -= amount;
            UpdateUI();
            SaveEnergy();
        }
    }

    public void UpdateUI()
    {
        if (energyAmountText != null)
            energyAmountText.text = $"{currentEnergy}/{maxEnergy}";
    }


    public void SaveEnergy()
    {
        PlayerPrefs.SetInt("CurrentEnergy", currentEnergy);
        PlayerPrefs.SetString("NextEnergyTime", nextEnergyTime.ToBinary().ToString());
        PlayerPrefs.Save();
    }

    void LoadEnergy()
    {
     
        if (PlayerPrefs.HasKey("CurrentEnergy"))
        {
            
            currentEnergy = PlayerPrefs.GetInt("CurrentEnergy");
            
            string savedTime = PlayerPrefs.GetString("NextEnergyTime");
            if (!string.IsNullOrEmpty(savedTime))
            {
                nextEnergyTime = DateTime.FromBinary(Convert.ToInt64(savedTime));
            }

       
            if (currentEnergy < maxEnergy && DateTime.Now > nextEnergyTime)
            {
                double secondsPassed = (DateTime.Now - nextEnergyTime).TotalSeconds;
                
                int energyEarned = 1 + (int)(secondsPassed / energyRegenTimeInSeconds);
                
                currentEnergy = Mathf.Clamp(currentEnergy + energyEarned, 0, maxEnergy);

                double remainder = secondsPassed % energyRegenTimeInSeconds;
                nextEnergyTime = DateTime.Now.AddSeconds(energyRegenTimeInSeconds - remainder);
            }
        }
       else
{
    currentEnergy = maxEnergy;
    UpdateUI();
    SaveEnergy();
}
        
        UpdateUI();
    }
}