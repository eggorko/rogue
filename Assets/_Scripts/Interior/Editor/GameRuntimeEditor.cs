using UnityEngine;
using UnityEditor;

namespace Interior
{
[CustomEditor(typeof(GameRuntime))]
public class GameRuntimeEditor : Editor
{
    public override void OnInspectorGUI()
    {
        // Draw the default inspector
        DrawDefaultInspector();

        // Add some space
        EditorGUILayout.Space();

        // Get the target GameRuntime instance
        GameRuntime gameRuntime = (GameRuntime)target;

        // Draw a button to generate the map
        EditorGUILayout.LabelField("Map Generation", EditorStyles.boldLabel);
        
        EditorGUI.BeginDisabledGroup(gameRuntime.mapGenerator == null || gameRuntime.mapVizualizer == null);
        
        if (GUILayout.Button("Generate Map", GUILayout.Height(30)))
        {
            gameRuntime.GenerateMap();
            
            // Mark the scene as dirty if in editor mode
            if (!Application.isPlaying)
            {
                EditorUtility.SetDirty(gameRuntime);
                SceneView.RepaintAll();
            }
        }
        
        EditorGUI.EndDisabledGroup();

        // Show warning if dependencies are missing
        if (gameRuntime.mapGenerator == null)
        {
            EditorGUILayout.HelpBox("MapGenerator is not assigned!", MessageType.Warning);
        }
        
        if (gameRuntime.mapVizualizer == null)
        {
            EditorGUILayout.HelpBox("MapVizualizer is not assigned!", MessageType.Warning);
        }

        // Display current map seed if available
        if (Application.isPlaying && gameRuntime.CurrentMapData != null)
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Current Map Info", EditorStyles.boldLabel);
            EditorGUILayout.LabelField($"Seed: {gameRuntime.CurrentMapData.Seed}");
            EditorGUILayout.LabelField($"Size: {gameRuntime.CurrentMapData.Width}x{gameRuntime.CurrentMapData.Height}");
        }
    }
}
}
