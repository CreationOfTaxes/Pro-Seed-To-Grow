using UnityEngine;

public class Machine : MonoBehaviour
{
    // Exposed in Inspector
    public Sprite image;           // Image to display for the machine
    public float harvestCooldown = 5f;  // Time interval between each harvest attempt
    public int costCoin = 20;        // Cost in coins to place the machine
    public int costCrop = 2;         // Cost in crops to place the machine
    public float range = 3f;         // Range for the machine to harvest crops (configurable in Inspector)
    private float cooldownTimer = 0f; // Timer to track cooldown

    private InventoryManager inventoryManager;
    private GridManager gridManager;

    private void Start()
    {
        // Access the InventoryManager and GridManager instances
        inventoryManager = InventoryManager.Instance; // Singleton pattern
        gridManager = GridManager.Instance; // Access the grid manager

        // Check if inventoryManager is not null
        if (inventoryManager == null)
        {
            Debug.LogError("InventoryManager is not assigned in HarvestMachine!");
        }

        // Set machine sprite (optional)
        GetComponent<SpriteRenderer>().sprite = image; 
    }

    private void Update()
    {
        // Only try to harvest if the cooldown is done
        if (cooldownTimer <= 0)
        {
            TryHarvest();
            cooldownTimer = harvestCooldown;  // Reset the cooldown timer
        }
        else
        {
            cooldownTimer -= Time.deltaTime; // Decrease cooldown
        }
    }

    // Method to handle placing the machine
    public void PlaceMachine()
    {
        // Check if player has enough coins and crops to place the machine
        if (inventoryManager.HasEnoughCoins(costCoin) && inventoryManager.HasEnoughCrops(costCrop))
        {
            // Deduct resources for placing the machine
            inventoryManager.LoseCoins(costCoin);
            inventoryManager.LoseCrops(costCrop);
            Debug.Log("Machine placed!");
        }
        else
        {
            Debug.Log("Not enough coins or crops to place the machine.");
        }
    }

    // Try to harvest crops in the range around the machine
    private void TryHarvest()
    {
        // Find surrounding crops in the specified range around the machine
        Vector3Int machineCell = gridManager.WorldToCell(transform.position);

        for (int x = -Mathf.FloorToInt(range); x <= Mathf.FloorToInt(range); x++)
        {
            for (int y = -Mathf.FloorToInt(range); y <= Mathf.FloorToInt(range); y++)
            {
                Vector3Int adjacentCell = machineCell + new Vector3Int(x, y, 0);
                GameObject cropObject = gridManager.GetMachineAtCell(adjacentCell);

                if (cropObject != null)
                {
                    Crop crop = cropObject.GetComponent<Crop>();

                    if (crop != null && crop.isFullyGrown)  // Only harvest fully grown crops
                    {
                        crop.HarvestCrop(); // Harvest the crop
                        Debug.Log("Harvested crop in range.");
                        return; // Harvest 1 crop at a time
                    }
                }
            }
        }
    }

    // Method to handle deleting the machine (refund the placement cost)
    public void DeleteMachine()
    {
        // Refund the cost of placing the machine
        inventoryManager.AddCoins(costCoin);
        inventoryManager.AddCrops(costCrop);

        // Destroy the machine game object
        Destroy(gameObject);
        Debug.Log("Machine deleted and resources refunded.");
    }
}
