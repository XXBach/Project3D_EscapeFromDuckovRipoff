using UnityEngine;
using UnityEditor;

[CustomEditor (typeof(FieldOfView))]
public class FieldOfViewEditor : Editor
{
    void OnSceneGUI()
    {
        FieldOfView fow = (FieldOfView)target;
        Handles.color = Color.white;
        float radius = fow.MainChar.GetCurrentEyeSightRadius();
        Handles.DrawWireArc(fow.transform.position, Vector3.up, Vector3.forward, 360, radius);
    }
}
