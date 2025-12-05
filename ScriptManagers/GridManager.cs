using UnityEngine;
using System.Collections.Generic;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance;

    public Grid grid;   // Drag your Grid object here

    // Map grid cell -> GameObject (for placed objects)
    public Dictionary<Vector3Int, GameObject> machines = new Dictionary<Vector3Int, GameObject>();

    private void Awake()
    {
        Instance = this;
    }

    public Vector3 SnapToGrid(Vector3 worldPos)
    {
        Vector3Int cell = WorldToCell(worldPos);
        return GetCellCenterWorld(cell);
    }

    public Vector3Int WorldToCell(Vector3 worldPos)
    {
        return grid.WorldToCell(worldPos);
    }

    public Vector3 GetCellCenterWorld(Vector3Int cell)
    {
        return grid.GetCellCenterWorld(cell);
    }

    public bool IsCellOccupied(Vector3Int cell)
    {
        return machines.ContainsKey(cell);
    }

    public GameObject GetMachineAtCell(Vector3Int cell)
    {
        machines.TryGetValue(cell, out GameObject m);
        return m;
    }

    public void PlaceMachineAtCell(Vector3Int cell, GameObject machine)
    {
        machines[cell] = machine;
    }

    public void RemoveMachineAtCell(Vector3Int cell)
    {
        if (machines.TryGetValue(cell, out GameObject m))
        {
            machines.Remove(cell);
            if (m != null)
                Destroy(m);
        }
    }
}
