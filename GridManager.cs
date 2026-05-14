using UnityEngine;


public class GridManager : MonoBehaviour
{
    public static GridManager Instance { get; private set; }

    [Header("Grid Info (auto set from generator)")]
    public int width;
    public int height;

    
    public bool[,] map;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
      
    }

    
    public void InitFromGenerator(bool[,] generatedMap, int w, int h)
    {
        map = generatedMap;
        width = w;
        height = h;
    }

    public bool InBounds(int x, int y)
    {
        return x >= 0 && x < width && y >= 0 && y < height;
    }

    public bool IsWalkable(int x, int y)
    {
        if (!InBounds(x, y)) return false;
       
        return !map[x, y];
    }

    
    public Vector3 GridToWorld(int x, int y)
    {
        return new Vector3(
            x - width / 2f + 0.5f,
            0f,
            y - height / 2f + 0.5f
        );
    }

    
    public void WorldToGrid(Vector3 worldPos, out int gx, out int gy)
    {
        float fx = worldPos.x + width / 2f - 0.5f;
        float fy = worldPos.z + height / 2f - 0.5f;

        gx = Mathf.RoundToInt(fx);
        gy = Mathf.RoundToInt(fy);

        gx = Mathf.Clamp(gx, 0, width - 1);
        gy = Mathf.Clamp(gy, 0, height - 1);
    }
}
