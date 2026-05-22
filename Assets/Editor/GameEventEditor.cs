#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(GameEvent), editorForChildClasses: true)]
public class GameEventEditor : Editor
{
    public override void OnInspectorGUI()
    {
        // Draw default inspector first
        DrawDefaultInspector();

        GameEvent gameEvent = (GameEvent)target;

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Debug", EditorStyles.boldLabel);

        //using (new EditorGUI.DisabledScope(!Application.isPlaying))
        //{
            if (GUILayout.Button("Raise Event"))
            {
                gameEvent.Raise();
            }
       // }

    //     if (!Application.isPlaying)
    //     {
    //         EditorGUILayout.HelpBox(
    //             "Enter Play Mode to raise events.",
    //             MessageType.Info
    //         );
    //     }
     }
}
#endif
