using UnityEngine;
using System.Collections.Generic;

public class ArtifactCollector : MonoBehaviour
{
    [Header("Collection Settings")]
    [SerializeField] private float collectionRadius = 2f;
    [SerializeField] private KeyCode showPathKey = KeyCode.P;
    
    [Header("UI Settings")]
    [SerializeField] private bool showCollectionUI = true;
    
    [Header("References")]
    [SerializeField] private NavMeshArtifactValidator pathfindingValidator;
    
    private Dictionary<string, int> collectedArtifacts = new Dictionary<string, int>();
    private int totalCollected = 0;
    private GameObject nearestArtifact;
    private bool showPaths = true;

    void Update()
    {
        FindNearestArtifact();
        CollectNearbyArtifacts();
        
        if (Input.GetKeyDown(showPathKey) && pathfindingValidator != null)
        {
            showPaths = !showPaths;
            pathfindingValidator.TogglePathVisualization(showPaths);
            Debug.Log($"Path visualization: {(showPaths ? "ON" : "OFF")}");
        }
    }

    void FindNearestArtifact()
    {
        GameObject[] allArtifacts = GameObject.FindGameObjectsWithTag("Artifact");
        float nearestDistance = float.MaxValue;
        nearestArtifact = null;

        foreach (GameObject artifact in allArtifacts)
        {
            float distance = Vector3.Distance(transform.position, artifact.transform.position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestArtifact = artifact;
            }
        }
    }

    void CollectNearbyArtifacts()
    {
        Collider[] nearbyObjects = Physics.OverlapSphere(transform.position, collectionRadius);
        
        foreach (Collider col in nearbyObjects)
        {
            if (col.CompareTag("Artifact"))
            {
                CollectArtifact(col.gameObject);
            }
        }
    }

    void CollectArtifact(GameObject artifact)
    {
        string artifactType = artifact.name.Split('_')[0];
        
        if (collectedArtifacts.ContainsKey(artifactType))
            collectedArtifacts[artifactType]++;
        else
            collectedArtifacts[artifactType] = 1;
        
        totalCollected++;
        
        Debug.Log($"Collected {artifactType}! Total: {totalCollected}");
        
        Destroy(artifact);
    }

    void OnGUI()
    {
        if (!showCollectionUI) return;

        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = 16;
        style.alignment = TextAnchor.UpperLeft;
        style.normal.textColor = Color.white;

        GUI.Box(new Rect(10, 10, 250, 200), "", style);
        
        int yOffset = 20;
        GUI.Label(new Rect(20, yOffset, 230, 30), $"Total Collected: {totalCollected}", style);
        yOffset += 30;
        
        GUI.Label(new Rect(20, yOffset, 230, 30), "--- Collection Details ---", style);
        yOffset += 30;
        
        foreach (var item in collectedArtifacts)
        {
            GUI.Label(new Rect(20, yOffset, 230, 25), $"{item.Key}: {item.Value}", style);
            yOffset += 25;
        }
        
        yOffset += 10;
        GUI.Label(new Rect(20, yOffset, 230, 25), $"Press {showPathKey} to toggle paths", style);
        
        if (nearestArtifact != null)
        {
            float distance = Vector3.Distance(transform.position, nearestArtifact.transform.position);
            GUI.Box(new Rect(10, 220, 250, 60), "", style);
            GUI.Label(new Rect(20, 230, 230, 25), "Nearest Artifact:", style);
            GUI.Label(new Rect(20, 255, 230, 25), $"{nearestArtifact.name} ({distance:F1}m)", style);
        }
        
        GUI.Box(new Rect(Screen.width - 260, 10, 250, 120), "", style);
        GUI.Label(new Rect(Screen.width - 250, 20, 230, 25), "=== CONTROLS ===", style);
        GUI.Label(new Rect(Screen.width - 250, 45, 230, 25), "WASD - Move", style);
        GUI.Label(new Rect(Screen.width - 250, 70, 230, 25), "Shift - Sprint", style);
        GUI.Label(new Rect(Screen.width - 250, 95, 230, 25), "Space - Jump", style);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, collectionRadius);
        
        if (nearestArtifact != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(transform.position, nearestArtifact.transform.position);
        }
    }
}