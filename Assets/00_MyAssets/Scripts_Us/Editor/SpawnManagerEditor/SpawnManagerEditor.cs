using UnityEngine;
using UnityEditor;

//ChatGPT help here
//Tells Unity which component this Inspector belongs to
[CustomEditor(typeof(SpawnManager))]


//Classnotes, IMGUI Unity docs, Chatgpt here
public class SpawnManagerEditor : Editor
{

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        //targets just the SpawnManager
        SpawnManager guiSpawnManager = (SpawnManager)target;

        //Adding space - nice on eyes
        EditorGUILayout.Space();

        EditorGUILayout.LabelField("Spawn Testing Tools", EditorStyles.boldLabel);

        if (GUILayout.Button("Spawn Cat"))
        {
            guiSpawnManager.SpawnEnemy();
        }

        if (GUILayout.Button("Spawn Food"))
        {
            guiSpawnManager.SpawnNutrition();
        }
        if (GUILayout.Button("Spawn Sticks"))
        {
            guiSpawnManager.SpawnEnemy();
        }

    }
   

}
