using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Debug = UnityEngine.Debug; 


public class ArtifactGenerator : MonoBehaviour
{
    [System.Serializable]
    public class ArtifactType
    {
        public string name;
        public GameObject prefab;
        public int minCount = 3;
        public int maxCount = 8;
        public Color gizmoColor = Color.white;
        
        [Header("Spawn Rules")]
        [Range(0f, 1f)] public float minHeightThreshold = 0f;
        [Range(0f, 1f)] public float maxHeightThreshold = 1f;
        public bool avoidWater = true;
        public bool avoidMountains = false;
        public float minDistanceFromOthers = 3f;
    }

    [Header("Artifact Settings")]
    [SerializeField] private List<ArtifactType> artifacts = new List<ArtifactType>();
    
    [Header("Spawn Settings")]
    [SerializeField] private float heightOffset = 0.5f;
    [SerializeField] private int maxSpawnAttempts = 100;
    [SerializeField] private bool rotateRandomly = true;
    [SerializeField] private bool addFloatingAnimation = true;
    
    [Header("Terrain Reference")]
    [SerializeField] private AdvancedTerrainGenerator terrainGenerator;
    
    [Header("NavMesh Validation")]
    [SerializeField] private NavMeshArtifactValidator navMeshValidator;
    
    private List<GameObject> spawnedArtifacts = new List<GameObject>();
    private List<Vector3> spawnPositions = new List<Vector3>();

    void Start()
    {
        if (terrainGenerator == null)
            terrainGenerator = GetComponent<AdvancedTerrainGenerator>();
    }

    public void GenerateArtifacts(GameObject terrainParent, int width, int depth, float maxHeight, float waterThreshold, float mountainThreshold)
    {
        Stopwatch artifactTimer = Stopwatch.StartNew(); 
        Debug.Log("=== STARTING ARTIFACT GENERATION ===");
        Debug.Log($"Terrain Parent: {terrainParent?.name}");
        Debug.Log($"Artifacts List Count: {artifacts.Count}");
        
        ClearArtifacts();
        
        if (artifacts.Count == 0)
        {
            Debug.LogError("No artifacts configured! Please set up the artifacts list in the Inspector.");
            return;
        }
        
        
        if (navMeshValidator != null)
        {
            navMeshValidator.SetupNavMesh(terrainParent);
        }
        
        // Spawn artifacts
        foreach (ArtifactType artifact in artifacts)
        {
            if (artifact.prefab == null)
            {
                Debug.LogWarning($"Artifact '{artifact.name}' has no prefab assigned! Skipping...");
                continue;
            }
            
            int countToSpawn = Random.Range(artifact.minCount, artifact.maxCount + 1);
            Debug.Log($"Attempting to spawn {countToSpawn} x {artifact.name}");
            
            for (int i = 0; i < countToSpawn; i++)
            {
                SpawnArtifact(artifact, terrainParent, width, depth, maxHeight, waterThreshold, mountainThreshold);
            }
        }
        artifactTimer.Stop();   
        Debug.Log($"ARTIFACT PLACEMENT TIME: {artifactTimer.ElapsedMilliseconds} ms");
        
        Debug.Log($"=== ARTIFACT GENERATION COMPLETE: Spawned {spawnedArtifacts.Count} total artifacts ===");
        
        
        if (navMeshValidator != null)
        {
            StartCoroutine(ValidateArtifactsDelayed());
        }
    }

