using UnityEngine;

public class Crop : MonoBehaviour
{
    // Exposed in Inspector
    public Sprite image1;           // Image when growth is 0%-50%
    public Sprite image2;           // Image when growth is 51%-99%
    public Sprite image3;           // Image when growth is 100%
    public float growthTime = 10f;  // Time it takes for the crop to grow fully
    public int costCoin = 5;        // Cost in coins to place the crop
    public int costCrop = 1;        // Cost in crops to place the crop
    public int rewardCoins = 10;    // Coins given when harvesting
    public int rewardCrops = 1;     // Crops given when harvesting

    private SpriteRenderer spriteRenderer;
    private float growthTimer = 0f; // Timer to track growth progress
    public bool isFullyGrown = false;  // Made public for external access

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Access the InventoryManager instance using Singleton pattern
        if (InventoryManager.Instance == null)
        {
            Debug.LogError("InventoryManager is not present in the scene!");
        }

        spriteRenderer.sprite = image1; // Set the initial crop image
    }

    private void Update()
    {
        // Update the growth progress if not fully grown
        if (!isFullyGrown)
        {
            growthTimer += Time.deltaTime;
            float growthPercentage = growthTimer / growthTime;

            if (growthPercentage < 0.5f)
            {
                spriteRenderer.sprite = image1; // 0%-50%
            }
            else if (growthPercentage < 1f)
            {
                spriteRenderer.sprite = image2; // 51%-99%
            }
            else
            {
                spriteRenderer.sprite = image3; // 100% growth
                isFullyGrown = true;
            }
        }

        // Harvest the crop if it is fully grown
        if (isFullyGrown && Input.GetKeyDown(KeyCode.F) && IsMouseOverCrop())
        {
            HarvestCrop();
        }
    }

    // Method to check if the mouse is hovering over the crop
    bool IsMouseOverCrop()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0; // Set z to 0 to match the crop's position in 2D space

        // Check if the mouse is over this crop's collider
        Collider2D collider = GetComponent<Collider2D>();
        if (collider != null && collider.OverlapPoint(mousePosition))
        {
            return true;
        }
        return false;
    }

    // Method to harvest the crop
    public void HarvestCrop()
    {
        // Reset the growth process
        growthTimer = 0f;
        isFullyGrown = false;

        // Add rewards to the player's inventory
        InventoryManager.Instance.AddCrops(rewardCrops);  // Add crops
        InventoryManager.Instance.AddCoins(rewardCoins); // Add coins

        // Log harvesting info (for debugging purposes)
        Debug.Log("Harvested the crop!");

        // Reset the crop's visual state and timer (crop isn't destroyed)
        spriteRenderer.sprite = image1; // Reset to initial state
    }

    // Method to handle crop placement (called from BuildManager when placing crop)
    public void PlaceCrop()
    {   
        Debug.Log("this run1");

        // Check if inventoryManager is properly assigned (using Singleton)
        if (InventoryManager.Instance != null) 
        {   
            Debug.Log("this run2");

            // Check if the player has enough coins and crops to place the crop
            if (InventoryManager.Instance.HasEnoughCoins(costCoin) && InventoryManager.Instance.HasEnoughCrops(costCrop))
            {
                // Deduct the coin and crop from the player's inventory
                InventoryManager.Instance.LoseCoins(costCoin);
                InventoryManager.Instance.LoseCrops(costCrop);
                Debug.Log("Crop placed!");
            }
            else
            {
                Debug.Log("Not enough coins or crops to place the crop.");
            }
        }
        else
        {
            Debug.LogError("InventoryManager is not assigned!");
        }
    }

    // Method to handle deleting the crop (called from BuildManager when pressing Q)
    public void DeleteCrop()
    {
        // Refund the cost of placing the crop
        InventoryManager.Instance.AddCoins(costCoin);
        InventoryManager.Instance.AddCrops(costCrop);

        // Destroy the crop game object
        Destroy(gameObject);
        Debug.Log("Crop deleted and resources refunded.");
    }
}
