using UnityEngine;

public class GridManager2 : MonoBehaviour
{
    public static GridManager2 Instance;

    [Header("Grid Settings")]
    public int gridWidth;
    public int gridHeight;
    public float cellSize = 1f;

    private bool[,] walkableGrid;
    private Vector3 origin;

    void Awake()
    {
        Instance = this;
    }

    // ============================================================
    //  BUILD GRID AFTER TERRAIN IS GENERATED
    // ============================================================
    public void BuildGrid(GameObject terrainParent, int width, int height, float maxHeight, float waterThreshold)
    {
        gridWidth = width;
        gridHeight = height;

        walkableGrid = new bool[gridWidth, gridHeight];

        origin = terrainParent.transform.position;

        Debug.Log("Building walkability grid...");

        for (int z = 0; z < gridHeight; z++)
        {
            for (int x = 0; x < gridWidth; x++)
            {
                Vector3 rayStart = new Vector3(
                    origin.x + x,
                    origin.y + maxHeight * 2f,
                    origin.z + z
                );

                if (Physics.Raycast(rayStart, Vector3.down, out RaycastHit hit, maxHeight * 5f))
                {
                    bool isWater = hit.collider.CompareTag("Water");

                    bool isSteep = Vector3.Angle(hit.normal, Vector3.up) > 55f;

                    // FALSE = blocked, TRUE = walkable
                    walkableGrid[x, z] = !(isWater || isSteep);
                }
                else
                {
                    walkableGrid[x, z] = false;
                }
            }
        }

        Debug.Log("Grid build finished. A* Bot can navigate now.");
    }


    // ============================================================
    //  GRID → WORLD CONVERSION
    // ============================================================
    public Vector3 GridToWorld(int x, int y)
    {
        return new Vector3(origin.x + x * cellSize, origin.y, origin.z + y * cellSize);
    }

    
    public Vector3 GridToWorld(int x, int z, bool dummy = false)
    {
        return GridToWorld(x, z);
    }


    // ============================================================
    //  WORLD → GRID CONVERSION
    // ============================================================
    public void WorldToGrid(Vector3 world, out int gx, out int gy)
    {
        Vector3 local = world - origin;

        gx = Mathf.RoundToInt(local.x / cellSize);
        gy = Mathf.RoundToInt(local.z / cellSize);

        gx = Mathf.Clamp(gx, 0, gridWidth - 1);
        gy = Mathf.Clamp(gy, 0, gridHeight - 1);
    }


    // ============================================================
    //  WALKABILITY CHECK
    // ============================================================
    public bool IsWalkable(int x, int y)
    {
        if (!InBounds(x, y))
            return false;

        return walkableGrid[x, y];
    }


    // ============================================================
    //  BOUNDS CHECK
    // ============================================================
    public bool InBounds(int x, int y)
    {
        return x >= 0 && x < gridWidth && y >= 0 && y < gridHeight;
    }


    // ============================================================
    //  VISUAL DEBUG 
    // ============================================================
    private void OnDrawGizmos()
    {
        if (walkableGrid == null) return;

        for (int z = 0; z < gridHeight; z++)
        {
            for (int x = 0; x < gridWidth; x++)
            {
                Gizmos.color = walkableGrid[x, z] ? new Color(0, 1, 0, 0.2f) : new Color(1, 0, 0, 0.2f);

                Vector3 pos = GridToWorld(x, z);

                Gizmos.DrawCube(
                    new Vector3(pos.x, 0.1f, pos.z),
                    new Vector3(cellSize, 0.1f, cellSize)
                );
            }
        }
    }
}
