using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Debug = UnityEngine.Debug;


public class AdvancedTerrainGenerator : MonoBehaviour
{
    [Header("Terrain Dimensions")]
    [Range(50, 200)]
    [SerializeField] private int width = 100;
    [Range(50, 200)]
    [SerializeField] private int depth = 100;
    [Range(10f, 50f)]
    [SerializeField] private float scale = 20f;
    
    [Header("Height Settings")]
    [Range(5f, 30f)]
    [SerializeField] private float maxHeight = 10f;
    [Range(0.5f, 0.9f)]
    [SerializeField] private float mountainThreshold = 0.7f;
    [Range(0.1f, 0.4f)]
    [SerializeField] private float waterThreshold = 0.25f;
    
    [Header("Perlin Noise Layers")]
    [Range(1, 8)]
    [SerializeField] private int octaves = 4;
    [Range(0.1f, 0.9f)]
    [SerializeField] private float persistence = 0.5f;
    [Range(1.5f, 3f)]
    [SerializeField] private float lacunarity = 2f;
    
    [Header("Voronoi Settings")]
    [Range(3, 15)]
    [SerializeField] private int voronoiPoints = 5;
    [Range(0f, 1f)]
    [SerializeField] private float voronoiInfluence = 0.3f;
    
    [Header("Randomization")]
    [SerializeField] private bool useRandomSeed = true;
    [SerializeField] private int seed = 0;
    
    [Header("Materials")]
    [SerializeField] private Material grassMaterial;
    [SerializeField] private Material mountainMaterial;
    [SerializeField] private Material waterMaterial;
    
    [Header("Auto Regenerate")]
    [SerializeField] private bool autoRegenerate = false;
    [SerializeField] private float regenerateInterval = 2f;
    
    [Header("Artifact Generation")]
    [SerializeField] private ArtifactGenerator artifactGenerator;
    
    private GameObject terrainParent;
    private List<Vector2> voronoiCenters = new List<Vector2>();
    private System.Random prng;
    private float lastRegenerateTime;

    
    private int prevWidth, prevDepth, prevOctaves, prevVoronoiPoints, prevSeed;
    private float prevScale, prevMaxHeight, prevMountainThreshold, prevWaterThreshold;
    private float prevPersistence, prevLacunarity, prevVoronoiInfluence;
    private bool prevUseRandomSeed;

    void Start()
    {
        GenerateTerrain();
        StoreCurrentValues();
    }

    void Update()
    {
        
        if (HasValuesChanged())
        {
            GenerateTerrain();
            StoreCurrentValues();
        }
        
        
        if (autoRegenerate && Time.time - lastRegenerateTime > regenerateInterval)
        {
            if (useRandomSeed)
            {
                seed = Random.Range(0, 10000);
                GenerateTerrain();
                StoreCurrentValues();
            }
            lastRegenerateTime = Time.time;
        }
    }

    bool HasValuesChanged()
    {
        return width != prevWidth ||
               depth != prevDepth ||
               scale != prevScale ||
               maxHeight != prevMaxHeight ||
               mountainThreshold != prevMountainThreshold ||
               waterThreshold != prevWaterThreshold ||
               octaves != prevOctaves ||
               persistence != prevPersistence ||
               lacunarity != prevLacunarity ||
               voronoiPoints != prevVoronoiPoints ||
               voronoiInfluence != prevVoronoiInfluence ||
               seed != prevSeed ||
               useRandomSeed != prevUseRandomSeed;
    }

    void StoreCurrentValues()
    {
        prevWidth = width;
        prevDepth = depth;
        prevScale = scale;
        prevMaxHeight = maxHeight;
        prevMountainThreshold = mountainThreshold;
        prevWaterThreshold = waterThreshold;
        prevOctaves = octaves;
        prevPersistence = persistence;
        prevLacunarity = lacunarity;
        prevVoronoiPoints = voronoiPoints;
        prevVoronoiInfluence = voronoiInfluence;
        prevSeed = seed;
        prevUseRandomSeed = useRandomSeed;
    }

