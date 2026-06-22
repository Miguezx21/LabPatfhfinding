#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using Unity.AI.Navigation;

public static class NavMeshBaker
{
    [MenuItem("Tools/Setup y Bake NavMesh")]
    static void SetupAndBake()
    {
        var setupGO = GameObject.Find("NavMeshSetup");
        if (setupGO == null)
        {
            setupGO = new GameObject("NavMeshSetup");
            Debug.Log("[NavMeshBaker] Creado NavMeshSetup.");
        }

        var surface = setupGO.GetComponent<NavMeshSurface>();
        if (surface == null)
            surface = setupGO.AddComponent<NavMeshSurface>();

        // PhysicsColliders captura el Terrain y los colliders de paredes correctamente
        surface.collectObjects = CollectObjects.All;
        surface.useGeometry    = NavMeshCollectGeometry.PhysicsColliders;

        // Ignorar los agentes/obstáculos para no distorsionar el bake
        surface.ignoreNavMeshAgent    = true;
        surface.ignoreNavMeshObstacle = true;

        surface.BuildNavMesh();
        EditorSceneManager.MarkSceneDirty(setupGO.scene);
        Debug.Log("[NavMeshBaker] NavMesh horneado con PhysicsColliders. Paredes y Terrain detectados.");
    }
}
#endif
