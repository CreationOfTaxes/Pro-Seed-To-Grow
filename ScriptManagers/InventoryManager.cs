using UnityEngine;
using TMPro;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance; // Singleton instance

    public TMP_Text coinText;   // UI Text element to display the coin amount
    public TMP_Text cropText;   // UI Text element to display the crop amount

    public int coins = 50;      // Player's current coins (start with 50 coins)
    public int crops = 5;      // Player's current crops (start with 5 crops)

    private void Awake()
    {
        // Singleton pattern: ensure only one instance exists
        if (Instance == null)
        {
            Instance = this; // Assign the instance
            DontDestroyOnLoad(gameObject); // Keep it across scenes
        }
        else
        {
            Destroy(gameObject); // Destroy this object if one already exists
        }
    }

    private void Start()
    {
        // Initial update of UI
        UpdateUI();
    }

    // Update UI elements (coins and crops)
    private void UpdateUI()
    {
        coinText.text = "Coins: " + coins.ToString();
        cropText.text = "Crops: " + crops.ToString();
    }

    // Method to add coins to the player's inventory
    public void AddCoins(int amount)
    {
        coins += amount;
        UpdateUI();
    }

    // Method to subtract coins from the player's inventory
    public void LoseCoins(int amount)
    {
        if (coins >= amount)
        {
            coins -= amount;
            UpdateUI();
        }
        else
        {
            Debug.Log("Not enough coins.");
        }
    }

    // Method to add crops to the player's inventory
    public void AddCrops(int amount)
    {
        crops += amount;
        UpdateUI();
    }

    // Method to subtract crops from the player's inventory
    public void LoseCrops(int amount)
    {
        if (crops >= amount)
        {
            crops -= amount;
            UpdateUI();
        }
        else
        {
            Debug.Log("Not enough crops.");
        }
    }

    // Method to check if the player has enough coins to place a crop
    public bool HasEnoughCoins(int amount)
    {
        return coins >= amount;
    }

    // Method to check if the player has enough crops to place a crop
    public bool HasEnoughCrops(int amount)
    {
        return crops >= amount;
    }

    // Methods to get current resources (for debugging)
    public int GetCoins()
    {
        return coins;
    }

    public int GetCrops()
    {
        return crops;
    }
}