    public void GenerateTerrain()
    {
        Stopwatch totalTimer = Stopwatch.StartNew();
        // Clear existing terrain
        if (terrainParent != null)
        {
            if (Application.isPlaying)
                Destroy(terrainParent);
            else
                DestroyImmediate(terrainParent);
        }
        
        
        // Setup random seed
        if (useRandomSeed)
            seed = Random.Range(0, 10000);
        prng = new System.Random(seed);
        
        // Generate Voronoi points
        GenerateVoronoiPoints();
        
        // Create parent object
        terrainParent = new GameObject("Terrain");
        
        // Generate terrain mesh
        GenerateTerrainMesh();
        
        Debug.Log($"Terrain Generated! Seed: {seed}");
        totalTimer.Stop();
        Debug.Log("TOTAL Terrain Generation Time: " + totalTimer.ElapsedMilliseconds + " ms");
        
    }

    void GenerateVoronoiPoints()
    {
        voronoiCenters.Clear();
        for (int i = 0; i < voronoiPoints; i++)
        {
            voronoiCenters.Add(new Vector2(
                (float)prng.NextDouble() * width,
                (float)prng.NextDouble() * depth
            ));
        }
    }

    void GenerateTerrainMesh()
    {
        StartCoroutine(BakeNavMeshAfterTerrain());
        IEnumerator BakeNavMeshAfterTerrain()
{
    
    yield return new WaitForEndOfFrame();

    
    RuntimeNavmeshBaker baker = FindObjectOfType<RuntimeNavmeshBaker>();
    if (baker != null)
    {
        baker.Bake();
    }
}


        // Calculate vertices
        int vertexCount = (width + 1) * (depth + 1);
        Vector3[] vertices = new Vector3[vertexCount];
        float[] heightMap = new float[vertexCount];
        
        // Generate height map using multiple noise layers
        for (int z = 0, i = 0; z <= depth; z++)
        {
            for (int x = 0; x <= width; x++, i++)
            {
                // Combine multiple noise techniques
                float perlinHeight = FractalNoise(x, z);
                float voronoiHeight = VoronoiNoise(x, z);
                
                // Blend noise functions
                float finalHeight = perlinHeight * (1f - voronoiInfluence) + 
                                   voronoiHeight * voronoiInfluence;
                
                heightMap[i] = finalHeight;
                vertices[i] = new Vector3(x, finalHeight * maxHeight, z);
            }
        }
        
        // Create triangles
        int[] triangles = new int[width * depth * 6];
        int triangleIndex = 0;
        
        for (int z = 0; z < depth; z++)
        {
            for (int x = 0; x < width; x++)
            {
                int vertIndex = z * (width + 1) + x;
                
                // First triangle
                triangles[triangleIndex] = vertIndex;
                triangles[triangleIndex + 1] = vertIndex + width + 1;
                triangles[triangleIndex + 2] = vertIndex + 1;
                
                // Second triangle
                triangles[triangleIndex + 3] = vertIndex + 1;
                triangles[triangleIndex + 4] = vertIndex + width + 1;
                triangles[triangleIndex + 5] = vertIndex + width + 2;
                
                triangleIndex += 6;
            }
        }
        
        // Create separate meshes for different terrain types
        CreateTerrainTypes(vertices, triangles, heightMap);
        
        // Generate artifacts after terrain is created
        if (artifactGenerator != null)
        {
            // Wait a frame for physics to update
            StartCoroutine(GenerateArtifactsDelayed());
        }
        StartCoroutine(GenerateGridDelayed());

    }
   private IEnumerator GenerateGridDelayed()
{
    yield return new WaitForEndOfFrame();

    if (GridManager2.Instance != null)
    {
        GridManager2.Instance.BuildGrid(
            terrainParent,
            width,
            depth,
            maxHeight,
            waterThreshold
        );
    }
}



    private System.Collections.IEnumerator GenerateArtifactsDelayed()
    {
        yield return new WaitForEndOfFrame();
        artifactGenerator.GenerateArtifacts(terrainParent, width, depth, maxHeight, waterThreshold, mountainThreshold);
    }

    // Fractal/Octave Noise Implementation
    float FractalNoise(float x, float z)
    {
        float total = 0;
        float amplitude = 1;
        float frequency = 1;
        float maxValue = 0;
        
        for (int i = 0; i < octaves; i++)
        {
            float sampleX = (x + seed) / scale * frequency;
            float sampleZ = (z + seed) / scale * frequency;
            
            // Layering multiple Perlin noise functions
            float perlinValue = Mathf.PerlinNoise(sampleX, sampleZ);
            total += perlinValue * amplitude;
            
            maxValue += amplitude;
            amplitude *= persistence;
            frequency *= lacunarity;
        }
        
        return total / maxValue;
    }

