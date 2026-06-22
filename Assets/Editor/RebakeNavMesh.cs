#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using Unity.AI.Navigation;

public static class RebakeNavMesh
{
    [MenuItem("Tools/REBUILD NavMesh (Clean + Bake)")]
    static void RebuildNavMesh()
    {
        // Buscar NavMeshSetup existente y eliminarlo
        var existingSetup = GameObject.Find("NavMeshSetup");
        if (existingSetup != null)
        {
            Object.DestroyImmediate(existingSetup);
            Debug.Log("[NavMesh] Eliminado NavMeshSetup anterior.");
        }

        // Esperar un frame para limpiar
        EditorApplication.update += DelayedBake;
    }

    static void DelayedBake()
    {
        EditorApplication.update -= DelayedBake;

        // Crear nuevo NavMeshSetup
        var setupGO = new GameObject("NavMeshSetup");
        var surface = setupGO.AddComponent<NavMeshSurface>();

        // Configuración CORRECTA
        surface.collectObjects = CollectObjects.All;
        surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
        surface.ignoreNavMeshAgent = true;
        surface.ignoreNavMeshObstacle = true;

        Debug.Log("[NavMesh] Iniciando bake con PhysicsColliders...");
        surface.BuildNavMesh();

        EditorUtility.SetDirty(setupGO);
        EditorSceneManager.MarkSceneDirty(setupGO.scene);

        Debug.Log("[NavMesh] ¡COMPLETO! Rebakeado correctamente. Ahora prueba a dar Play.");
    }
}
#endif
