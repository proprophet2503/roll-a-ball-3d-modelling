using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public sealed class EnemyMovement : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private GameController game;
    private NavMeshAgent agent;
    public void Configure(Transform player, GameController controller) { target = player; game = controller; }
    private void Awake() => agent = GetComponent<NavMeshAgent>();
    private IEnumerator Start()
    {
        yield return null;
        agent.enabled = true;
    }
    private void Update()
    {
        if (!agent.enabled || !agent.isOnNavMesh) return;
        if (game.Finished) { agent.isStopped = true; return; }
        agent.SetDestination(target.position);
    }
}
