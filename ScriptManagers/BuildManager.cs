using UnityEngine;
using TMPro;

public class BuildManager : MonoBehaviour
{
    public GameObject[] machinePrefabs; // Array of all prefabs (now GameObjects instead of BaseMachine)
    private GameObject currentPrefab;   // Selected prefab
    private GameObject preview;         // Preview object
    private Camera cam;

    public TMP_Text selectedPrefabText;      // UI text to show current prefab name
    public TMP_Text costText;                // UI text to show the cost (coins and crops) to place the prefab
    public TMP_Text rewardText;             // UI text to show the reward (coins and crops) after placing the prefab
    public InventoryManager inventoryManager; // Reference to InventoryManager (assign in Inspector)

    private float placementCooldown = 0.2f; // Cooldown between placements (in seconds)
    private float lastPlacementTime = 0f;   // Time of the last placement

    // Configurable parents for the crop, machine, and preview objects
    public Transform cropParents;
    public Transform machineParents;
    public Transform previewParent;

    // Bool to toggle the ability to build, delete, and interact with objects
    public bool canBuild = true;

    private void Start()
    {
        cam = Camera.main;
        SetCurrentPrefab(0); // Default to first prefab
        CreatePreview();
    }

    void CreatePreview()
    {
        if (currentPrefab == null || preview != null) return; // Don't create a new preview if already exists

        // Instantiate preview (disabled collider and scripts ideally)
        preview = Instantiate(currentPrefab);
        preview.SetActive(true); // Ensure preview is visible

        // Optionally disable scripts attached to the preview
        MonoBehaviour[] scripts = preview.GetComponentsInChildren<MonoBehaviour>();
        foreach (var script in scripts)
        {
            script.enabled = false;  // Disable scripts to make it purely visual
        }

        // Optionally disable colliders on preview so it won't intercept clicks
        var colliders = preview.GetComponentsInChildren<Collider2D>();
        foreach (var col in colliders) col.enabled = false; // Disable colliders temporarily

        // Set the preview parent
        preview.transform.SetParent(previewParent);
    }

    private void Update()
    {
        HandlePreview();
        HandleBuildingAndDeleting(); // Handle E and Q for build and delete

        // Update stats when the selected prefab is a Machine
        if (currentPrefab.GetComponent<Machine>() != null)
        {
            Machine machineScript = currentPrefab.GetComponent<Machine>();
            if (machineScript != null)
            {
                // Display the cost in costText
                costText.text = "Cost: " + machineScript.costCoin + " Coins, " + machineScript.costCrop + " Crops";

                // Display the harvest cooldown and range in rewardText
                rewardText.text = "Harvest Cooldown: " + machineScript.harvestCooldown.ToString("F1") + "s\n" +
                                  "Range: " + machineScript.range.ToString("F1") + " tiles";
            }
        }
        else if (currentPrefab.GetComponent<Crop>() != null)
        {
            Crop cropScript = currentPrefab.GetComponent<Crop>();
            costText.text = "Cost: " + cropScript.costCoin + " Coins, " + cropScript.costCrop + " Crops";
            rewardText.text = "Produces: " + cropScript.rewardCoins + " Coins, " + cropScript.rewardCrops + " Crops";
        }

        // Check if M key is pressed to toggle the canBuild bool
        if (Input.GetKeyDown(KeyCode.M))
        {
            canBuild = !canBuild;
            // Disable or enable the children when the bool is changed
            ToggleChildObjects(canBuild);
            // Disable the keybinds when the bool is false
            if (!canBuild)
            {
                Debug.Log("Cannot build or delete objects.");
            }
        }
    }

    void HandlePreview()
    {
        if (preview == null)
        {
            CreatePreview();
            if (preview == null) return;
        }

        Vector3 mouse = cam.ScreenToWorldPoint(Input.mousePosition);
        mouse.z = 0;

        Vector3 snapped = GridManager.Instance.SnapToGrid(mouse);
        preview.transform.position = snapped;

        // Update the selected prefab text in the UI
        selectedPrefabText.text = "Selected Prefab: " + currentPrefab.name;
    }

    void HandleBuildingAndDeleting()
    {
        if (canBuild)
        {
            if (Input.GetKeyDown(KeyCode.E) && Time.time - lastPlacementTime > placementCooldown) // Press E to build
            {
                PlaceMachine();
            }

            if (Input.GetKeyDown(KeyCode.Q)) // Press Q to delete
            {
                DeleteMachine();
            }
        }
    }

