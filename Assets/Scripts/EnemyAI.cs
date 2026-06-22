using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    [Header("Comportamiento")]
    public float detectionRadius = 100f;
    public float attackRadius    = 1.8f;

    private NavMeshAgent agent;
    private Animator     animator;
    private Transform    player;
    private bool         triggered;

    void Start()
    {
        agent    = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();

        // Buscar player
        var playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj == null) playerObj = GameObject.Find("Player");
        if (playerObj != null) player = playerObj.transform;

        // El NavMeshAgent auto-snap al NavMesh en el primer frame.
        // Solo forzamos Warp si el agente está DEMASIADO lejos del NavMesh.
        NavMeshHit hit;
        bool onNavMesh = NavMesh.SamplePosition(transform.position, out hit, 3f, NavMesh.AllAreas);
        if (!onNavMesh)
        {
            // Intentar con radio mayor antes de deshabilitar
            if (NavMesh.SamplePosition(transform.position, out hit, 10f, NavMesh.AllAreas))
            {
                // Conservar el Y original del enemigo y solo mover XZ al NavMesh
                Vector3 corrected = new Vector3(hit.position.x, transform.position.y, hit.position.z);
                agent.Warp(corrected);
                Debug.Log("[EnemyAI] " + name + " snapped to NavMesh XZ, keeping original Y.");
            }
            else
            {
                Debug.LogWarning("[EnemyAI] " + name + ": no NavMesh nearby. Check NavMesh bake.");
                enabled = false;
                return;
            }
        }

        agent.stoppingDistance = attackRadius;
        agent.speed            = 3.5f;
        agent.angularSpeed     = 180f;
        agent.acceleration     = 10f;
        agent.autoBraking      = true;
    }

    void Update()
    {
        if (player == null || triggered) return;
        if (!agent.isOnNavMesh) return;

        float dist = Vector3.Distance(transform.position, player.position);
        Debug.Log($"[{name}] Distance to player: {dist:F2} (detection: {detectionRadius}, attack: {attackRadius})");

        if (dist <= attackRadius)
        {
            triggered = true;
            agent.ResetPath();
            GameManager.Instance?.TriggerGameOver();
            return;
        }

        if (dist <= detectionRadius)
        {
            Debug.Log($"[{name}] Player detected! Setting destination...");

            // Snapear posición del player al NavMesh antes de usar como destino
            NavMeshHit hit;
            Vector3 destination = player.position;
            bool playerOnNavMesh = NavMesh.SamplePosition(player.position, out hit, 3f, NavMesh.AllAreas);

            if (playerOnNavMesh)
                destination = hit.position;
            else
                Debug.LogWarning($"[{name}] Player NOT on NavMesh! Can't path to {player.position}");

            bool pathSet = agent.SetDestination(destination);
            Debug.Log($"[{name}] SetDestination result: {pathSet}, destination: {destination}");

            if (!pathSet)
                Debug.LogWarning($"[{name}] SetDestination FAILED for {destination}");
        }
        else if (agent.hasPath)
            agent.ResetPath();

        if (animator != null)
            animator.SetFloat("Speed", agent.velocity.magnitude);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRadius);
    }
}