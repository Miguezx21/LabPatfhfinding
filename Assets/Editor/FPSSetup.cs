#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Unity.AI.Navigation;
using UnityEngine.AI;

public static class FPSSetup
{
    [MenuItem("Tools/FULL GAME SETUP")]
    static void FullSetup()
    {
        FixCameraPosition();
        FixEnemies();
        FixAndBakeNavMesh();
        Debug.Log("[Setup] Completo. Guarda con Ctrl+S y da Play.");
    }

    [MenuItem("Tools/Fix FPS Camera Position")]
    static void FixCameraPosition()
    {
        var player = GameObject.Find("Player");
        if (player == null) { Debug.LogError("[Setup] No Player found."); return; }

        Transform camT = player.transform.Find("Main Camera");
        if (camT == null)
        {
            var cam = Camera.main;
            if (cam == null) { Debug.LogError("[Setup] No Main Camera found."); return; }
            cam.transform.SetParent(player.transform, false);
            camT = cam.transform;
        }

        camT.localPosition = new Vector3(0f, 0.7f, 0.1f);
        camT.localRotation = Quaternion.identity;

        // Crear layer PlayerBody y ocultar modelo del player de la camara
        int layer = GetOrCreateLayer("PlayerBody");
        if (layer >= 0)
        {
            foreach (Transform t in player.GetComponentsInChildren<Transform>(true))
            {
                if (t.gameObject == player) continue;
                if (t.GetComponent<Camera>() != null) continue;
                t.gameObject.layer = layer;
                EditorUtility.SetDirty(t.gameObject);
            }
            Camera mainCam = camT.GetComponent<Camera>();
            if (mainCam != null)
            {
                mainCam.cullingMask &= ~(1 << layer);
                EditorUtility.SetDirty(mainCam.gameObject);
                Debug.Log("[Setup] Layer PlayerBody excluded from camera culling mask.");
            }
        }

        var fpsCamera = camT.GetComponent<FPSCamera>();
        if (fpsCamera != null && fpsCamera.playerBody == null)
            fpsCamera.playerBody = player.transform;

        EditorUtility.SetDirty(player);
        EditorSceneManager.MarkSceneDirty(player.scene);
        Debug.Log("[Setup] Camera fixed: localPos=(0,0.7,0.1), player body hidden from camera.");
    }

    [MenuItem("Tools/Fix Enemies Position and Tag")]
    static void FixEnemies()
    {
        var enemies = Object.FindObjectsByType<EnemyAI>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        int count = 0;
        foreach (var e in enemies)
        {
            e.gameObject.tag = "Enemy";
            Vector3 origin = new Vector3(e.transform.position.x, 50f, e.transform.position.z);
            RaycastHit hit;
            if (Physics.Raycast(origin, Vector3.down, out hit, 100f))
            {
                float newY = hit.point.y + 1.0f;
                e.transform.position = new Vector3(e.transform.position.x, newY, e.transform.position.z);
                EditorUtility.SetDirty(e.gameObject);
                count++;
            }
            else
            {
                Debug.LogWarning("[Setup] Enemy " + e.name + " has no ground below.");
            }
        }
        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        Debug.Log("[Setup] " + count + "/" + enemies.Length + " enemies repositioned on terrain.");
    }

    [MenuItem("Tools/Fix And Bake NavMesh")]
    static void FixAndBakeNavMesh()
    {
        var setupGO = GameObject.Find("NavMeshSetup");
        if (setupGO == null)
            setupGO = new GameObject("NavMeshSetup");

        var surface = setupGO.GetComponent<NavMeshSurface>();
        if (surface == null) surface = setupGO.AddComponent<NavMeshSurface>();

        surface.collectObjects        = CollectObjects.All;
        surface.useGeometry           = NavMeshCollectGeometry.PhysicsColliders;
        surface.ignoreNavMeshAgent    = true;
        surface.ignoreNavMeshObstacle = true;

        surface.BuildNavMesh();
        EditorUtility.SetDirty(setupGO);
        EditorSceneManager.MarkSceneDirty(setupGO.scene);
        Debug.Log("[Setup] NavMesh baked.");
    }

    static int GetOrCreateLayer(string name)
    {
        for (int i = 8; i <= 31; i++)
            if (LayerMask.LayerToName(i) == name) return i;

        var tagManager = new SerializedObject(
            AssetDatabase.LoadAssetAtPath<Object>("ProjectSettings/TagManager.asset"));
        var layers = tagManager.FindProperty("layers");
        for (int i = 8; i <= 31; i++)
        {
            var el = layers.GetArrayElementAtIndex(i);
            if (string.IsNullOrEmpty(el.stringValue))
            {
                el.stringValue = name;
                tagManager.ApplyModifiedProperties();
                Debug.Log("[Setup] Layer '" + name + "' created at index " + i);
                return i;
            }
        }
        return -1;
    }
}
#endif
