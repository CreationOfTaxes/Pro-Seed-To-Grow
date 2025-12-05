using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public BuildManager buildManager; // Reference to the BuildManager
    public Button[] prefabButtons; // Buttons to select prefabs

    // New configurable fields for panels
    public GameObject gamePanel;    // The GamePanel (UI Panel to hide when canBuild is false)
    public GameObject menuPanel;    // The MenuPanel (UI Panel to show when canBuild is false)

    // Button to enable building in BuildManager
    public Button enableBuildButton;    // Button to set canBuild to true

    private void Start()
    {
        // Set up button listeners for prefab selection
        for (int i = 0; i < prefabButtons.Length; i++)
        {
            int index = i; // Local copy of i for closure
            prefabButtons[i].onClick.AddListener(() => OnPrefabButtonClick(index));
        }

        // Add listener for the enable build button
        enableBuildButton.onClick.AddListener(OnEnableBuildButtonClick);

        // Set initial state based on canBuild
        UpdatePanelVisibility();
    }

    void OnPrefabButtonClick(int index)
    {
        // Update the selected prefab in BuildManager
        buildManager.SetCurrentPrefab(index);

        // Optionally, show a UI text that says which prefab is selected
        Debug.Log("Selected Prefab: " + buildManager.machinePrefabs[index].name);
    }

    // Method for enabling the BuildManager to build
    void OnEnableBuildButtonClick()
    {
        buildManager.canBuild = true;  // Set the BuildManager canBuild bool to true
        Debug.Log("BuildManager can now build.");

        // Update panel visibility immediately when the button is clicked
        UpdatePanelVisibility();
    }

    // Method to update visibility of panels based on the canBuild bool
    void UpdatePanelVisibility()
    {
        if (buildManager.canBuild)
        {
            // If canBuild is true, show GamePanel and hide MenuPanel
            gamePanel.SetActive(true);
            menuPanel.SetActive(false);
        }
        else
        {
            // If canBuild is false, hide GamePanel and show MenuPanel
            gamePanel.SetActive(false);
            menuPanel.SetActive(true);
        }
    }

    private void Update()
    {
        // Update panel visibility when canBuild changes
        if (buildManager.canBuild != gamePanel.activeSelf)
        {
            UpdatePanelVisibility();
        }
    }
}
