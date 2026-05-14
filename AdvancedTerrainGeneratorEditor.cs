using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(AdvancedTerrainGenerator))]
public class AdvancedTerrainGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        AdvancedTerrainGenerator generator = (AdvancedTerrainGenerator)target;
        
        // Title
        EditorGUILayout.Space();
        GUIStyle titleStyle = new GUIStyle(EditorStyles.boldLabel);
        titleStyle.fontSize = 14;
        titleStyle.alignment = TextAnchor.MiddleCenter;
        EditorGUILayout.LabelField("Advanced Terrain Generator", titleStyle);
        EditorGUILayout.Space();
        
        // Draw default inspector
        DrawDefaultInspector();
        
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Quick Actions", EditorStyles.boldLabel);
        
        // Manual Generate Button
        GUI.backgroundColor = Color.green;
        if (GUILayout.Button("Generate New Terrain", GUILayout.Height(40)))
        {
            generator.GenerateTerrain();
        }
        GUI.backgroundColor = Color.white;
        
        EditorGUILayout.Space();
        // Regenerate Artifacts Button
GUI.backgroundColor = Color.magenta;
if (GUILayout.Button("Regenerate Artifacts Only", GUILayout.Height(30)))
{
    ArtifactGenerator artGen = generator.GetComponent<ArtifactGenerator>();
    if (artGen != null)
    {
        // Get terrain info
        System.Reflection.FieldInfo terrainParentField = typeof(AdvancedTerrainGenerator).GetField("terrainParent", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        GameObject terrainParent = (GameObject)terrainParentField.GetValue(generator);
        
        if (terrainParent != null)
        {
            artGen.ClearArtifacts();
            // Use reflection to call the coroutine or regenerate
            generator.SendMessage("GenerateArtifactsDelayed");
        }
    }
}
GUI.backgroundColor = Color.white;
        
        // Randomize Seed Button
        GUI.backgroundColor = Color.cyan;
        if (GUILayout.Button("Randomize Seed", GUILayout.Height(30)))
        {
            generator.RandomizeSeed();
        }
        GUI.backgroundColor = Color.white;
        
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Terrain Presets", EditorStyles.boldLabel);
        
        EditorGUILayout.BeginHorizontal();
        
        // Preset Buttons
        if (GUILayout.Button("Flat Lands\n(More Grass)", GUILayout.Height(50)))
        {
            generator.PresetFlatLands();
        }
        
        if (GUILayout.Button("Mountainous\n(More Mountains)", GUILayout.Height(50)))
        {
            generator.PresetMountainous();
        }
        
        if (GUILayout.Button("Islands\n(More Water)", GUILayout.Height(50)))
        {
            generator.PresetIslands();
        }
        
        EditorGUILayout.EndHorizontal();
        
        EditorGUILayout.Space();
        
        // Info box
        EditorGUILayout.HelpBox(
            "Adjust sliders in Play Mode to see real-time changes!\n\n" +
            "Tips:\n" +
            "• Mountain Threshold: Higher = fewer mountains\n" +
            "• Water Threshold: Lower = less water\n" +
            "• Octaves: More = more detail\n" +
            "• Voronoi Influence: Higher = more regional variation",
            MessageType.Info
        );
        
        // Mark as dirty if changed
        if (GUI.changed)
        {
            EditorUtility.SetDirty(generator);
        }
    }
}