using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BuildGame
{
    public static void Run()
    {
        PlayerSettings.runInBackground = true;
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/RollABall.unity");
        var surface = Object.FindAnyObjectByType<NavMeshSurface>();
        var enemy = Object.FindAnyObjectByType<EnemyMovement>();
        enemy.transform.position = new Vector3(0f, 0.08f, 6f);
        enemy.GetComponent<UnityEngine.AI.NavMeshAgent>().enabled = false;
        var enemyBody = enemy.GetComponent<Rigidbody>();
        if (enemyBody == null) enemyBody = enemy.gameObject.AddComponent<Rigidbody>();
        enemyBody.isKinematic = true;
        surface.BuildNavMesh();
        if (surface.navMeshData == null) throw new System.Exception("NavMesh bake failed");
        AssetDatabase.DeleteAsset("Assets/Scenes/Navigation.asset");
        AssetDatabase.CreateAsset(surface.navMeshData, "Assets/Scenes/Navigation.asset");
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        var report = BuildPipeline.BuildPlayer(new[] { "Assets/Scenes/RollABall.unity" }, "/tmp/rollball-build/RollABall.x86_64", BuildTarget.StandaloneLinux64, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded) throw new System.Exception("Build failed: " + report.summary.result);
        Debug.Log("ROLLBALL_BUILD_SUCCEEDED");
    }
}
