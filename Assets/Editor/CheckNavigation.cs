using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

public static class CheckNavigation
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/RollABall.unity");
        var surface = Object.FindAnyObjectByType<Unity.AI.Navigation.NavMeshSurface>();
        Debug.Log("NAV_DATA " + surface.navMeshData + " at " + surface.transform.position + " scale " + surface.transform.lossyScale);
        Debug.Log("NAV_SAMPLE " + NavMesh.SamplePosition(new Vector3(0, .5f, 6), out var hit, 20f, NavMesh.AllAreas) + " " + hit.position);
    }
}