    void SpawnArtifact(ArtifactType artifact, GameObject terrainParent, int width, int depth, float maxHeight, float waterThreshold, float mountainThreshold)
    {
        for (int attempt = 0; attempt < maxSpawnAttempts; attempt++)
        {
            // Random position on terrain
            float x = Random.Range(5f, width - 5f);
            float z = Random.Range(5f, depth - 5f);
            
            // Get terrain height at this position
            float normalizedHeight = GetTerrainHeightNormalized(x, z, terrainParent, maxHeight);
            
            // Check if position meets artifact spawn rules
            if (!IsValidSpawnPosition(artifact, normalizedHeight, waterThreshold, mountainThreshold, x, z))
                continue;
            
            // Get actual world height
            float worldHeight = GetTerrainHeight(x, z, terrainParent);
            Vector3 spawnPos = new Vector3(x, worldHeight + heightOffset, z);
            
            // Check distance from other artifacts
            if (!IsMinimumDistanceMet(spawnPos, artifact.minDistanceFromOthers))
                continue;
            
            // Spawn the artifact
            GameObject spawnedArtifact = Instantiate(artifact.prefab, spawnPos, Quaternion.identity);
            spawnedArtifact.name = $"{artifact.name}_{spawnedArtifacts.Count}";
            spawnedArtifact.tag = "Artifact";
            spawnedArtifact.transform.parent = terrainParent.transform;
            
            // Random rotation
            if (rotateRandomly)
            {
                spawnedArtifact.transform.rotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0);
            }
            
            // Add floating animation
            if (addFloatingAnimation)
            {
                FloatingAnimation floater = spawnedArtifact.AddComponent<FloatingAnimation>();
                floater.amplitude = 0.3f;
                floater.frequency = 1f + Random.Range(-0.2f, 0.2f);
            }
            
            spawnedArtifacts.Add(spawnedArtifact);
            spawnPositions.Add(spawnPos);
            
            Debug.Log($"Spawned {artifact.name} at ({x:F1}, {worldHeight:F1}, {z:F1}) - Height: {normalizedHeight:F2}");
            break;
        }
    }

    bool IsValidSpawnPosition(ArtifactType artifact, float normalizedHeight, float waterThreshold, float mountainThreshold, float x, float z)
    {
        // Check water avoidance
        if (artifact.avoidWater && normalizedHeight < waterThreshold)
            return false;
        
        // Check mountain avoidance
        if (artifact.avoidMountains && normalizedHeight > mountainThreshold)
            return false;
        
        // Check height thresholds
        if (normalizedHeight < artifact.minHeightThreshold || normalizedHeight > artifact.maxHeightThreshold)
            return false;
        
        return true;
    }

    bool IsMinimumDistanceMet(Vector3 position, float minDistance)
    {
        foreach (Vector3 existingPos in spawnPositions)
        {
            if (Vector3.Distance(position, existingPos) < minDistance)
                return false;
        }
        return true;
    }

    float GetTerrainHeightNormalized(float x, float z, GameObject terrainParent, float maxHeight)
    {
        float worldHeight = GetTerrainHeight(x, z, terrainParent);
        return worldHeight / maxHeight;
    }

    float GetTerrainHeight(float x, float z, GameObject terrainParent)
    {
        // Raycast down from above to find terrain height
        Vector3 rayStart = new Vector3(x, 100f, z);
        RaycastHit hit;
        
        if (Physics.Raycast(rayStart, Vector3.down, out hit, 200f))
        {
            return hit.point.y;
        }
        
        return 0f;
    }

    public void ClearArtifacts()
    {
        foreach (GameObject artifact in spawnedArtifacts)
        {
            if (artifact != null)
            {
                if (Application.isPlaying)
                    Destroy(artifact);
                else
                    DestroyImmediate(artifact);
            }
        }
        
        spawnedArtifacts.Clear();
        spawnPositions.Clear();
    }

    // Visualization in Scene view
    void OnDrawGizmos()
    {
        foreach (Vector3 pos in spawnPositions)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(pos, 0.5f);
        }
    }

    private IEnumerator ValidateArtifactsDelayed()
    {
        yield return new WaitForSeconds(0.5f);
        if (navMeshValidator != null)
        {
            navMeshValidator.ValidateAllArtifacts(spawnedArtifacts);
        }
    }
}

// Simple floating animation component
public class FloatingAnimation : MonoBehaviour
{
    public float amplitude = 0.3f;
    public float frequency = 1f;
    
    private Vector3 startPosition;
    private float randomOffset;

    void Start()
    {
        startPosition = transform.position;
        randomOffset = Random.Range(0f, 2f * Mathf.PI);
    }

    void Update()
    {
        float newY = startPosition.y + Mathf.Sin(Time.time * frequency + randomOffset) * amplitude;
        transform.position = new Vector3(startPosition.x, newY, startPosition.z);
        
        // rotate slowly
        transform.Rotate(Vector3.up, 30f * Time.deltaTime);
    }
}