    // Method to handle placing the machine (crop)
    void PlaceMachine()
    {
        Vector3 mouse = cam.ScreenToWorldPoint(Input.mousePosition);
        mouse.z = 0;
        Vector3Int cell = GridManager.Instance.WorldToCell(mouse);
        Vector3 placePos = GridManager.Instance.GetCellCenterWorld(cell);

        // Check if the cell is occupied
        if (GridManager.Instance.IsCellOccupied(cell))
        {
            Debug.Log("Tile occupied, cannot place.");
            return; // Prevent placing on an already occupied tile
        }

        // Handle placement for either a crop or a machine
        if (currentPrefab.GetComponent<Crop>() != null)
        {
            Crop cropScript = currentPrefab.GetComponent<Crop>();
            if (InventoryManager.Instance.HasEnoughCoins(cropScript.costCoin) && InventoryManager.Instance.HasEnoughCrops(cropScript.costCrop))
            {
                InventoryManager.Instance.LoseCoins(cropScript.costCoin);
                InventoryManager.Instance.LoseCrops(cropScript.costCrop);
                GameObject real = Instantiate(currentPrefab, placePos, preview.transform.rotation);
                GridManager.Instance.PlaceMachineAtCell(cell, real);

                // Set parent to CropParents
                real.transform.SetParent(cropParents);
                Destroy(preview);
                CreatePreview();
            }
            else
            {
                Debug.Log("Not enough resources to place the crop.");
            }
        }
        else if (currentPrefab.GetComponent<Machine>() != null)
        {
            Machine machineScript = currentPrefab.GetComponent<Machine>();
            if (InventoryManager.Instance.HasEnoughCoins(machineScript.costCoin) && InventoryManager.Instance.HasEnoughCrops(machineScript.costCrop))
            {
                InventoryManager.Instance.LoseCoins(machineScript.costCoin);
                InventoryManager.Instance.LoseCrops(machineScript.costCrop);
                GameObject realMachine = Instantiate(currentPrefab, placePos, preview.transform.rotation);
                GridManager.Instance.PlaceMachineAtCell(cell, realMachine);

                // Set parent to MachineParents
                realMachine.transform.SetParent(machineParents);
                Destroy(preview);
                CreatePreview();
            }
            else
            {
                Debug.Log("Not enough resources to place the machine.");
            }
        }

        lastPlacementTime = Time.time;
    }

    // Method to handle deleting a machine (crop)
    void DeleteMachine()
    {
        Vector3 mouse = cam.ScreenToWorldPoint(Input.mousePosition);
        mouse.z = 0;
        Vector3Int cell = GridManager.Instance.WorldToCell(mouse);

        // Get the machine at the specified cell
        var m = GridManager.Instance.GetMachineAtCell(cell);
    
        if (m != null)
        {
            // Check if it's a Crop and delete it
            Crop crop = m.GetComponent<Crop>();
            if (crop != null)
            {
                crop.DeleteCrop(); // Call DeleteCrop method for Crop
                GridManager.Instance.RemoveMachineAtCell(cell); // Remove crop from the grid
                Debug.Log("Crop removed at " + cell);
            }

            // Check if it's a Machine and delete it
            Machine machine = m.GetComponent<Machine>();
            if (machine != null)
            {
                machine.DeleteMachine(); // Call DeleteMachine method for Machine
                GridManager.Instance.RemoveMachineAtCell(cell); // Remove machine from the grid
                Debug.Log("Machine removed at " + cell);
            }
        }
    }

    // Method to handle changing the current prefab when a UI button is clicked
    public void SetCurrentPrefab(int index)
    {
        if (index >= 0 && index < machinePrefabs.Length)
        {
            currentPrefab = machinePrefabs[index];
            Debug.Log("Prefab selected: " + currentPrefab.name);
            CreatePreview(); // Update the preview when the prefab is changed
        }
    }

    // Method to disable or enable all child objects of the parents
    void ToggleChildObjects(bool enable)
    {
        foreach (Transform child in cropParents)
        {
            child.gameObject.SetActive(enable);
        }

        foreach (Transform child in machineParents)
        {
            child.gameObject.SetActive(enable);
        }

        foreach (Transform child in previewParent)
        {
            child.gameObject.SetActive(enable);
        }
    }
}
