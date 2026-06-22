using UnityEngine;
using UnityEngine.AI;

public class NavMeshDebug : MonoBehaviour
{
    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (agent == null) return;

        // Información del agente
        Debug.Log($"[{name}] isOnNavMesh: {agent.isOnNavMesh} | hasPath: {agent.hasPath} | " +
                  $"pathPending: {agent.pathPending} | velocity: {agent.velocity.magnitude:F2}");

        // Dibujar gizmos
        if (agent.hasPath && agent.path.corners.Length > 0)
        {
            for (int i = 0; i < agent.path.corners.Length - 1; i++)
            {
                Debug.DrawLine(agent.path.corners[i], agent.path.corners[i + 1], Color.cyan);
            }
        }

        // Revisar si está en NavMesh
        NavMeshHit hit;
        bool onMesh = NavMesh.SamplePosition(transform.position, out hit, 1f, NavMesh.AllAreas);
        Debug.Log($"[{name}] SamplePosition result: {onMesh} | Distance to NavMesh: {(onMesh ? hit.distance : "N/A")}");
    }

    void OnDrawGizmos()
    {
        if (Application.isPlaying && agent != null && agent.isOnNavMesh)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, 0.5f);
        }
    }
}
