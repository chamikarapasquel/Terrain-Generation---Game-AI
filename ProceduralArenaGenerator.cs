using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[ExecuteInEditMode]
public class ProceduralArenaGenerator : MonoBehaviour
{
    [Header("Grid Settings")]
    public int width = 50;
    public int height = 50;
    [Range(0,100)] public int fillPercent = 45;
    public int smoothingIterations = 5;

    [Header("Room Settings")]
    public int roomAttempts = 20;
    public int minRoomSize = 4;
    public int maxRoomSize = 12;

    [Header("Corridor Settings")]
    public bool useStraightCorridors = true;

    [Header("Obstacles")]
    [Range(0,30)] public int internalWallChancePercent = 6;
    public int extraObstacles = 6;

    [Header("Tilemaps & Tiles")]
    public Tilemap floorTilemap;
    public Tilemap wallTilemap;
    public TileBase floorTile;
    public TileBase wallTile;

    [Header("3D Wall Cubes (NEW)")]
    public GameObject wallCubePrefab;
    public Transform wallParent;

    private bool[,] map;
    public bool useRandomSeed = true;
    public int seed = 0;

    [ContextMenu("Generate Arena")]
    public void GenerateArena()
    {
        GenerateMap();
        SmoothMap();
        CarveRoomsAndCorridors();
        AddInternalWallsAndObstacles();
        KeepLargestRegion();
        DrawMap();
        SpawnWallCubes();   
        if (GridManager.Instance != null)
        {
            GridManager.Instance.InitFromGenerator(map, width, height);
        }
    }
    public bool[,] GetMap()
{
    return map;
}

    

    void GenerateMap()
    {
        map = new bool[width, height];
        System.Random prng = useRandomSeed ? new System.Random() : new System.Random(seed);

        for (int x = 0; x < width; x++)
        for (int y = 0; y < height; y++)
        {
            if (x == 0 || y == 0 || x == width - 1 || y == height - 1)
                map[x, y] = true;
            else
                map[x, y] = (prng.Next(0, 100) < fillPercent);
        }
    }

    void SmoothMap()
    {
        for (int i = 0; i < smoothingIterations; i++)
        {
            bool[,] newMap = new bool[width, height];

            for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
            {
                int n = GetSurroundingWallCount(x, y);

                newMap[x, y] = (n > 4) ? true :
                               (n < 4) ? false :
                               map[x, y];
            }
            map = newMap;
        }
    }

    int GetSurroundingWallCount(int gx, int gy)
    {
        int c = 0;
        for (int nx = gx - 1; nx <= gx + 1; nx++)
        for (int ny = gy - 1; ny <= gy + 1; ny++)
        {
            if (nx >= 0 && nx < width && ny >= 0 && ny < height)
            {
                if (nx != gx || ny != gy)
                    if (map[nx, ny]) c++;
            }
            else c++;
        }
        return c;
    }

    void CarveRoomsAndCorridors()
    {
        System.Random prng = useRandomSeed ? new System.Random() : new System.Random(seed ^ 31337);

        List<RectInt> rooms = new List<RectInt>();

        for (int i = 0; i < roomAttempts; i++)
        {
            int rw = prng.Next(minRoomSize, maxRoomSize + 1);
            int rh = prng.Next(minRoomSize, maxRoomSize + 1);
            int rx = prng.Next(1, width - rw - 1);
            int ry = prng.Next(1, height - rh - 1);

            RectInt newRoom = new RectInt(rx, ry, rw, rh);

            bool overlaps = false;
            foreach (var r in rooms)
                if (r.Overlaps(newRoom)) overlaps = true;

            if (!overlaps)
            {
                rooms.Add(newRoom);
                CarveRoom(newRoom);
            }
        }

        for (int i = 1; i < rooms.Count; i++)
        {
            Vector2Int prev = GetCenter(rooms[i - 1]);
            Vector2Int cur = GetCenter(rooms[i]);

            if (useStraightCorridors)
                CarveCorridor(prev, cur);
            else
                CarveLCorridor(prev, cur);
        }
    }

    Vector2Int GetCenter(RectInt r) => new Vector2Int(r.x + r.width / 2, r.y + r.height / 2);

    void CarveRoom(RectInt room)
    {
        for (int x = room.x; x < room.xMax; x++)
        for (int y = room.y; y < room.yMax; y++)
            map[x, y] = false;
    }

    void CarveCorridor(Vector2Int a, Vector2Int b)
    {
        while (a.x != b.x)
        {
            map[a.x, a.y] = false;
            a.x += (b.x > a.x) ? 1 : -1;
        }
        while (a.y != b.y)
        {
            map[a.x, a.y] = false;
            a.y += (b.y > a.y) ? 1 : -1;
        }
    }
        void CarveLCorridor(Vector2Int a, Vector2Int b)
    {
        System.Random prng = useRandomSeed ? new System.Random() : new System.Random(seed ^ 424242);

        if (prng.Next(0, 2) == 0)
        {
            
            while (a.x != b.x)
            {
                map[a.x, a.y] = false;
                a.x += (b.x > a.x) ? 1 : -1;
            }
            while (a.y != b.y)
            {
                map[a.x, a.y] = false;
                a.y += (b.y > a.y) ? 1 : -1;
            }
        }
        else
        {
            
            while (a.y != b.y)
            {
                map[a.x, a.y] = false;
                a.y += (b.y > a.y) ? 1 : -1;
            }
            while (a.x != b.x)
            {
                map[a.x, a.y] = false;
                a.x += (b.x > a.x) ? 1 : -1;
            }
        }
    }


    void AddInternalWallsAndObstacles()
    {
        System.Random prng = useRandomSeed ? new System.Random() : new System.Random(seed ^ 999);

        for (int x = 1; x < width-1; x++)
        for (int y = 1; y < height-1; y++)
        {
            if (!map[x, y] && prng.Next(0, 100) < internalWallChancePercent)
                map[x, y] = true;
        }
    }

    void KeepLargestRegion()
    {
        
    }

    void DrawMap()
    {
        if (!floorTilemap || !wallTilemap || !floorTile || !wallTile) return;

        floorTilemap.ClearAllTiles();
        wallTilemap.ClearAllTiles();

        for (int x = 0; x < width; x++)
        for (int y = 0; y < height; y++)
        {
            Vector3Int pos = new Vector3Int(
                x - width/2,
                y - height/2,
                0);

            if (map[x, y])
                wallTilemap.SetTile(pos, wallTile);
            else
                floorTilemap.SetTile(pos, floorTile);
        }
    }

    
    void SpawnWallCubes()
    {
        if (wallCubePrefab == null)
        {
            Debug.LogWarning("Assign wallCubePrefab!");
            return;
        }

        if (wallParent != null)
        {
            for (int i = wallParent.childCount - 1; i >= 0; i--)
                DestroyImmediate(wallParent.GetChild(i).gameObject);
        }

        for (int x = 0; x < width; x++)
        for (int y = 0; y < height; y++)
        {
            if (map[x, y])
            {
                Vector3 pos = new Vector3(
    x - width/2f + 0.5f,
    0f,
    y - height/2f + 0.5f);

                Instantiate(wallCubePrefab, pos, Quaternion.identity, wallParent);
            }
        }
    }
}
