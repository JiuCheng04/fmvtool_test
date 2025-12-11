using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(GameobjectSpawn))]
public class GameobjectSpawnEditor : Editor
{
    private GameobjectSpawn gameobjectSpawn;

    private void OnEnable()
    {
        gameobjectSpawn = target as GameobjectSpawn;
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        if (GUILayout.Button("Spawn"))
        {
            gameobjectSpawn.Spawn();
        }
    }
}