    // Voronoi-Based Terrain Segmentation
    float VoronoiNoise(float x, float z)
    {
        float minDistance = float.MaxValue;
        
        foreach (Vector2 center in voronoiCenters)
        {
            float distance = Vector2.Distance(new Vector2(x, z), center);
            if (distance < minDistance)
                minDistance = distance;
        }
        
        // Normalize distance
        float maxDistance = Mathf.Sqrt(width * width + depth * depth);
        return 1f - (minDistance / maxDistance);
    }

    // Height-Based Terrain Texturing
    void CreateTerrainTypes(Vector3[] vertices, int[] triangles, float[] heightMap)
    {
        List<int> grassTriangles = new List<int>();
        List<int> mountainTriangles = new List<int>();
        List<int> waterTriangles = new List<int>();
        
        // Classify triangles based on height
        for (int i = 0; i < triangles.Length; i += 3)
        {
            int v1 = triangles[i];
            int v2 = triangles[i + 1];
            int v3 = triangles[i + 2];
            
            float avgHeight = (heightMap[v1] + heightMap[v2] + heightMap[v3]) / 3f;
            
            if (avgHeight < waterThreshold)
            {
                waterTriangles.Add(triangles[i]);
                waterTriangles.Add(triangles[i + 1]);
                waterTriangles.Add(triangles[i + 2]);
            }
            else if (avgHeight > mountainThreshold)
            {
                mountainTriangles.Add(triangles[i]);
                mountainTriangles.Add(triangles[i + 1]);
                mountainTriangles.Add(triangles[i + 2]);
            }
            else
            {
                grassTriangles.Add(triangles[i]);
                grassTriangles.Add(triangles[i + 1]);
                grassTriangles.Add(triangles[i + 2]);
            }
        }
        
        // Create mesh for each terrain type
      
GameObject grassTerrain = CreateTerrainMeshWithReturn("Grass", vertices, grassTriangles.ToArray(), grassMaterial, new Color(0.2f, 0.8f, 0.2f));
GameObject mountainTerrain = CreateTerrainMeshWithReturn("Mountains", vertices, mountainTriangles.ToArray(), mountainMaterial, new Color(0.5f, 0.3f, 0.2f));
GameObject waterTerrain = CreateTerrainMeshWithReturn("Water", vertices, waterTriangles.ToArray(), waterMaterial, new Color(0.2f, 0.4f, 0.8f));

if (waterTerrain != null) waterTerrain.tag = "Water";
    }

GameObject CreateTerrainMeshWithReturn(string name, Vector3[] vertices, int[] triangles, Material mat, Color defaultColor)
{
    if (triangles.Length == 0) return null;
    
    GameObject terrain = new GameObject(name);
    terrain.transform.parent = terrainParent.transform;
    
    MeshFilter meshFilter = terrain.AddComponent<MeshFilter>();
    MeshRenderer meshRenderer = terrain.AddComponent<MeshRenderer>();
    MeshCollider collider = terrain.AddComponent<MeshCollider>();
    
    Mesh mesh = new Mesh();
    mesh.vertices = vertices;
    mesh.triangles = triangles;
    mesh.RecalculateNormals();
    
    meshFilter.mesh = mesh;
    collider.sharedMesh = mesh;
    
    if (mat != null)
    {
        meshRenderer.material = mat;
    }
    else
    {
        Material defaultMat = new Material(Shader.Find("Standard"));
        defaultMat.color = defaultColor;
        meshRenderer.material = defaultMat;
    }
    
    return terrain;
}

    // Public methods for UI buttons
    public void RandomizeSeed()
    {
        seed = Random.Range(0, 10000);
        GenerateTerrain();
        StoreCurrentValues();
    }

    public void PresetFlatLands()
    {
        mountainThreshold = 0.85f;
        waterThreshold = 0.15f;
        maxHeight = 8f;
        octaves = 3;
        GenerateTerrain();
        StoreCurrentValues();
    }

    public void PresetMountainous()
    {
        mountainThreshold = 0.5f;
        waterThreshold = 0.2f;
        maxHeight = 20f;
        octaves = 6;
        GenerateTerrain();
        StoreCurrentValues();
    }

    public void PresetIslands()
    {
        mountainThreshold = 0.65f;
        waterThreshold = 0.45f;
        maxHeight = 12f;
        voronoiInfluence = 0.6f;
        GenerateTerrain();
        StoreCurrentValues();
    }
}