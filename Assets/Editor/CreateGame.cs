using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public static class CreateGame
{
    private static Material MakeMaterial(string name, Color color)
    {
        var material = new Material(Shader.Find("Standard")) { color = color };
        AssetDatabase.CreateAsset(material, $"Assets/Materials/{name}.mat");
        return material;
    }

    private static GameObject Shape(PrimitiveType type, string name, Vector3 position, Vector3 scale, Material material)
    {
        var obj = GameObject.CreatePrimitive(type);
        obj.name = name;
        obj.transform.position = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = material;
        return obj;
    }

    public static void Generate()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        AssetDatabase.CreateFolder("Assets", "Materials");
        var floorMat = MakeMaterial("Floor", new Color(.12f, .25f, .31f));
        var wallMat = MakeMaterial("Walls", new Color(.20f, .38f, .44f));
        var playerMat = MakeMaterial("Player", new Color(.15f, .78f, .75f));
        var enemyMat = MakeMaterial("Enemy", new Color(.85f, .25f, .23f));
        var activeMat = MakeMaterial("ActivePickup", new Color(1f, .85f, .12f));
        var waitingMat = MakeMaterial("WaitingPickup", new Color(.42f, .42f, .48f));
        var game = new GameObject("Game Controller").AddComponent<GameController>();
        var floor = Shape(PrimitiveType.Cube, "Ground", new Vector3(0, -.25f, 0), new Vector3(20, .5f, 20), floorMat);
        var surface = floor.AddComponent<NavMeshSurface>();
        surface.collectObjects = CollectObjects.Children;
        Wall(floor.transform, wallMat, new Vector3(0, .5f, 10), new Vector3(20, 1, .5f));
        Wall(floor.transform, wallMat, new Vector3(0, .5f, -10), new Vector3(20, 1, .5f));
        Wall(floor.transform, wallMat, new Vector3(10, .5f, 0), new Vector3(.5f, 1, 20));
        Wall(floor.transform, wallMat, new Vector3(-10, .5f, 0), new Vector3(.5f, 1, 20));
        Wall(floor.transform, wallMat, new Vector3(-3, .75f, 1), new Vector3(1.2f, 1.5f, 5));
        Wall(floor.transform, wallMat, new Vector3(3, .75f, -1), new Vector3(1.2f, 1.5f, 5));
        surface.BuildNavMesh();
        var ball = Shape(PrimitiveType.Sphere, "Player", new Vector3(0, .5f, -6), Vector3.one, playerMat);
        ball.AddComponent<Rigidbody>();
        ball.AddComponent<PlayerController>().Configure(game);
        var enemy = Shape(PrimitiveType.Cube, "Enemy", new Vector3(0, .5f, 6), Vector3.one, enemyMat);
        var agent = enemy.AddComponent<NavMeshAgent>();
        agent.speed = 2.5f;
        agent.baseOffset = .5f;
        enemy.AddComponent<EnemyMovement>().Configure(ball.transform, game);
        var items = new Pickup[12];
        for (int i = 0; i < items.Length; i++)
        {
            float angle = i * Mathf.PI * 2 / items.Length;
            var item = Shape(PrimitiveType.Cube, $"Pickup {i + 1:00}", new Vector3(Mathf.Sin(angle) * 7, .7f, Mathf.Cos(angle) * 7), Vector3.one * .7f, waitingMat);
            item.GetComponent<Collider>().isTrigger = true;
            items[i] = item.AddComponent<Pickup>();
            items[i].Configure(activeMat, waitingMat);
        }
        game.Configure(items);
        var box = Shape(PrimitiveType.Cube, "Dynamic Box", new Vector3(4, .5f, 5), Vector3.one, wallMat);
        box.AddComponent<Rigidbody>().mass = .1f;
        box.AddComponent<NavMeshObstacle>().carving = true;
        PrefabUtility.SaveAsPrefabAssetAndConnect(box, "Assets/Prefabs/DynamicBox.prefab", InteractionMode.AutomatedAction);
        var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(CameraFollow));
        camera.tag = "MainCamera";
        camera.transform.position = new Vector3(0, 15, -17);
        camera.transform.rotation = Quaternion.Euler(48, 0, 0);
        camera.GetComponent<CameraFollow>().Configure(ball.transform);
        var light = new GameObject("Directional Light", typeof(Light));
        light.GetComponent<Light>().type = LightType.Directional;
        light.transform.rotation = Quaternion.Euler(50, -30, 0);
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
        var settings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
        settings.FindProperty("activeInputHandler").intValue = 0;
        settings.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), "Assets/Scenes/RollABall.unity");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/RollABall.unity", true) };
        AssetDatabase.SaveAssets();
    }

    private static void Wall(Transform parent, Material material, Vector3 position, Vector3 scale)
    {
        var wall = Shape(PrimitiveType.Cube, "Obstacle", position, scale, material);
        wall.transform.SetParent(parent, true);
    }
}
