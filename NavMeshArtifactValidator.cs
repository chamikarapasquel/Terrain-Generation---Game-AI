using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

#if UNITY_EDITOR
using Unity.AI.Navigation;
#endif

public class NavMeshArtifactValidator : MonoBehaviour
{
    [Header("Validation Settings")]
    [SerializeField] private bool validateOnGeneration = true;
    [SerializeField] private Vector3 playerSpawnPosition = new Vector3(50, 5, 50);
    [SerializeField] private float maxPathDistance = 200f;
    
    [Header("Player Reference")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private bool usePlayerPosition = true;
    
    [Header("Visualization")]
    [SerializeField] private bool showPathVisualization = true;
    [SerializeField] private bool showInGameView = true;
    [SerializeField] private Color accessiblePathColor = Color.green;
    [SerializeField] private Color inaccessibleColor = Color.red;
    [SerializeField] private float pathLineWidth = 0.2f;
    [SerializeField] private float pathHeightOffset = 0.5f;
    
    [Header("Debug")]
    [SerializeField] private bool logValidationResults = true;
    
    private NavMeshSurface navMeshSurface;
    private GameObject playerMarker;
    private List<PathVisualization> pathVisualizations = new List<PathVisualization>();
    
    [System.Serializable]
    private class PathVisualization
    {
        public GameObject artifact;
        public LineRenderer lineRenderer;
        public bool isAccessible;
        public float pathLength;
    }

    void Start()
{
    
    Invoke("CreatePlayerMarker", 1f);
}

    public void SetupNavMesh(GameObject terrainParent)
    {
        if (terrainParent == null) return;

        navMeshSurface = terrainParent.GetComponent<NavMeshSurface>();
        if (navMeshSurface == null)
        {
#if UNITY_EDITOR
            navMeshSurface = terrainParent.AddComponent<NavMeshSurface>();
            navMeshSurface.collectObjects = CollectObjects.Children;
#else
            Debug.LogWarning("NavMeshSurface can only be added in Editor mode");
            return;
#endif
        }

        Debug.Log("Building NavMesh...");
#if UNITY_EDITOR
        navMeshSurface.BuildNavMesh();
#endif
        Debug.Log("NavMesh built successfully!");
    }

    public bool ValidateArtifactAccessibility(GameObject artifact, out float pathLength)
    {
        pathLength = 0f;
        
        if (artifact == null || navMeshSurface == null)
            return false;

        NavMeshPath path = new NavMeshPath();
        
        Vector3 startPos = (usePlayerPosition && playerTransform != null) 
            ? playerTransform.position 
            : playerSpawnPosition;
        
        Vector3 targetPos = artifact.transform.position;

        bool pathExists = NavMesh.CalculatePath(startPos, targetPos, NavMesh.AllAreas, path);
        
        if (pathExists && path.status == NavMeshPathStatus.PathComplete)
        {
            pathLength = 0f;
            for (int i = 0; i < path.corners.Length - 1; i++)
            {
                pathLength += Vector3.Distance(path.corners[i], path.corners[i + 1]);
            }
            
            if (pathLength < maxPathDistance)
            {
                if (logValidationResults)
                    Debug.Log($"✓ {artifact.name} is ACCESSIBLE - Path length: {pathLength:F2}");
                return true;
            }
        }
        
        if (logValidationResults)
            Debug.LogWarning($"✗ {artifact.name} is INACCESSIBLE - Path status: {path.status}");
        
        return false;
    }

    public void ValidateAllArtifacts(List<GameObject> artifacts)
    {
        if (!validateOnGeneration) return;

        ClearPathVisualizations();

        int accessibleCount = 0;
        int inaccessibleCount = 0;

        Debug.Log("=== VALIDATING ARTIFACT ACCESSIBILITY ===");

        foreach (GameObject artifact in artifacts)
        {
            if (artifact == null) continue;

            float pathLength;
            bool isAccessible = ValidateArtifactAccessibility(artifact, out pathLength);

            if (isAccessible)
                accessibleCount++;
            else
                inaccessibleCount++;

            if (showPathVisualization)
            {
                CreatePathVisualization(artifact, isAccessible, pathLength);
            }
        }

        Debug.Log($"=== VALIDATION COMPLETE ===");
        Debug.Log($"Accessible: {accessibleCount} | Inaccessible: {inaccessibleCount}");
        
        if (inaccessibleCount > 0)
        {
            Debug.LogWarning($"WARNING: {inaccessibleCount} artifacts are not accessible!");
        }
    }

    void CreatePathVisualization(GameObject artifact, bool isAccessible, float pathLength)
{
    NavMeshPath path = new NavMeshPath();
    
    Vector3 startPos = (usePlayerPosition && playerTransform != null) 
        ? playerTransform.position 
        : playerSpawnPosition;
        
    bool pathExists = NavMesh.CalculatePath(startPos, artifact.transform.position, NavMesh.AllAreas, path);

    if (!pathExists || path.corners.Length < 2) return;

    GameObject lineObj = new GameObject($"Path_to_{artifact.name}");
    lineObj.transform.parent = transform;
    
    LineRenderer lineRenderer = lineObj.AddComponent<LineRenderer>();
    
    // Use Unlit/Color shader for better visibility
    Material lineMat = new Material(Shader.Find("Unlit/Color"));
    lineMat.color = isAccessible ? accessiblePathColor : inaccessibleColor;
    
    lineRenderer.material = lineMat;
    lineRenderer.startColor = isAccessible ? accessiblePathColor : inaccessibleColor;
    lineRenderer.endColor = isAccessible ? accessiblePathColor : inaccessibleColor;
    lineRenderer.startWidth = pathLineWidth;
    lineRenderer.endWidth = pathLineWidth;
    lineRenderer.positionCount = path.corners.Length;
    
    // Set positions with extra height for visibility
    for (int i = 0; i < path.corners.Length; i++)
    {
        Vector3 pos = path.corners[i];
        pos.y += pathHeightOffset + 2f; // Extra height for visibility
        lineRenderer.SetPosition(i, pos);
    }
    
    // Ensure line is visible
    lineRenderer.enabled = showInGameView;
    lineRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    lineRenderer.receiveShadows = false;

    PathVisualization viz = new PathVisualization
    {
        artifact = artifact,
        lineRenderer = lineRenderer,
        isAccessible = isAccessible,
        pathLength = pathLength
    };
    pathVisualizations.Add(viz);
    
    Debug.Log($"Created path line for {artifact.name} - Accessible: {isAccessible}");
}

    void CreatePlayerMarker()
    {
        playerMarker = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        playerMarker.name = "PlayerSpawnMarker";
        playerMarker.transform.position = playerSpawnPosition;
        playerMarker.transform.localScale = new Vector3(1f, 1f, 1f);
        
        Renderer renderer = playerMarker.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = Color.cyan;
        renderer.material = mat;
        
        Destroy(playerMarker.GetComponent<Collider>());
        
        playerMarker.transform.parent = transform;
    }

    public void ClearPathVisualizations()
    {
        foreach (PathVisualization viz in pathVisualizations)
        {
            if (viz.lineRenderer != null)
            {
                if (Application.isPlaying)
                    Destroy(viz.lineRenderer.gameObject);
                else
                    DestroyImmediate(viz.lineRenderer.gameObject);
            }
        }
        pathVisualizations.Clear();
    }

    public void TogglePathVisualization(bool show)
    {
        showInGameView = show;
        foreach (PathVisualization viz in pathVisualizations)
        {
            if (viz.lineRenderer != null)
                viz.lineRenderer.enabled = show;
        }
    }

    

    void OnDestroy()
    {
        ClearPathVisualizations();
    }
    void OnDrawGizmos()
{
    // Draw player spawn position
    Gizmos.color = Color.blue;
    Gizmos.DrawWireSphere(playerSpawnPosition, 2f);
    
    // Draw all path visualizations
    foreach (PathVisualization viz in pathVisualizations)
    {
        if (viz.artifact != null)
        {
            Gizmos.color = viz.isAccessible ? Color.green : Color.red;
            Gizmos.DrawWireSphere(viz.artifact.transform.position, 1f);
            
            // Draw line in Scene view
            if (usePlayerPosition && playerTransform != null)
            {
                Gizmos.DrawLine(playerTransform.position, viz.artifact.transform.position);
            }
        }
    }
}
}