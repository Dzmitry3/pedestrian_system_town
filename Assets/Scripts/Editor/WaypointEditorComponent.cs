using UnityEditor;
using UnityEngine;

public class WaypointEditorComponent : EditorWindow
{
    [MenuItem("Tools/Waypoint Editor")]
    public static void OnOpen()
    {
        GetWindow<WaypointEditorComponent>();
    }
    
    public Transform rootWaypoint;

    private void RenameAllWaypoints()
    {
        for (int i = 0; i < rootWaypoint.childCount; i++)
        {
            Transform child = rootWaypoint.GetChild(i);
            child.name = $"Waypoint{i}";
        }
    }
    private void OnGUI()
    {
        SerializedObject serializedObject = new SerializedObject(this);
        EditorGUILayout.PropertyField(serializedObject.FindProperty("rootWaypoint"));

        if (!rootWaypoint)
        {
            EditorGUILayout.HelpBox("Waypoint editor needs a root to be selected", MessageType.Error);
        }

        else
        {
            EditorGUILayout.BeginVertical("box");
            DrawButton();
            EditorGUILayout.EndVertical();
        }
        serializedObject.ApplyModifiedProperties();
        }

    private void DrawButton()
    {
        if(GUILayout.Button("Create Waypoint"))
        {
            CreateWaypoint();
        }

        if (Selection.activeGameObject && Selection.activeGameObject.GetComponent<Waypoint>())
        {
            if (GUILayout.Button("Create Next Waypoint"))
            {
                CreateNextWaypoint();
                RenameAllWaypoints();

            }

            if (GUILayout.Button("Create Previous Waypoint"))
            {
                CreatePreviousWaypoint();
                RenameAllWaypoints();

            }
            
            if (GUILayout.Button("Delete Waypoint"))
            {
                DeleteWaypoint();
            }
        }
    }

    private void DeleteWaypoint()
    {
        Waypoint selectedWaypoint = Selection.activeGameObject.GetComponent<Waypoint>();
        if (selectedWaypoint.nextWaypoint)
        {
            selectedWaypoint.nextWaypoint.previousWaypoint = selectedWaypoint.previousWaypoint;
        }

        if (selectedWaypoint.previousWaypoint)
        {
            selectedWaypoint.previousWaypoint.nextWaypoint = selectedWaypoint.nextWaypoint;
            Selection.activeGameObject = selectedWaypoint.previousWaypoint.gameObject;
        }
        DestroyImmediate(selectedWaypoint.gameObject);
    }

    private void CreatePreviousWaypoint()
    {
        GameObject waypointObject = new GameObject("Waypoint" + rootWaypoint.childCount, typeof(Waypoint));
        waypointObject.transform.SetParent(rootWaypoint, false);
        
        Waypoint newWaypoint = waypointObject.GetComponent<Waypoint>();
        Waypoint selectedWaypoint = Selection.activeGameObject.GetComponent<Waypoint>();
        
        waypointObject.transform.position = selectedWaypoint.transform.position;
        waypointObject.transform.forward = selectedWaypoint.transform.forward;
        
        newWaypoint.nextWaypoint = selectedWaypoint;
        
        if (selectedWaypoint.previousWaypoint)
        {
            newWaypoint.previousWaypoint = selectedWaypoint.previousWaypoint;
            selectedWaypoint.previousWaypoint.nextWaypoint = newWaypoint;
        }
        selectedWaypoint.previousWaypoint = newWaypoint;
        
        Selection.activeGameObject = newWaypoint.gameObject;
        newWaypoint.transform.SetSiblingIndex(selectedWaypoint.transform.GetSiblingIndex());
        newWaypoint.name = $"Waypoint{newWaypoint.transform.GetSiblingIndex()}";
        UnityEditorInternal.InternalEditorUtility.RepaintAllViews();

    }

    private void CreateNextWaypoint()
    {
        GameObject waypointObject = new GameObject("Waypoint" + rootWaypoint.childCount, typeof(Waypoint));
        waypointObject.transform.SetParent(rootWaypoint, false);
        
        Waypoint newWaypoint = waypointObject.GetComponent<Waypoint>();
        Waypoint selectedWaypoint = Selection.activeGameObject.GetComponent<Waypoint>();
        
        waypointObject.transform.position = selectedWaypoint.transform.position;
        waypointObject.transform.forward = selectedWaypoint.transform.forward;
        
        newWaypoint.previousWaypoint = selectedWaypoint;

        if (selectedWaypoint.nextWaypoint)
        {
            selectedWaypoint.nextWaypoint.previousWaypoint = newWaypoint;
            newWaypoint.nextWaypoint = selectedWaypoint.nextWaypoint;
        }
        selectedWaypoint.nextWaypoint = newWaypoint;
        newWaypoint.transform.SetSiblingIndex(selectedWaypoint.transform.GetSiblingIndex() + 1);
        UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
        
        Selection.activeGameObject = newWaypoint.gameObject;
    }

    private void CreateWaypoint()
    {
        GameObject waypointObject = new GameObject("Waypoint" + rootWaypoint.childCount, typeof(Waypoint));
        waypointObject.transform.SetParent(rootWaypoint, false);
        
        Waypoint waypoint = waypointObject.GetComponent<Waypoint>();
        if (rootWaypoint.childCount > 1)
        {
            waypoint.previousWaypoint = rootWaypoint.GetChild(rootWaypoint.childCount - 2).GetComponent<Waypoint>();
            waypoint.previousWaypoint.nextWaypoint = waypoint;
            
            waypoint.transform.position = waypoint.previousWaypoint.transform.position;
            waypoint.transform.forward = waypoint.previousWaypoint.transform.forward;
        }
        
        Selection.activeGameObject = waypoint.gameObject;
        UnityEditorInternal.InternalEditorUtility.RepaintAllViews();

    }
}
